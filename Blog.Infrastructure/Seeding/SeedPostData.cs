using Blog.Domain.Enums;

namespace Blog.Infrastructure.Seeding;

public record SeedPost(
    string TrTitle, string TrSummary, string TrContent,
    string EnTitle, string EnSummary, string EnContent,
    string CategoryTr, string Cover, PostStatus Status,
    int DaysAgo, string AuthorName, string[] TagSlugs);

public static class SeedPostData
{
    public static List<SeedPost> GetAll() => new()
    {
        // ── 1 ── Teknoloji / AI
        new(
            "RAG Mimarisi: Kurumsal Arama için Pratik Rehber",
            "RAG yaklaşımını veri hazırlığından izlenebilirliğe kadar adım adım ele alıyoruz.",
            """
            # RAG nedir ve neden işe yarar?

            RAG (Retrieval-Augmented Generation), üretken modeli kurum içi bilgiyle besleyip doğru kaynaklara dayandıran bir mimaridir.

            ![Kurumsal arama](https://images.unsplash.com/photo-1454165804606-c3d57bc86b40)

            ## 1) Veri hazırlığı

            PDF'leri sayfaya göre bölmek yerine, anlamlı parçalara ayırın. Chunk boyutu 300-500 token arasında ideal sonuç verir.

            ## 2) Retriever katmanı

            1. **Vektör arama** (top 20) — Embedding modeli ile semantic similarity
            2. **Re-ranker** (top 5) — Cross-encoder ile hassas sıralama

            ## 3) Kaynaklı cevap üretimi

            ```ts
            const chunk = {
              id: "policy-2024-12",
              text: content,
              metadata: { source: "policy.pdf", page: 12 },
            };
            ```

            ## Kapanış

            RAG, tek seferlik bir entegrasyon değil; yaşayan bir ürün.
            """,
            "RAG Architecture: A Practical Guide for Enterprise Search",
            "We walk through the RAG approach step by step, from data preparation to traceability.",
            """
            # What is RAG and why does it work?

            RAG (Retrieval-Augmented Generation) feeds internal knowledge into a generative model, grounding answers in real sources.

            ![Enterprise search](https://images.unsplash.com/photo-1454165804606-c3d57bc86b40)

            ## 1) Data preparation

            Instead of splitting PDFs by page, divide them into meaningful chunks. Chunk sizes of 300-500 tokens typically yield optimal results.

            ## 2) Retriever layer

            1. **Vector search** (top 20) — Semantic similarity via embedding model
            2. **Re-ranker** (top 5) — Precise ranking via cross-encoder

            ## 3) Cited answer generation

            ```ts
            const chunk = {
              id: "policy-2024-12",
              text: content,
              metadata: { source: "policy.pdf", page: 12 },
            };
            ```

            ## Closing thoughts

            RAG is not a one-time integration; it's a living product.
            """,
            "Teknoloji", "https://images.unsplash.com/photo-1551288049-bebda4e38f71",
            PostStatus.Published, 5, "Emre Şahin",
            new[] { "ai", "backend", "api-design" }
        ),

        // ── 2 ── Frontend / Next.js
        new(
            "Next.js 14 Route Handler: Cache ve Revalidate Stratejisi",
            "Route Handler ile küçük API'lerde cache-control ve ISR mantığını pratik bir örnekle anlatıyoruz.",
            """
            # Route Handler ile doğru cache kurgusu

            Route Handler, küçük API ihtiyaçları için hızlı ve temiz bir çözüm.

            ![Sunucu odası](https://images.unsplash.com/photo-1518770660439-4636190af475)

            ## Basit bir örnek

            ```ts
            export async function GET() {
              const response = await fetch('https://example.com/api/posts', {
                next: { revalidate: 120 },
              });
              const data = await response.json();
              return Response.json({ items: data.items });
            }
            ```

            ## On-demand revalidation

            ```ts
            import { revalidateTag } from 'next/cache';
            export async function POST() {
              revalidateTag('posts');
              return Response.json({ revalidated: true });
            }
            ```

            ## Kapanış

            Route Handler + revalidate kombinasyonu, küçük ekiplerde büyük performans kazandırır.
            """,
            "Next.js 14 Route Handler: Cache and Revalidation Strategy",
            "How to set up cache-control and ISR logic with Route Handlers in small APIs.",
            """
            # Getting cache right with Route Handlers

            Route Handlers provide a fast and clean solution for small API needs.

            ![Server room](https://images.unsplash.com/photo-1518770660439-4636190af475)

            ## A simple example

            ```ts
            export async function GET() {
              const response = await fetch('https://example.com/api/posts', {
                next: { revalidate: 120 },
              });
              const data = await response.json();
              return Response.json({ items: data.items });
            }
            ```

            ## On-demand revalidation

            ```ts
            import { revalidateTag } from 'next/cache';
            export async function POST() {
              revalidateTag('posts');
              return Response.json({ revalidated: true });
            }
            ```

            ## Closing thoughts

            The Route Handler + revalidate combination delivers big performance gains for small teams.
            """,
            "Frontend", "https://images.unsplash.com/photo-1488590528505-98d2b5aba04b",
            PostStatus.Published, 10, "Burak Yılmaz",
            new[] { "nextjs", "react", "typescript", "frontend", "performans" }
        ),

        // ── 3 ── Backend / PostgreSQL
        new(
            "PostgreSQL'de Index Stratejisi: Nerede, Nasıl?",
            "Index'ler performans kazandırır ama yanlış kullanım maliyeti yükseltir.",
            """
            # Index kullanımı: doğru yerde, doğru şekilde

            Her index bir yazma maliyetidir. Amaç: sorgu paterni ile index tipini eşleştirmek.

            ![Veritabanı](https://images.unsplash.com/photo-1461749280684-dccba630e2f6)

            ## 1) B-Tree

            ```sql
            CREATE INDEX idx_posts_created_at ON posts (created_at DESC);
            ```

            ## 2) GIN: Metin arama

            ```sql
            CREATE INDEX idx_posts_tsv ON posts USING gin(to_tsvector('turkish', content));
            ```

            ## 3) Partial index

            ```sql
            CREATE INDEX idx_published_posts ON posts (published_at DESC) WHERE status = 1;
            ```

            ## 4) İzleme

            - `pg_stat_statements` ile yavaş sorguları bulun
            - `EXPLAIN ANALYZE` ile planı doğrulayın

            Index, körü körüne değil; ölçümle eklenir.
            """,
            "PostgreSQL Index Strategy: Where and How?",
            "Indexes boost performance but misuse raises costs.",
            """
            # Using indexes: in the right place, the right way

            Every index is a write cost. The goal: matching query patterns with index types.

            ![Database](https://images.unsplash.com/photo-1461749280684-dccba630e2f6)

            ## 1) B-Tree

            ```sql
            CREATE INDEX idx_posts_created_at ON posts (created_at DESC);
            ```

            ## 2) GIN: Text search

            ```sql
            CREATE INDEX idx_posts_tsv ON posts USING gin(to_tsvector('english', content));
            ```

            ## 3) Partial indexes

            ```sql
            CREATE INDEX idx_published_posts ON posts (published_at DESC) WHERE status = 1;
            ```

            ## 4) Monitoring

            - Find slow queries with `pg_stat_statements`
            - Verify plans with `EXPLAIN ANALYZE`

            Add indexes by measurement, not by guessing.
            """,
            "Backend", "https://images.unsplash.com/photo-1461749280684-dccba630e2f6",
            PostStatus.Published, 18, "Elif Kaya",
            new[] { "postgresql", "backend", "performans" }
        ),

        // ── 4 ── Backend / C#
        new(
            "C# Minimal API ile Sayfalama ve Filtreleme",
            "Minimal API'de liste endpoint'lerini doğru sayfalama ve filtreleme ile üretmenin yolu.",
            """
            # Minimal API'de sayfalama

            ```csharp
            app.MapGet("/api/posts", async (int page, int size, AppDbContext db) =>
            {
                var query = db.Posts.AsNoTracking();
                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.PublishedAt)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync();
                return Results.Ok(new { items, total, page, size });
            });
            ```

            ## Cursor-based sayfalama

            ```csharp
            var items = await query
                .Where(x => x.PublishedAt < cursor)
                .OrderByDescending(x => x.PublishedAt)
                .Take(size)
                .ToListAsync();
            ```

            ![API geliştirme](https://images.unsplash.com/photo-1515879218367-8466d910aaa4)

            Kısa, temiz ve performanslı bir liste endpoint'i fark yaratır.
            """,
            "Pagination and Filtering with C# Minimal API",
            "The right way to build list endpoints with proper pagination and filtering.",
            """
            # Pagination in Minimal API

            ```csharp
            app.MapGet("/api/posts", async (int page, int size, AppDbContext db) =>
            {
                var query = db.Posts.AsNoTracking();
                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.PublishedAt)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync();
                return Results.Ok(new { items, total, page, size });
            });
            ```

            ## Cursor-based pagination

            ```csharp
            var items = await query
                .Where(x => x.PublishedAt < cursor)
                .OrderByDescending(x => x.PublishedAt)
                .Take(size)
                .ToListAsync();
            ```

            ![API development](https://images.unsplash.com/photo-1515879218367-8466d910aaa4)

            A clean and performant list endpoint makes a noticeable difference.
            """,
            "Backend", "https://images.unsplash.com/photo-1515879218367-8466d910aaa4",
            PostStatus.Published, 25, "Can Tekin",
            new[] { "csharp", "dotnet", "backend", "api-design" }
        ),

        // ── 5 ── Frontend / React
        new(
            "React'te Performans Sorunlarını Bulmak",
            "Profiler, memoization ve render izleme teknikleri ile performans darboğazlarını tespit edin.",
            """
            # Nereden başlamalı?

            Chrome DevTools ve React Profiler'ı birlikte kullanın. Önce sorunu netleştirin: render süresi mi, ağ gecikmesi mi?

            ![Performans](https://images.unsplash.com/photo-1487058792275-0ad4aaf24ca7)

            ## Memoization doğru yerde

            ```tsx
            const memoizedValue = useMemo(() => heavyCompute(data), [data]);
            ```

            Aşırı memoization yerine gerçekten pahalı hesaplamalara odaklanın.

            ## Virtualization

            Uzun listeler için `react-window` veya `react-virtuoso` kullanın.

            Performans optimizasyonu ölçümle yapılan bir disiplindir.
            """,
            "Finding Performance Issues in React",
            "Detect performance bottlenecks with Profiler, memoization, and render tracking.",
            """
            # Where to start?

            Use Chrome DevTools and React Profiler together. First clarify: render time or network latency?

            ![Performance](https://images.unsplash.com/photo-1487058792275-0ad4aaf24ca7)

            ## Memoization in the right place

            ```tsx
            const memoizedValue = useMemo(() => heavyCompute(data), [data]);
            ```

            Focus on truly expensive computations instead of excessive memoization.

            ## Virtualization

            Use `react-window` or `react-virtuoso` for long lists.

            Performance optimization is a discipline of measurement.
            """,
            "Frontend", "https://images.unsplash.com/photo-1487058792275-0ad4aaf24ca7",
            PostStatus.Published, 30, "Burak Yılmaz",
            new[] { "react", "typescript", "frontend", "performans" }
        ),

        // ── 6 ── Kariyer / Portföy
        new(
            "Portföyünüzü Ürün Gibi Tasarlamak",
            "Portföyünüzü net bir değer önerisi olarak tasarlamanız için adım adım yaklaşım.",
            """
            # Portföyünüz, ilk ürününüzdür

            İyi bir portföy "çok iş" göstermekten çok doğru işi göstermektir.

            ![Çalışma masası](https://images.unsplash.com/photo-1498050108023-c5249f4df085)

            ## 1) Değer önerisi tek cümle olsun

            > "B2B SaaS ekipleri için kullanıcı odaklı ürün tasarlıyorum."

            ## 2) Vaka çalışması kurgusu

            1. Problem ve bağlam
            2. Hedef metrik
            3. Süreç ve kararlar
            4. Sonuç ve öğrenimler

            ## 3) Canlı demo

            Deploy edilmiş bir proje, GitHub repo'sundan çok daha etkileyici.
            """,
            "Design Your Portfolio Like a Product",
            "A step-by-step approach to designing your portfolio as a clear value proposition.",
            """
            # Your portfolio is your first product

            A good portfolio shows the right work, not lots of work.

            ![Workspace](https://images.unsplash.com/photo-1498050108023-c5249f4df085)

            ## 1) One-sentence value proposition

            > "I design user-centered products for B2B SaaS teams."

            ## 2) Case study structure

            1. Problem and context
            2. Target metric
            3. Process and decisions
            4. Results and learnings

            ## 3) Live demo

            A deployed project is far more impressive than a GitHub repo.
            """,
            "Kariyer", "https://images.unsplash.com/photo-1521737604893-d14cc237f11d",
            PostStatus.Published, 35, "Mert Özkan",
            new[] { "kariyer", "cv", "frontend" }
        ),

        // ── 7 ── Kariyer / Mülakat
        new(
            "Mülakat Öncesi 7 Günlük Hazırlık Planı",
            "Bir haftada sistematik hazırlık: teknik tekrar, problem çözümü ve hikâye anlatımı.",
            """
            # 1. Gün: Rol ve şirket analizi

            İlanı satır satır okuyun. Şirketin ürününü kullanın.

            ## 2. Gün: Teknik tekrar

            - Temel veri yapıları ve algoritmalar
            - Kullandığınız dilin kritik özellikleri

            ## 3. Gün: Proje hikâyeleştirme

            STAR metoduyla Problem → Çözüm → Sonuç hazırlayın.

            ## 4. Gün: Mock mülakat

            ## 5. Gün: Davranışsal sorular

            Her soru için somut bir örnek hazırlayın.

            ## 6. Gün: Şirket kültürü araştırması

            ## 7. Gün: Dinlenme ve son tekrar

            Net bir plan, stres yönetimini kolaylaştırır.
            """,
            "7-Day Interview Preparation Plan",
            "Systematic preparation in one week: technical review, practice problems, and storytelling.",
            """
            # Day 1: Role and company analysis

            Read the job posting line by line. Use the company's product.

            ## Day 2: Technical review

            - Core data structures and algorithms
            - Critical features of your language

            ## Day 3: Project storytelling

            Use STAR method: Problem → Solution → Result.

            ## Day 4: Mock interview

            ## Day 5: Behavioral questions

            Have a concrete example for each question.

            ## Day 6: Company culture research

            ## Day 7: Rest and final review

            A clear plan makes stress management much easier.
            """,
            "Kariyer", "https://images.unsplash.com/photo-1521737604893-d14cc237f11d",
            PostStatus.Published, 45, "Mert Özkan",
            new[] { "kariyer", "mulakat", "junior" }
        ),

        // ── 8 ── Gezi / Kapadokya
        new(
            "Kapadokya'da 2 Gün: Gün Doğumu, Vadi Yürüyüşü, Fotoğraf Rotaları",
            "Kısa ama dolu bir Kapadokya planı: balon seyri, vadi yürüyüşleri ve fotoğraf noktaları.",
            """
            # 1. Gün: Göreme ve gün doğumu

            Balon izlemek için gün doğumunda yola çıkın. En iyi nokta Göreme Sunset Point karşısındaki tepe.

            ![Kapadokya](https://images.unsplash.com/photo-1524492412937-b28074a5d7da)

            ## Öğle: Göreme Açık Hava Müzesi

            Müze içinde 1-1.5 saat ayırın. Karanlık Kilise'yi kaçırmayın.

            ## Akşam: Love Valley ve Uçhisar

            # 2. Gün: Vadi yürüyüşü

            Rose Valley yürüyüşü 2-3 saat sürer. Yol boyunca kaya kiliseleri görebilirsiniz.

            ## Ihlara Vadisi alternatifi

            Belisırma köyüne kadar olan 4 km'lik bölüm en güzel kısım.

            Kısa sürede çok şey görmek isteyenler için ideal bir rota.
            """,
            "2 Days in Cappadocia: Sunrise, Valley Hikes, and Photo Routes",
            "A short but packed Cappadocia plan: balloon watching, valley hikes, and photography spots.",
            """
            # Day 1: Göreme and sunrise

            Head out at sunrise to watch the balloons.

            ![Cappadocia](https://images.unsplash.com/photo-1524492412937-b28074a5d7da)

            ## Noon: Göreme Open Air Museum

            Allocate 1-1.5 hours. Don't miss the Dark Church.

            ## Evening: Love Valley and Uçhisar

            # Day 2: Valley hike

            Rose Valley hike takes 2-3 hours. Rock churches along the way.

            ## Ihlara Valley alternative

            The 4 km section to Belisırma village is the most beautiful part.

            An ideal route for seeing a lot in a short time.
            """,
            "Gezi", "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee",
            PostStatus.Published, 55, "Selin Arslan",
            new[] { "gezi", "rota", "fotograf", "sehir" }
        ),

        // ── 9 ── Gezi / İstanbul
        new(
            "İstanbul'da 1 Gün: Yürüyüş Rotaları ve Lezzet Durakları",
            "Sadece bir gününüz varsa, tarihi yarımada odaklı bu yürüyüş rotası yeterince dolu ve keyifli.",
            """
            # Sabah: Tarihi yarımada

            Ayasofya, Sultanahmet ve Gülhane Parkı üçgeninde yürüyüş yapın.

            ![İstanbul](https://images.unsplash.com/photo-1469474968028-56623f02e42e)

            ## Öğle: Eminönü ve Galata

            Balık ekmek ve Galata Köprüsü yürüyüşü. Karaköy tarafında bir balıkçı tercih edin.

            ## Öğleden sonra: Karaköy → Beyoğlu

            Galata Kulesi'ne yürüyün, İstiklal Caddesi boyunca Taksim'e ilerleyin.

            ## Akşam: Kadıköy

            Vapur ile geçin. Çarşı içi sokakları ve sokak lezzetleri.

            Bir günde çok yer görmek isteyenler için en verimli rota.
            """,
            "1 Day in Istanbul: Walking Routes and Food Stops",
            "If you only have one day, this historic peninsula-focused walking route is packed and enjoyable.",
            """
            # Morning: Historic peninsula

            Walk the Hagia Sophia, Sultanahmet, and Gülhane Park triangle.

            ![Istanbul](https://images.unsplash.com/photo-1469474968028-56623f02e42e)

            ## Noon: Eminönü and Galata

            Fish sandwich and Galata Bridge walk. Try a fisherman on the Karaköy side.

            ## Afternoon: Karaköy → Beyoğlu

            Walk to Galata Tower, then along İstiklal Avenue toward Taksim.

            ## Evening: Kadıköy

            Take the ferry. Market streets and street food.

            The most efficient route for seeing a lot in one day.
            """,
            "Gezi", "https://images.unsplash.com/photo-1469474968028-56623f02e42e",
            PostStatus.Published, 65, "Selin Arslan",
            new[] { "gezi", "rota", "sehir", "fotograf" }
        ),

        // ── 10 ── Notlar / Öğrenme
        new(
            "Haftalık Öğrenme Rutini Kurmak",
            "Dağılmadan ilerlemek için haftalık öğrenme planı nasıl kurulur?",
            """
            # Neden rutin?

            Rutin, motivasyonun düştüğü zamanlarda bile ilerleme sağlar.

            ![Notlar](https://images.unsplash.com/photo-1485988412941-77a35537dae4)

            ## Önerilen şablon

            1. **Pazartesi:** Hedef belirleme
            2. **Salı-Perşembe:** Uygulama
            3. **Cuma:** Gözden geçirme
            4. **Hafta sonu:** Küçük proje veya blog yazısı

            ## Küçük bir örnek

            ```txt
            Hafta 1: SQL tekrar
            - Günde 30 dk SELECT + JOIN
            - Cuma: mini rapor
            ```

            Net ve küçük hedefler, sürdürülebilirliği artırır.
            """,
            "Building a Weekly Learning Routine",
            "How to set up a weekly learning plan to make progress without getting scattered.",
            """
            # Why routine?

            Routine enables progress even when motivation drops.

            ![Notes](https://images.unsplash.com/photo-1485988412941-77a35537dae4)

            ## Suggested template

            1. **Monday:** Set goals
            2. **Tuesday-Thursday:** Practice
            3. **Friday:** Review
            4. **Weekend:** Small project or blog post

            ## A small example

            ```txt
            Week 1: SQL review
            - 30 min daily SELECT + JOIN
            - Friday: mini report
            ```

            Clear and small goals increase sustainability.
            """,
            "Notlar", "https://images.unsplash.com/photo-1485988412941-77a35537dae4",
            PostStatus.Published, 75, "Zeynep Korkmaz",
            new[] { "notlar", "verimlilik", "kisisel-gelisim" }
        ),

        // ── 11 ── Kişisel Gelişim / Second Brain
        new(
            "Kişisel Bilgi Yönetimi: Second Brain Kurmak",
            "Not alma, etiketleme ve düzenli gözden geçirme ile bilgiyi kalıcı hale getirin.",
            """
            # Second brain neden gerekli?

            Zihninizi arşiv yerine üretim alanı olarak kullanmak için bilgiyi dışsallaştırmak gerekir.

            ![Çalışma alanı](https://images.unsplash.com/photo-1506784365847-bbad939e9335)

            ## PARA Metodu

            1. **Capture:** Tek yerde toplayın
            2. **Organize:** Amaç odaklı gruplayın
            3. **Distill:** Her notu özetleyin
            4. **Express:** Yazıya, sunuma veya projeye dönüştürün

            ## Araç önerileri

            - **Obsidian:** Backlink ve graph view
            - **Notion:** Veritabanı yapısı ile esnek
            - **Logseq:** Günlük not alma odaklı

            Sistem basit ama düzenli olursa gerçek değer üretir.
            """,
            "Personal Knowledge Management: Building a Second Brain",
            "Build a system that makes knowledge permanent through note-taking and regular review.",
            """
            # Why is a second brain necessary?

            To use your mind as a production space rather than an archive.

            ![Workspace](https://images.unsplash.com/photo-1506784365847-bbad939e9335)

            ## PARA Method

            1. **Capture:** Collect in one place
            2. **Organize:** Group by purpose
            3. **Distill:** Summarize each note
            4. **Express:** Turn into writing or projects

            ## Tool recommendations

            - **Obsidian:** Backlinks and graph view
            - **Notion:** Flexible database structure
            - **Logseq:** Daily note-taking focused

            A simple but consistent system produces real value.
            """,
            "Kişisel Gelişim", "https://images.unsplash.com/photo-1506784365847-bbad939e9335",
            PostStatus.Published, 85, "Zeynep Korkmaz",
            new[] { "kisisel-gelisim", "verimlilik", "notlar" }
        ),

        // ── 12 ── Frontend / Tipografi
        new(
            "Tasarım Sisteminde Tipografi Hiyerarşisi",
            "Tipografi hiyerarşisi, arayüzde okunabilirliği ve görsel tutarlılığı belirler.",
            """
            # Neden tipografi hiyerarşisi?

            Kullanıcı sayfayı tararken başlık ve gövde metnini ayırır. Bu ayrım net değilse içerik yorucu olur.

            ![Tipografi](https://images.unsplash.com/photo-1498050108023-c5249f4df085)

            ## CSS ile tipografi ölçeği

            ```css
            :root {
              --scale: 1.25;
              --text-base: 16px;
              --text-lg: calc(var(--text-base) * var(--scale));
              --text-xl: calc(var(--text-lg) * var(--scale));
            }
            ```

            ## Tailwind ile

            ```tsx
            <h1 className="text-3xl font-bold tracking-tight">Başlık</h1>
            <p className="text-base leading-relaxed">Gövde metni</p>
            ```

            Basit bir ölçek bile tasarımı profesyonel gösterir.
            """,
            "Typography Hierarchy in Design Systems",
            "Typography hierarchy determines readability and visual consistency in interfaces.",
            """
            # Why typography hierarchy?

            When users scan a page, they distinguish headings and body text.

            ![Typography](https://images.unsplash.com/photo-1498050108023-c5249f4df085)

            ## Type scale with CSS

            ```css
            :root {
              --scale: 1.25;
              --text-base: 16px;
              --text-lg: calc(var(--text-base) * var(--scale));
              --text-xl: calc(var(--text-lg) * var(--scale));
            }
            ```

            ## With Tailwind

            ```tsx
            <h1 className="text-3xl font-bold tracking-tight">Heading</h1>
            <p className="text-base leading-relaxed">Body text</p>
            ```

            Even a simple scale makes designs look more professional.
            """,
            "Frontend", "https://images.unsplash.com/photo-1498050108023-c5249f4df085",
            PostStatus.Published, 95, "Burak Yılmaz",
            new[] { "frontend", "react", "typescript" }
        ),

        // ── 13 ── Backend / Loglama
        new(
            "Loglama Stratejisi: Canlı Ortamda Gözlem",
            "Doğru loglama, hem hata ayıklamayı hem de ürün gözlemini iyileştirir.",
            """
            # Loglama neden kritik?

            Log, sadece hata yakalamak için değil; ürün davranışını anlamak için de kullanılır.

            ![Loglar](https://images.unsplash.com/photo-1515879218367-8466d910aaa4)

            ## Yapılandırılmış loglama

            ```csharp
            _logger.LogInformation("User created: {UserId} in {ElapsedMs}ms", user.Id, sw.ElapsedMilliseconds);
            ```

            ## Correlation ID

            ```csharp
            app.Use(async (context, next) => {
                context.Items["CorrelationId"] = Guid.NewGuid().ToString();
                await next();
            });
            ```

            İyi loglama, canlı ortamda güvenlik ve hız sağlar.
            """,
            "Logging Strategy: Observability in Production",
            "Proper logging improves both debugging and product observation.",
            """
            # Why is logging critical?

            Logs aren't just for catching errors; they're for understanding product behavior.

            ![Logs](https://images.unsplash.com/photo-1515879218367-8466d910aaa4)

            ## Structured logging

            ```csharp
            _logger.LogInformation("User created: {UserId} in {ElapsedMs}ms", user.Id, sw.ElapsedMilliseconds);
            ```

            ## Correlation ID

            ```csharp
            app.Use(async (context, next) => {
                context.Items["CorrelationId"] = Guid.NewGuid().ToString();
                await next();
            });
            ```

            Good logging provides confidence and speed in production.
            """,
            "Backend", "https://images.unsplash.com/photo-1515879218367-8466d910aaa4",
            PostStatus.Published, 100, "Elif Kaya",
            new[] { "csharp", "dotnet", "backend", "devops" }
        ),

        // ── 14 ── Yazılım / Docker
        new(
            "Docker ile .NET Uygulaması Konteynerize Etmek",
            "Dockerfile yazımından multi-stage build'e, .NET uygulamalarını Docker ile paketlemenin adımları.",
            """
            # Neden Docker?

            Docker, uygulamanızı ortam bağımsız çalıştırmanızı sağlar.

            ![Docker](https://images.unsplash.com/photo-1605745341112-85968b19335b)

            ## Multi-stage Dockerfile

            ```dockerfile
            FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
            WORKDIR /app
            EXPOSE 8080

            FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
            WORKDIR /src
            COPY ["Blog.Api/Blog.Api.csproj", "Blog.Api/"]
            RUN dotnet restore
            COPY . .
            RUN dotnet publish -c Release -o /app/publish

            FROM base AS final
            COPY --from=build /app/publish .
            ENTRYPOINT ["dotnet", "Blog.Api.dll"]
            ```

            ## docker-compose ile PostgreSQL

            ```yaml
            services:
              api:
                build: .
                ports: ["5000:8080"]
                depends_on: [db]
              db:
                image: postgres:16
                environment:
                  POSTGRES_DB: blog_db
                  POSTGRES_PASSWORD: postgres
            ```

            Docker, geliştirmeden üretime tutarlılık sağlar.
            """,
            "Containerizing a .NET Application with Docker",
            "From Dockerfile to multi-stage builds, steps for packaging .NET applications with Docker.",
            """
            # Why Docker?

            Docker lets you run your application independently of the environment.

            ![Docker](https://images.unsplash.com/photo-1605745341112-85968b19335b)

            ## Multi-stage Dockerfile

            ```dockerfile
            FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
            WORKDIR /app
            EXPOSE 8080

            FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
            WORKDIR /src
            COPY ["Blog.Api/Blog.Api.csproj", "Blog.Api/"]
            RUN dotnet restore
            COPY . .
            RUN dotnet publish -c Release -o /app/publish

            FROM base AS final
            COPY --from=build /app/publish .
            ENTRYPOINT ["dotnet", "Blog.Api.dll"]
            ```

            ## PostgreSQL with docker-compose

            ```yaml
            services:
              api:
                build: .
                ports: ["5000:8080"]
                depends_on: [db]
              db:
                image: postgres:16
                environment:
                  POSTGRES_DB: blog_db
                  POSTGRES_PASSWORD: postgres
            ```

            Docker provides consistency from development to production.
            """,
            "Yazılım", "https://images.unsplash.com/photo-1605745341112-85968b19335b",
            PostStatus.Published, 40, "Ayşe Demir",
            new[] { "docker", "dotnet", "devops", "backend" }
        ),

        // ── 15 ── Yazılım / Clean Architecture
        new(
            "Clean Architecture'da Handler Pattern",
            "Handler pattern ile use-case'leri izole etmenin ve test edilebilir kod yazmanın yolu.",
            """
            # Handler pattern nedir?

            Her use-case'i tek bir sınıfta izole eden bir yaklaşım.

            ![Mimari](https://images.unsplash.com/photo-1555949963-ff9fe0c870eb)

            ## Basit bir handler

            ```csharp
            public sealed class CreatePostHandler : ICreatePostHandler
            {
                private readonly IAppDbContext _db;
                public CreatePostHandler(IAppDbContext db) => _db = db;

                public async Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken ct)
                {
                    var post = new Post { Title = request.Title };
                    _db.Posts.Add(post);
                    await _db.SaveChangesAsync(ct);
                    return new CreatePostResponse(post.Id);
                }
            }
            ```

            ## Scrutor ile otomatik register

            ```csharp
            services.Scan(scan => scan
                .FromAssemblyOf<CreatePostHandler>()
                .AddClasses(c => c.Where(t => t.Name.EndsWith("Handler")))
                .AsImplementedInterfaces()
                .WithScopedLifetime());
            ```

            Handler pattern, projeniz büyüdükçe karmaşıklığı yönetilebilir tutar.
            """,
            "Handler Pattern in Clean Architecture",
            "How to isolate use-cases and write testable code with the handler pattern.",
            """
            # What is the handler pattern?

            An approach that isolates each use-case in a single class.

            ![Architecture](https://images.unsplash.com/photo-1555949963-ff9fe0c870eb)

            ## A simple handler

            ```csharp
            public sealed class CreatePostHandler : ICreatePostHandler
            {
                private readonly IAppDbContext _db;
                public CreatePostHandler(IAppDbContext db) => _db = db;

                public async Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken ct)
                {
                    var post = new Post { Title = request.Title };
                    _db.Posts.Add(post);
                    await _db.SaveChangesAsync(ct);
                    return new CreatePostResponse(post.Id);
                }
            }
            ```

            ## Auto-registration with Scrutor

            ```csharp
            services.Scan(scan => scan
                .FromAssemblyOf<CreatePostHandler>()
                .AddClasses(c => c.Where(t => t.Name.EndsWith("Handler")))
                .AsImplementedInterfaces()
                .WithScopedLifetime());
            ```

            The handler pattern keeps complexity manageable as your project grows.
            """,
            "Yazılım", "https://images.unsplash.com/photo-1555949963-ff9fe0c870eb",
            PostStatus.Published, 50, "Can Tekin",
            new[] { "csharp", "dotnet", "clean-architecture", "backend" }
        ),

        // ── 16 ── Backend / EF Core
        new(
            "Entity Framework Core: Performans İpuçları",
            "EF Core ile çalışırken performansı artırmak için bilmeniz gereken pratik teknikler.",
            """
            # EF Core performans temelleri

            EF Core güçlü bir ORM ama varsayılan davranışları her zaman optimal değil.

            ![Kod](https://images.unsplash.com/photo-1542831371-29b0f74f9713)

            ## 1) AsNoTracking

            ```csharp
            var posts = await _db.Posts.AsNoTracking().ToListAsync();
            ```

            Büyük listelerde %30-50 hız artışı sağlar.

            ## 2) Select ile projeksiyon

            ```csharp
            var summaries = await _db.Posts
                .Select(p => new { p.Title, p.Slug, p.PublishedAt })
                .ToListAsync();
            ```

            ## 3) AsSplitQuery

            ```csharp
            var posts = await _db.Posts
                .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
                .AsSplitQuery()
                .ToListAsync();
            ```

            Önce darboğazı bul, sonra iyileştir.
            """,
            "Entity Framework Core: Performance Tips",
            "Practical techniques to boost performance when working with EF Core.",
            """
            # EF Core performance fundamentals

            EF Core is powerful but its defaults aren't always optimal.

            ![Code](https://images.unsplash.com/photo-1542831371-29b0f74f9713)

            ## 1) AsNoTracking

            ```csharp
            var posts = await _db.Posts.AsNoTracking().ToListAsync();
            ```

            Provides 30-50% speed improvement on large lists.

            ## 2) Projection with Select

            ```csharp
            var summaries = await _db.Posts
                .Select(p => new { p.Title, p.Slug, p.PublishedAt })
                .ToListAsync();
            ```

            ## 3) AsSplitQuery

            ```csharp
            var posts = await _db.Posts
                .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
                .AsSplitQuery()
                .ToListAsync();
            ```

            Find the bottleneck first, then improve.
            """,
            "Backend", "https://images.unsplash.com/photo-1542831371-29b0f74f9713",
            PostStatus.Published, 15, "Elif Kaya",
            new[] { "entity-framework", "csharp", "dotnet", "performans", "backend" }
        ),

        // ── 17 ── Teknoloji / Güvenlik
        new(
            "Web API Güvenliği: JWT, CORS ve Rate Limiting",
            "API'nizi korumak için uygulamanız gereken temel güvenlik katmanları.",
            """
            # API güvenliği neden önemli?

            Açık bir API, saldırganlar için açık bir kapıdır.

            ![Güvenlik](https://images.unsplash.com/photo-1563013544-824ae1b704d3)

            ## 1) JWT Authentication

            Access token kısa ömürlü (15-60 dk), refresh token uzun ömürlü (7-30 gün) olmalı.

            ## 2) CORS

            ```csharp
            builder.Services.AddCors(opt => opt.AddPolicy("web", p =>
                p.WithOrigins("https://myblog.com").AllowAnyMethod().AllowAnyHeader()));
            ```

            ## 3) Rate Limiting (.NET 8)

            ```csharp
            builder.Services.AddRateLimiter(opt => opt
                .AddFixedWindowLimiter("api", c => {
                    c.Window = TimeSpan.FromMinutes(1);
                    c.PermitLimit = 60;
                }));
            ```

            Güvenlik, çok katmanlı bir yaklaşım gerektirir.
            """,
            "Web API Security: JWT, CORS, and Rate Limiting",
            "Essential security layers you should implement to protect your API.",
            """
            # Why is API security important?

            An open API is an open door for attackers.

            ![Security](https://images.unsplash.com/photo-1563013544-824ae1b704d3)

            ## 1) JWT Authentication

            Access tokens: short-lived (15-60 min), refresh tokens: long-lived (7-30 days).

            ## 2) CORS

            ```csharp
            builder.Services.AddCors(opt => opt.AddPolicy("web", p =>
                p.WithOrigins("https://myblog.com").AllowAnyMethod().AllowAnyHeader()));
            ```

            ## 3) Rate Limiting (.NET 8)

            ```csharp
            builder.Services.AddRateLimiter(opt => opt
                .AddFixedWindowLimiter("api", c => {
                    c.Window = TimeSpan.FromMinutes(1);
                    c.PermitLimit = 60;
                }));
            ```

            Security requires a multi-layered approach.
            """,
            "Teknoloji", "https://images.unsplash.com/photo-1563013544-824ae1b704d3",
            PostStatus.Published, 22, "Cem Sedef",
            new[] { "guvenlik", "dotnet", "backend", "api-design" }
        ),

        // ── 18 ── Yazılım / Testing
        new(
            "Unit Test Yazmaya Nereden Başlamalı?",
            "Test piramidi, ilk testinizi yazmak ve TDD'ye giriş için pratik rehber.",
            """
            # Test yazmak neden zor geliyor?

            İlk adım: en kritik iş mantığını test edin.

            ![Test](https://images.unsplash.com/photo-1516321318423-f06f85e504b3)

            ## Test piramidi

            - **Unit test:** Hızlı, izole, çok sayıda
            - **Integration test:** Veritabanı, API katmanı
            - **E2E test:** Az sayıda, yavaş

            ## İlk unit test

            ```csharp
            [Fact]
            public void Slugify_Should_Convert_Turkish_Characters()
            {
                var result = SlugHelper.Slugify("Merhaba Dünya");
                Assert.Equal("merhaba-dunya", result);
            }
            ```

            Mükemmel coverage değil; anlamlı coverage hedefleyin.
            """,
            "Where to Start Writing Unit Tests?",
            "A practical guide to the test pyramid, writing your first test, and getting started with TDD.",
            """
            # Why does writing tests feel hard?

            First step: test the most critical business logic.

            ![Testing](https://images.unsplash.com/photo-1516321318423-f06f85e504b3)

            ## Test pyramid

            - **Unit tests:** Fast, isolated, numerous
            - **Integration tests:** Database, API layer
            - **E2E tests:** Few, slow

            ## First unit test

            ```csharp
            [Fact]
            public void Slugify_Should_Convert_Special_Characters()
            {
                var result = SlugHelper.Slugify("Hello World");
                Assert.Equal("hello-world", result);
            }
            ```

            Don't aim for perfect coverage; aim for meaningful coverage.
            """,
            "Yazılım", "https://images.unsplash.com/photo-1516321318423-f06f85e504b3",
            PostStatus.Published, 60, "Can Tekin",
            new[] { "testing", "csharp", "dotnet", "clean-architecture" }
        ),

        // ── 19 ── Gezi / Antalya
        new(
            "Antalya Kaleiçi: Tarihi Sokaklar ve Deniz",
            "Antalya'nın tarihi merkezinde yürüyüş rotası, fotoğraf noktaları ve lezzet önerileri.",
            """
            # Kaleiçi neden özel?

            Osmanlı ve Roma döneminden kalma sokaklar, limanın hemen yanında.

            ![Kaleiçi](https://images.unsplash.com/photo-1507525428034-b723cf961d3e)

            ## Yürüyüş rotası

            Hadrian Kapısı'ndan başlayıp Yivli Minare'ye doğru inin. Dar sokaklarda kaybolmaktan korkmayın.

            ## Lezzet durakları

            Turistik mekanlardan bir sokak içeri girin, fiyat ve kalite farkı hissedilir.

            ## Fotoğraf ipuçları

            Sabah erken veya gün batımı en iyi ışık koşullarını sunar.

            Kaleiçi, yarım günde bile keyifle gezilebilir.
            """,
            "Antalya Kaleiçi: Historic Streets and the Sea",
            "Walking route, photo spots, and food recommendations in Antalya's historic center.",
            """
            # Why is Kaleiçi special?

            Streets from the Ottoman and Roman eras, right next to the harbor.

            ![Kaleiçi](https://images.unsplash.com/photo-1507525428034-b723cf961d3e)

            ## Walking route

            Start from Hadrian's Gate and head toward Yivli Minaret. Don't be afraid of getting lost.

            ## Food stops

            Go one street in from tourist spots — noticeable difference in price and quality.

            ## Photography tips

            Early morning or sunset offer the best lighting.

            Kaleiçi can be enjoyed even in half a day.
            """,
            "Gezi", "https://images.unsplash.com/photo-1507525428034-b723cf961d3e",
            PostStatus.Published, 80, "Selin Arslan",
            new[] { "gezi", "rota", "sehir", "fotograf" }
        ),

        // ── 20 ── Teknoloji / Prompt Engineering
        new(
            "LLM Uygulamalarında Prompt Engineering Temelleri",
            "Etkili prompt yazmanın kuralları: bağlam verme, format belirleme ve chain-of-thought.",
            """
            # Prompt neden önemli?

            Aynı model, farklı promptlarla çok farklı sonuçlar üretir.

            ![AI](https://images.unsplash.com/photo-1677442136019-21780ecad995)

            ## 1) Bağlam ver

            > "Sen bir kıdemli yazılım mühendisisin. Aşağıdaki kodu incele ve performans sorunlarını listele."

            ## 2) Format belirle

            Çıktının yapısını tanımlayın: JSON, markdown tablo, madde listesi.

            ## 3) Chain-of-thought

            > "Adım adım düşün ve her adımı açıkla."

            ## 4) Few-shot örnekler

            Birkaç girdi-çıktı örneği verin. Model, kalıbı öğrenir.

            İyi bir prompt, iyi bir mühendislik kararıdır.
            """,
            "Prompt Engineering Fundamentals for LLM Applications",
            "Rules for effective prompting: providing context, defining format, and chain-of-thought.",
            """
            # Why does the prompt matter?

            The same model produces very different results with different prompts.

            ![AI](https://images.unsplash.com/photo-1677442136019-21780ecad995)

            ## 1) Provide context

            > "You are a senior software engineer. Review the following code and list performance issues."

            ## 2) Define format

            Specify the output structure: JSON, markdown table, bullet list.

            ## 3) Chain-of-thought

            > "Think step by step and explain each step."

            ## 4) Few-shot examples

            Provide a few input-output examples. The model learns the pattern.

            A good prompt is a good engineering decision.
            """,
            "Teknoloji", "https://images.unsplash.com/photo-1677442136019-21780ecad995",
            PostStatus.Published, 8, "Emre Şahin",
            new[] { "ai", "verimlilik" }
        ),

        // ── 21 ── Backend / Loglama (Draft)
        new(
            "Backend Notları: Distributed Tracing ile Hata Takibi",
            "Mikroservis ortamında hata takibi için distributed tracing nasıl kurulur?",
            """
            # Distributed tracing neden gerekli?

            Monolitten mikroservise geçişte en büyük zorluk: bir isteğin hangi servislerden geçtiğini takip etmek.

            ## OpenTelemetry ile başlangıç

            ```csharp
            builder.Services.AddOpenTelemetry()
                .WithTracing(b => b
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter());
            ```

            ## Span ve trace kavramları

            Her HTTP isteği bir trace, her servis çağrısı bir span oluşturur.

            Taslak — devam edecek.
            """,
            "Backend Notes: Error Tracking with Distributed Tracing",
            "How to set up distributed tracing for error tracking in microservice environments.",
            """
            # Why is distributed tracing needed?

            The biggest challenge in monolith-to-microservice transition: tracking which services a request passes through.

            ## Getting started with OpenTelemetry

            ```csharp
            builder.Services.AddOpenTelemetry()
                .WithTracing(b => b
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter());
            ```

            ## Span and trace concepts

            Each HTTP request creates a trace, each service call creates a span.

            Draft — to be continued.
            """,
            "Backend", "https://images.unsplash.com/photo-1515879218367-8466d910aaa4",
            PostStatus.Draft, 0, "Elif Kaya",
            new[] { "dotnet", "devops", "backend" }
        ),
    };
}
