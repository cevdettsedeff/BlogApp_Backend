using Blog.Application.Abstractions.Auth;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Blog.Infrastructure.Persistence;
using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Blog.Infrastructure.Seeding;

public sealed class DataSeeder : IDataSeeder
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly SeedOptions _opt;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(
        AppDbContext db,
        IPasswordHasher hasher,
        IOptions<SeedOptions> options,
        ILogger<DataSeeder> logger)
    {
        _db = db;
        _hasher = hasher;
        _opt = options.Value;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (!_opt.Enabled)
        {
            _logger.LogInformation("Seed disabled.");
            return;
        }

        await _db.Database.MigrateAsync(ct);

        // DB doluysa tekrar seed etme
        var hasAny = await _db.Users.AnyAsync(ct)
                     || await _db.Posts.AnyAsync(ct)
                     || await _db.Categories.AnyAsync(ct);

        if (hasAny)
        {
            _logger.LogInformation("Database already has data. Skipping seed.");
            return;
        }

        _logger.LogInformation("Seeding started...");

        var rnd = new Random();
        var fakerTr = new Faker("tr");

        // ------------------------------------------------------------
        // 1) Categories
        // ------------------------------------------------------------
        var categoryNames = new[]
        {
            "Teknoloji", "Gezi", "Kariyer", "Yazılım", "Kişisel Gelişim", "Notlar", "Backend", "Frontend"
        }.Take(Math.Max(1, _opt.Categories)).ToList();

        var categories = categoryNames
            .Select(_ => new Category())
            .ToList();

        _db.Categories.AddRange(categories);
        await _db.SaveChangesAsync(ct);

        var categoryNamesEn = new[]
        {
            "Technology", "Travel", "Career", "Software", "Personal Development", "Notes", "Backend", "Frontend"
        }.Take(Math.Max(1, _opt.Categories)).ToList();

        var categoryTranslations = new List<CategoryTranslation>();
        for (int i = 0; i < categories.Count; i++)
        {
            var trName = categoryNames[i];
            var enName = i < categoryNamesEn.Count ? categoryNamesEn[i] : trName;

            categoryTranslations.Add(new CategoryTranslation
            {
                CategoryId = categories[i].Id,
                Language = LanguageCode.Tr,
                Name = trName,
                Slug = Slugify(trName)
            });

            categoryTranslations.Add(new CategoryTranslation
            {
                CategoryId = categories[i].Id,
                Language = LanguageCode.En,
                Name = enName,
                Slug = Slugify(enName)
            });
        }

        _db.CategoryTranslations.AddRange(categoryTranslations);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 2) Tags
        // ------------------------------------------------------------
        var tagPool = new[]
        {
            "dotnet", "csharp", "postgresql", "entity-framework", "clean-architecture",
            "react", "typescript", "docker", "devops", "kubernetes",
            "kariyer", "mulakat", "cv", "junior", "backend",
            "gezi", "rota", "ucak", "sehir", "fotograf",
            "notlar", "kisisel-gelisim", "frontend", "verimlilik"
        };

        var tags = tagPool.Select(_ => new Tag()).ToList();

        _db.Tags.AddRange(tags);
        await _db.SaveChangesAsync(ct);

        var tagTranslations = new List<TagTranslation>();
        for (int i = 0; i < tags.Count; i++)
        {
            var slug = tagPool[i];
            var name = slug.Replace("-", " ");

            tagTranslations.Add(new TagTranslation
            {
                TagId = tags[i].Id,
                Language = LanguageCode.Tr,
                Name = name,
                Slug = slug
            });

            tagTranslations.Add(new TagTranslation
            {
                TagId = tags[i].Id,
                Language = LanguageCode.En,
                Name = name,
                Slug = slug
            });
        }

        _db.TagTranslations.AddRange(tagTranslations);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 3) Admin User (+ admin author)
        // ------------------------------------------------------------
        var admin = new User
        {
            Email = _opt.AdminEmail.Trim().ToLowerInvariant(),
            DisplayName = "Admin",
            Role = UserRole.Admin,
            PasswordHash = _hasher.Hash(_opt.AdminPassword),
            EmailVerifiedAt = DateTimeOffset.UtcNow
        };
        _db.Users.Add(admin);
        await _db.SaveChangesAsync(ct);

        var authors = new List<AuthorProfile>
        {
            new AuthorProfile
            {
                UserId = admin.Id,
                DisplayName = "Admin",
                Bio = "Site yÃ¶neticisi.",
                AvatarUrl = null
            }
        };

        // ------------------------------------------------------------
        // 4) Normal Users + ì¼ë¶€ AuthorProfile
        // ------------------------------------------------------------
        var userFaker = new Faker<User>("tr")
            .RuleFor(x => x.Email, f => f.Internet.Email().ToLowerInvariant())
            .RuleFor(x => x.DisplayName, f => f.Name.FullName())
            .RuleFor(x => x.Role, _ => UserRole.User)
            .RuleFor(x => x.PasswordHash, _ => _hasher.Hash("User123!"));

        var users = userFaker.Generate(Math.Max(0, _opt.Users));
        foreach (var u in users)
            u.EmailVerifiedAt = DateTimeOffset.UtcNow;
        _db.Users.AddRange(users);
        await _db.SaveChangesAsync(ct);

        // Yazar olacak user sayÄ±sÄ± (yaklaÅŸÄ±k %40)
        var writerCount = Math.Max(3, (int)Math.Round(users.Count * 0.4));
        var writerUsers = users.OrderBy(_ => rnd.Next()).Take(writerCount).ToList();

        var authorFaker = new Faker<AuthorProfile>("tr")
            .RuleFor(x => x.DisplayName, f => f.Name.FullName())
            .RuleFor(x => x.Bio, f => f.Lorem.Paragraph())
            .RuleFor(x => x.AvatarUrl, f => f.Internet.Avatar());

        foreach (var u in writerUsers)
        {
            var a = authorFaker.Generate();
            a.UserId = u.Id;
            authors.Add(a);
        }

        _db.AuthorProfiles.AddRange(authors);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 5) Posts (gerçekçi içerik + viewcount + publishedAt)
        // ------------------------------------------------------------
        var allAuthors = await _db.AuthorProfiles.AsNoTracking().ToListAsync(ct);

        long PickViews(PostStatus status)
        {
            if (status != PostStatus.Published) return 0;

            // Kuyruklu daÄŸÄ±lÄ±m: Ã§oÄŸu dÃ¼ÅŸÃ¼k, azÄ± yÃ¼ksek
            var u = rnd.NextDouble();          // 0..1
            var scaled = Math.Pow(u, 0.25);    // kuyruÄŸu bÃ¼yÃ¼tÃ¼r
            return (long)(50 + scaled * 5000); // 50..5050
        }

        int PickTagCount(PostStatus status)
        {
            if (status == PostStatus.Published) return rnd.Next(2, 7);
            return rnd.Next(0, 4);
        }

        var categoryByName = categories
            .Select((c, i) => new { Category = c, Name = categoryNames[i] })
            .ToDictionary(x => x.Name, x => x.Category, StringComparer.OrdinalIgnoreCase);

        var seedPosts = new List<(string Title, string Summary, string Content, string CategoryName, string Cover, PostStatus Status, int DaysAgo)>
        {
            (
                "RAG Mimarisi: Kurumsal Arama için Pratik Rehber",
                "RAG (Retrieval-Augmented Generation) yaklaşımını veri hazırlığından izlenebilirliğe kadar adım adım ele alıyoruz.",
                "# RAG nedir ve neden işe yarar?\n\nRAG, üretken modeli kurum içi bilgiyle besleyip doğru kaynaklara dayandıran bir mimaridir. Amaç, sadece “güzel” cevaplar üretmek değil; güncel, izlenebilir ve kaynaklı cevaplar üretmektir.\n\n![Kurumsal arama](https://images.unsplash.com/photo-1454165804606-c3d57bc86b40)\n\n## 1) Veri hazırlığı: Anlam parçalarıyla bölme\n\nPDF’leri sayfaya göre bölmek yerine, anlamlı parçalara ayırın ve başlıkları metadata olarak saklayın. Bu, hem arama kalitesini hem de referans vermeyi iyileştirir.\n\n## 2) Retriever katmanı\n\nİki aşamalı yaklaşım faydalı olur:\n\n1. Vektör arama (top 20)\n2. Re-ranker (top 5)\n\n## 3) Kaynaklı cevap üretimi\n\nCevapların altında kaynak listesi göstermek kullanıcı güvenini artırır.\n\n```ts\nconst chunk = {\n  id: \"policy-2024-12\",\n  text: content,\n  metadata: { source: \"policy.pdf\", page: 12, updatedAt: \"2024-01-12\" },\n};\n```\n\n![Vektör arama](https://images.unsplash.com/photo-1551288049-bebda4e38f71)\n\n## Kapanış\n\nRAG, tek seferlik bir entegrasyon değil; yaşayan bir ürün. Başarılı kurulumun büyük kısmı veri kalitesine bağlıdır.",
                "Teknoloji",
                "https://images.unsplash.com/photo-1551288049-bebda4e38f71",
                PostStatus.Published,
                12
            ),
            (
                "Next.js 14 Route Handler: Cache ve Revalidate Stratejisi",
                "Route Handler ile küçük API’lerde cache-control ve ISR mantığını pratik bir örnekle anlatıyoruz.",
                "# Route Handler ile doğru cache kurgusu\n\nRoute Handler, küçük API ihtiyaçları için hızlı ve temiz bir çözüm. Ama cache katmanını kurgulamazsanız ya gereksiz yük oluşur ya da bayat veri gösterirsiniz.\n\n![Sunucu odası](https://images.unsplash.com/photo-1518770660439-4636190af475)\n\n## Basit bir örnek\n\n```ts\nexport async function GET() {\n  const response = await fetch('https://example.com/api/posts', {\n    next: { revalidate: 120 },\n  });\n\n  const data = await response.json();\n  return Response.json({ items: data.items });\n}\n```\n\n## Cache-Control ne zaman gerekli?\n\n```ts\nreturn new Response(JSON.stringify(data), {\n  headers: {\n    'Content-Type': 'application/json',\n    'Cache-Control': 's-maxage=120, stale-while-revalidate=60',\n  },\n});\n```\n\n## Kapanış\n\nRoute Handler + revalidate kombinasyonu, küçük ekiplerde büyük performans kazandırır. En kritik nokta: veri doğasının net tanımlanmasıdır.",
                "Frontend",
                "https://images.unsplash.com/photo-1488590528505-98d2b5aba04b",
                PostStatus.Published,
                18
            ),
            (
                "PostgreSQL’de Index Stratejisi: Nerede, Nasıl?",
                "Index’ler performans kazandırır ama yanlış kullanım maliyeti yükseltir. Doğru strateji için pratik notlar.",
                "# Index kullanımı: doğru yerde, doğru şekilde\n\nBir sorguyu hızlandırmanın ilk refleksi index eklemek olabilir. Ama her index bir yazma maliyetidir. Bu yüzden amaç: sorgu paterni ile index tipini eşleştirmek.\n\n![Veritabanı](https://images.unsplash.com/photo-1461749280684-dccba630e2f6)\n\n## 1) Sık filtrelenen kolonlar\n\nÖrneğin `created_at` ile tarih aralığı sorguluyorsanız, B-Tree index ideal.\n\n```sql\nCREATE INDEX idx_posts_created_at ON posts (created_at DESC);\n```\n\n## 2) Metin arama için GIN\n\n```sql\nCREATE INDEX idx_posts_tsv ON posts USING gin(to_tsvector('turkish', content));\n```\n\n## 3) İzleme\n\n- `pg_stat_statements` ile yavaş sorguları bulun\n- `EXPLAIN ANALYZE` ile planı doğrulayın\n\nKısa özet: Index, körü körüne değil; ölçümle eklenir.",
                "Backend",
                "https://images.unsplash.com/photo-1461749280684-dccba630e2f6",
                PostStatus.Published,
                25
            ),
            (
                "C# Minimal API ile Sayfalama ve Filtreleme",
                "Minimal API’de liste endpoint’lerini doğru sayfalama ve filtreleme ile üretmenin yolu.",
                "# Minimal API’de sayfalama\n\nListe endpoint’lerinde performans ve kullanıcı deneyimi için sayfalama şarttır.\n\n```csharp\napp.MapGet(\"/api/posts\", async (int page, int size, AppDbContext db) =>\n{\n    var query = db.Posts.AsNoTracking();\n    var total = await query.CountAsync();\n    var items = await query\n        .OrderByDescending(x => x.PublishedAt)\n        .Skip((page - 1) * size)\n        .Take(size)\n        .ToListAsync();\n\n    return Results.Ok(new { items, total, page, size });\n});\n```\n\n## Filtreleme ipuçları\n\n- Filtre parametrelerini opsiyonel tutun\n- `AsNoTracking()` ile okuma performansını artırın\n\n![API geliştirme](https://images.unsplash.com/photo-1515879218367-8466d910aaa4)\n\nKısa, temiz ve performanslı bir liste endpoint’i, admin panelinde hissedilir fark yaratır.",
                "Backend",
                "https://images.unsplash.com/photo-1515879218367-8466d910aaa4",
                PostStatus.Published,
                30
            ),
            (
                "React’te Performans Sorunlarını Bulmak: Pratik Yol Haritası",
                "Profiler, memoization ve render izleme teknikleri ile performans darboğazlarını tespit edin.",
                "# Nereden başlamalı?\n\nİlk adım Chrome DevTools ve React Profiler’ı birlikte kullanmak. Ama önce sorunu netleştirin: render süresi mi, ağ gecikmesi mi?\n\n![Performans analizi](https://images.unsplash.com/photo-1487058792275-0ad4aaf24ca7)\n\n## Memoization doğru yerde\n\n```tsx\nconst memoizedValue = useMemo(() => heavyCompute(data), [data]);\n```\n\nAşırı memoization yerine, gerçekten pahalı hesaplamalara odaklanın.\n\n## Render izleme\n\n```tsx\nuseEffect(() => {\n  console.log('Component rendered');\n});\n```\n\n## Kapanış\n\nPerformans optimizasyonu “sonradan” değil, ölçümle yapılan bir disiplindir.",
                "Frontend",
                "https://images.unsplash.com/photo-1487058792275-0ad4aaf24ca7",
                PostStatus.Published,
                40
            ),
            (
                "Portföyünüzü Ürün Gibi Tasarlamak",
                "Portföyünüzü sadece iş listesi değil, net bir değer önerisi olarak tasarlamanız için adım adım yaklaşım.",
                "# Portföyünüz, ilk ürününüzdür\n\nİyi bir portföy “çok iş” göstermekten çok doğru işi göstermektir. İlk ekranınız net ve güçlü olmalı.\n\n![Çalışma masası](https://images.unsplash.com/photo-1498050108023-c5249f4df085)\n\n## 1) Değer önerisi tek cümle olsun\n\n> “B2B SaaS ekipleri için kullanıcı odaklı ürün tasarlıyorum.”\n\n## 2) Vaka çalışması kurgusu\n\n1. Problem ve bağlam\n2. Hedef metrik\n3. Süreç ve kararlar\n4. Sonuç ve öğrenimler\n\nKısa ama net bir anlatı, fark yaratır.",
                "Kariyer",
                "https://images.unsplash.com/photo-1521737604893-d14cc237f11d",
                PostStatus.Published,
                45
            ),
            (
                "Mülakat Öncesi 7 Günlük Hazırlık Planı",
                "Bir haftada sistematik hazırlık: teknik tekrar, örnek problem çözümü ve hikâye anlatımı.",
                "# 1. Gün: Rol ve şirket analizi\n\nİlanı satır satır okuyun. Rolün temel ve tercih ettiği yetkinlikleri ayırın.\n\n## 2. Gün: Teknik tekrar\n\n- Temel algoritmalar\n- Kullandığınız dilin kritik özellikleri\n\n## 3. Gün: Proje hikâyeleştirme\n\nProblem -> Çözüm -> Sonuç formatını kısa notlarla hazırlayın.\n\n## 4-7. Gün\n\nMock mülakat, portföy düzeni ve kısa tekrarlarla ilerleyin.\n\nNet bir plan, stres yönetimini kolaylaştırır.",
                "Kariyer",
                "https://images.unsplash.com/photo-1521737604893-d14cc237f11d",
                PostStatus.Published,
                60
            ),
            (
                "Kapadokya’da 2 Gün: Gün Doğumu, Vadi Yürüyüşü, Fotoğraf Rotaları",
                "Kısa ama dolu bir Kapadokya planı: balon seyri, vadi yürüyüşleri ve fotoğraf noktaları.",
                "# 1. Gün: Göreme ve gün doğumu\n\nBalon izlemek için gün doğumunda yola çıkın. Seyir noktaları erken doluyor.\n\n![Kapadokya sabahı](https://images.unsplash.com/photo-1524492412937-b28074a5d7da)\n\n## Öğle: Göreme Açık Hava Müzesi\n\nMüze içinde 1-1.5 saat ayırın. Freskler etkileyici.\n\n![Göreme manzara](https://images.unsplash.com/photo-1542038784456-1ea8e935640e)\n\n## Akşam: Gün batımı\n\nLove Valley ve Uçhisar civarı güzel seçenekler.\n\n![Gün batımı](https://images.unsplash.com/photo-1500530855697-b586d89ba3ee)\n\n# 2. Gün: Vadi yürüyüşü\n\nRose Valley yürüyüşü 2-3 saat sürer. Yanınıza su alın.\n\nKısa sürede çok şey görmek isteyenler için ideal bir rota.",
                "Gezi",
                "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee",
                PostStatus.Published,
                75
            ),
            (
                "İstanbul’da 1 Gün: Yürüyüş Rotaları ve Lezzet Durakları",
                "Sadece bir gününüz varsa, tarihi yarımada odaklı bu yürüyüş rotası yeterince dolu ve keyifli.",
                "# Sabah: Tarihi yarımada\n\nAyasofya, Sultanahmet ve Gülhane Parkı üçgeninde yürüyüş yapın. Erken saatler kalabalığı azaltır.\n\n![İstanbul sokakları](https://images.unsplash.com/photo-1469474968028-56623f02e42e)\n\n## Öğle: Eminönü ve Galata\n\nBalık ekmek ve Galata Köprüsü yürüyüşü kısa ama güzel bir mola sağlar.\n\n![Galata](https://images.unsplash.com/photo-1505761671935-60b3a7427bad)\n\n## Akşam: Karaköy\n\nKüçük kahveciler ve sahil hattı günün yorgunluğunu alır.\n\nBir günde çok yer görmek isteyenler için en verimli rota bu.",
                "Gezi",
                "https://images.unsplash.com/photo-1469474968028-56623f02e42e",
                PostStatus.Published,
                90
            ),
            (
                "Notlar: Haftalık Öğrenme Rutini Kurmak",
                "Dağılmadan ilerlemek için haftalık öğrenme planı nasıl kurulur? Kısa ve uygulanabilir bir model.",
                "# Neden rutin?\n\nRutin, motivasyonun düştüğü zamanlarda bile ilerleme sağlar. Önemli olan süreklilik.\n\n![Notlar](https://images.unsplash.com/photo-1485988412941-77a35537dae4)\n\n## Önerilen şablon\n\n1. Pazartesi: Hedef belirleme\n2. Salı-Perşembe: Uygulama\n3. Cuma: Gözden geçirme\n4. Hafta sonu: Küçük proje\n\n## Küçük bir örnek\n\n```txt\nHafta 1: SQL tekrar\n- Günde 30 dk SELECT + JOIN\n- Cuma: mini rapor\n```\n\nNet ve küçük hedefler, sürdürülebilirliği artırır.",
                "Notlar",
                "https://images.unsplash.com/photo-1485988412941-77a35537dae4",
                PostStatus.Published,
                110
            ),
            (
                "Kişisel Bilgi Yönetimi: Second Brain Kurmak",
                "Not alma, etiketleme ve düzenli gözden geçirme ile bilgiyi kalıcı hale getiren bir sistem kurun.",
                "# Second brain neden gerekli?\n\nZihninizi arşiv yerine üretim alanı olarak kullanmak için bilgiyi dışsallaştırmak gerekir. Amaç: notları saklamak değil, yeniden kullanmak.\n\n![Çalışma alanı](https://images.unsplash.com/photo-1506784365847-bbad939e9335)\n\n## 1) Yakalama\n\nAklınıza gelen her şeyi tek bir yerde toplayın.\n\n## 2) Düzenleme\n\nNotları konu değil amaç odaklı gruplayın.\n\n## 3) Üretim\n\nNotu yazıya, sunuma veya projeye dönüştürün.\n\nSistem basit ama düzenli olursa gerçek değer üretir.",
                "Kişisel Gelişim",
                "https://images.unsplash.com/photo-1506784365847-bbad939e9335",
                PostStatus.Published,
                130
            ),
            (
                "Frontend Notları: Tasarım Sisteminde Tipografi Hiyerarşisi",
                "Tipografi hiyerarşisi, arayüzde okunabilirliği ve görsel tutarlılığı belirler.",
                "# Neden tipografi hiyerarşisi?\n\nKullanıcı sayfayı tararken başlık, alt başlık ve gövde metnini ayırır. Bu ayrım net değilse içerik yorucu olur.\n\n![Tipografi](https://images.unsplash.com/photo-1498050108023-c5249f4df085)\n\n## Öneri seti\n\n- Başlık: 32-36px\n- Alt başlık: 20-24px\n- Gövde: 15-17px\n\n## CSS örneği\n\n```css\n:root {\n  --text-title: 34px;\n  --text-subtitle: 22px;\n  --text-body: 16px;\n}\n```\n\nBasit bir ölçek bile tasarımı daha profesyonel gösterir.",
                "Frontend",
                "https://images.unsplash.com/photo-1498050108023-c5249f4df085",
                PostStatus.Published,
                150
            ),
            (
                "Backend Notları: Loglama Stratejisi Kurmak",
                "Doğru loglama, hem hata ayıklamayı hem de ürün gözlemini iyileştirir.",
                "# Loglama neden kritik?\n\nLog, sadece hata yakalamak için değil; ürün davranışını anlamak için de kullanılır.\n\n![Loglar](https://images.unsplash.com/photo-1515879218367-8466d910aaa4)\n\n## Log seviyesi önerisi\n\n- Information: iş akışı\n- Warning: beklenmeyen durumlar\n- Error: hata ve exception\n\n## Basit bir örnek\n\n```csharp\n_logger.LogInformation(\"User created: {UserId}\", user.Id);\n```\n\nİyi loglama, canlı ortamda güvenlik ve hız sağlar.",
                "Backend",
                "https://images.unsplash.com/photo-1515879218367-8466d910aaa4",
                PostStatus.Draft,
                0
            )
        };

        var posts = new List<Post>();

        var targetPostCount = Math.Max(1, _opt.Posts);
        for (int i = 0; i < targetPostCount; i++)
        {
            var seed = seedPosts[i % seedPosts.Count];
            var title = seed.Title;
            if (i >= seedPosts.Count)
                title = $"{seed.Title} (Ek {i - seedPosts.Count + 1})";

            var p = new Post
            {
                Title = title,
                Summary = seed.Summary,
                Content = seed.Content,
                CoverImageUrl = seed.Cover,
                Status = seed.Status,
                Language = LanguageCode.Tr
            };

            p.CategoryId = categoryByName.TryGetValue(seed.CategoryName, out var cat)
                ? cat.Id
                : categories[rnd.Next(categories.Count)].Id;
            p.AuthorId = allAuthors[rnd.Next(allAuthors.Count)].Id;

            p.Language = LanguageCode.Tr;
            p.Slug = await GenerateUniquePostSlug(p.Title, p.Language, ct);

            if (p.Status == PostStatus.Published)
                p.PublishedAt = DateTimeOffset.UtcNow.AddDays(-Math.Max(1, seed.DaysAgo));

            p.ViewCount = PickViews(p.Status);

            posts.Add(p);
        }

        _db.Posts.AddRange(posts);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 6) PostTags (2-6 tag published, 0-3 draft)
        // ------------------------------------------------------------
        var postTags = new List<PostTag>();

        foreach (var p in posts)
        {
            var tagCount = PickTagCount(p.Status);
            var chosen = tags.OrderBy(_ => rnd.Next()).Take(tagCount).ToList();

            foreach (var t in chosen)
                postTags.Add(new PostTag { PostId = p.Id, TagId = t.Id });
        }

        postTags = postTags
            .GroupBy(x => new { x.PostId, x.TagId })
            .Select(g => g.First())
            .ToList();

        _db.PostTags.AddRange(postTags);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 7) Comments (published postlarda)
        // ------------------------------------------------------------
        var publishedPosts = posts.Where(x => x.Status == PostStatus.Published).ToList();
        var normalUsers = users; // role user

        var commentFaker = new Faker<Comment>("tr")
            .RuleFor(c => c.Content, f => f.Lorem.Sentences(2));

        var comments = new List<Comment>();

        foreach (var p in publishedPosts)
        {
            var count = rnd.Next(_opt.CommentsPerPostMin, _opt.CommentsPerPostMax + 1);
            for (int i = 0; i < count; i++)
            {
                var c = commentFaker.Generate();
                c.PostId = p.Id;

                // %70 Approved, %25 Pending, %5 Spam
                var roll = rnd.NextDouble();
                c.Status = roll < 0.70 ? CommentStatus.Approved :
                           roll < 0.95 ? CommentStatus.Pending :
                                         CommentStatus.Spam;

                c.LikeCount = 0;
                c.DislikeCount = 0;

                // yarÄ± guest / yarÄ± user
                if (rnd.NextDouble() < 0.5 && normalUsers.Count > 0)
                {
                    var u = normalUsers[rnd.Next(normalUsers.Count)];
                    c.UserId = u.Id;
                    c.GuestName = null;
                    c.GuestEmail = null;
                }
                else
                {
                    c.UserId = null;
                    c.GuestName = fakerTr.Name.FullName();
                    c.GuestEmail = fakerTr.Internet.Email().ToLowerInvariant();
                }

                comments.Add(c);
            }
        }

        _db.Comments.AddRange(comments);
        await _db.SaveChangesAsync(ct);

        // Replies (level 1)
        var replies = new List<Comment>();
        foreach (var parent in comments.Where(c => c.Status == CommentStatus.Approved))
        {
            if (rnd.NextDouble() > 0.35) continue;

            var replyCount = rnd.Next(1, 3);
            for (int i = 0; i < replyCount; i++)
            {
                var r = commentFaker.Generate();
                r.PostId = parent.PostId;
                r.ParentCommentId = parent.Id;

                var roll = rnd.NextDouble();
                r.Status = roll < 0.80 ? CommentStatus.Approved :
                           roll < 0.95 ? CommentStatus.Pending :
                                         CommentStatus.Spam;

                r.LikeCount = 0;
                r.DislikeCount = 0;

                if (rnd.NextDouble() < 0.5 && normalUsers.Count > 0)
                {
                    var u = normalUsers[rnd.Next(normalUsers.Count)];
                    r.UserId = u.Id;
                    r.GuestName = null;
                    r.GuestEmail = null;
                }
                else
                {
                    r.UserId = null;
                    r.GuestName = fakerTr.Name.FullName();
                    r.GuestEmail = fakerTr.Internet.Email().ToLowerInvariant();
                }

                replies.Add(r);
            }
        }

        if (replies.Count > 0)
        {
            _db.Comments.AddRange(replies);
            await _db.SaveChangesAsync(ct);
        }

        // Replies to replies (level 2)
        var subReplies = new List<Comment>();
        foreach (var parent in replies.Where(c => c.Status == CommentStatus.Approved))
        {
            if (rnd.NextDouble() > 0.25) continue;

            var replyCount = rnd.Next(1, 3);
            for (int i = 0; i < replyCount; i++)
            {
                var r = commentFaker.Generate();
                r.PostId = parent.PostId;
                r.ParentCommentId = parent.Id;

                var roll = rnd.NextDouble();
                r.Status = roll < 0.80 ? CommentStatus.Approved :
                           roll < 0.95 ? CommentStatus.Pending :
                                         CommentStatus.Spam;

                r.LikeCount = 0;
                r.DislikeCount = 0;

                if (rnd.NextDouble() < 0.5 && normalUsers.Count > 0)
                {
                    var u = normalUsers[rnd.Next(normalUsers.Count)];
                    r.UserId = u.Id;
                    r.GuestName = null;
                    r.GuestEmail = null;
                }
                else
                {
                    r.UserId = null;
                    r.GuestName = fakerTr.Name.FullName();
                    r.GuestEmail = fakerTr.Internet.Email().ToLowerInvariant();
                }

                subReplies.Add(r);
            }
        }

        if (subReplies.Count > 0)
        {
            _db.Comments.AddRange(subReplies);
            await _db.SaveChangesAsync(ct);
        }

        // Reactions (auth required)
        var allComments = comments.Concat(replies).Concat(subReplies).ToList();
        var approvedComments = allComments.Where(c => c.Status == CommentStatus.Approved).ToList();
        var reactions = new List<CommentReaction>();

        foreach (var c in approvedComments)
        {
            if (normalUsers.Count == 0) break;

            var take = rnd.Next(0, Math.Min(6, normalUsers.Count) + 1);
            var chosenUsers = normalUsers.OrderBy(_ => rnd.Next()).Take(take).ToList();

            foreach (var u in chosenUsers)
            {
                var type = rnd.NextDouble() < 0.75 ? CommentReactionType.Like : CommentReactionType.Dislike;
                reactions.Add(new CommentReaction
                {
                    CommentId = c.Id,
                    UserId = u.Id,
                    Type = type
                });
            }
        }

        reactions = reactions
            .GroupBy(x => new { x.CommentId, x.UserId })
            .Select(g => g.First())
            .ToList();

        if (reactions.Count > 0)
        {
            _db.CommentReactions.AddRange(reactions);

            var likeCounts = reactions
                .Where(x => x.Type == CommentReactionType.Like)
                .GroupBy(x => x.CommentId)
                .ToDictionary(g => g.Key, g => g.LongCount());

            var dislikeCounts = reactions
                .Where(x => x.Type == CommentReactionType.Dislike)
                .GroupBy(x => x.CommentId)
                .ToDictionary(g => g.Key, g => g.LongCount());

            foreach (var c in approvedComments)
            {
                c.LikeCount = likeCounts.TryGetValue(c.Id, out var lc) ? lc : 0;
                c.DislikeCount = dislikeCounts.TryGetValue(c.Id, out var dc) ? dc : 0;
            }

            await _db.SaveChangesAsync(ct);
        }

        // ------------------------------------------------------------
        // 8) Favorites (published posts arasÄ±ndan)
        // ------------------------------------------------------------
        var favorites = new List<UserFavoritePost>();

        foreach (var u in normalUsers)
        {
            var count = rnd.Next(_opt.FavoritesPerUserMin, _opt.FavoritesPerUserMax + 1);
            var picks = publishedPosts.OrderBy(_ => rnd.Next()).Take(count).ToList();

            foreach (var p in picks)
            {
                favorites.Add(new UserFavoritePost
                {
                    UserId = u.Id,
                    PostId = p.Id
                });
            }
        }

        favorites = favorites
            .GroupBy(x => new { x.UserId, x.PostId })
            .Select(g => g.First())
            .ToList();

        _db.UserFavoritePosts.AddRange(favorites);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 9) Settings + FeaturedPost (en Ã§ok okunanlardan seÃ§)
        // ------------------------------------------------------------
        var featured = publishedPosts
            .OrderByDescending(p => p.ViewCount)
            .Take(Math.Min(8, publishedPosts.Count))
            .OrderBy(_ => rnd.Next())
            .FirstOrDefault();

        var settings = await _db.SiteSettings.FirstOrDefaultAsync(ct);
        if (settings is null)
        {
            settings = new SiteSettings
            {
                ThemeMode = "Auto",
                NewsletterEnabled = true,
                FeaturedPostId = featured?.Id,
                ViewCountDelayMs = 10000
            };
            _db.SiteSettings.Add(settings);
        }
        else
        {
            settings.FeaturedPostId = featured?.Id;
        }

        var settingsTranslations = new[]
        {
            new SiteSettingsTranslation
            {
                SiteSettings = settings,
                Language = LanguageCode.Tr,
                SiteTitle = "Bilgi Blogu",
                SiteDescription = "Teknoloji, gezi ve kariyer Ã¼zerine paylaÅŸÄ±mlar",
                NewsletterTitle = "Yeni yazÄ±lardan haberdar ol",
                NewsletterDescription = "Haftada bir e-posta, spam yok"
            },
            new SiteSettingsTranslation
            {
                SiteSettings = settings,
                Language = LanguageCode.En,
                SiteTitle = "My Blog",
                SiteDescription = "Tech â€¢ Travel â€¢ Career",
                NewsletterTitle = "Newsletter",
                NewsletterDescription = "Weekly email, no spam"
            }
        };

        _db.SiteSettingsTranslations.AddRange(settingsTranslations);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Seeding completed.");
        _logger.LogInformation("Admin credentials: {Email} / {Password}", _opt.AdminEmail, _opt.AdminPassword);
    }

    private async Task<string> GenerateUniquePostSlug(string title, LanguageCode language, CancellationToken ct)
    {
        var baseSlug = Slugify(title);
        var slug = baseSlug;
        var i = 2;

        while (await _db.Posts.AnyAsync(x => x.Slug == slug && x.Language == language, ct))
        {
            slug = $"{baseSlug}-{i}";
            i++;
        }

        return slug;
    }

    private static string Slugify(string text)
    {
        text = text.Trim().ToLowerInvariant();
        var chars = text.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }
}

