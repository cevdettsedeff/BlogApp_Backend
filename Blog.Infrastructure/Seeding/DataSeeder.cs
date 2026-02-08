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

        var hasAny = await _db.Users.AnyAsync(ct)
                     || await _db.Posts.AnyAsync(ct)
                     || await _db.Categories.AnyAsync(ct);

        if (hasAny)
        {
            _logger.LogInformation("Database already has data. Skipping seed.");
            return;
        }

        _logger.LogInformation("Seeding started...");

        var rnd = new Random(42);
        var fakerTr = new Faker("tr");

        // ============================================================
        // 1) Categories
        // ============================================================
        var categoryData = new (string Tr, string En)[]
        {
            ("Teknoloji", "Technology"),
            ("Gezi", "Travel"),
            ("Kariyer", "Career"),
            ("Yazılım", "Software"),
            ("Kişisel Gelişim", "Personal Development"),
            ("Notlar", "Notes"),
            ("Backend", "Backend"),
            ("Frontend", "Frontend")
        };

        var categorySlice = categoryData.Take(Math.Max(1, _opt.Categories)).ToArray();
        var categories = categorySlice.Select(_ => new Category()).ToList();

        _db.Categories.AddRange(categories);
        await _db.SaveChangesAsync(ct);

        var categoryTranslations = new List<CategoryTranslation>();
        for (int i = 0; i < categories.Count; i++)
        {
            categoryTranslations.Add(new CategoryTranslation
            {
                CategoryId = categories[i].Id,
                Language = LanguageCode.Tr,
                Name = categorySlice[i].Tr,
                Slug = Slugify(categorySlice[i].Tr)
            });
            categoryTranslations.Add(new CategoryTranslation
            {
                CategoryId = categories[i].Id,
                Language = LanguageCode.En,
                Name = categorySlice[i].En,
                Slug = Slugify(categorySlice[i].En)
            });
        }

        _db.CategoryTranslations.AddRange(categoryTranslations);
        await _db.SaveChangesAsync(ct);

        var catByTr = new Dictionary<string, Category>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < categories.Count; i++)
            catByTr[categorySlice[i].Tr] = categories[i];

        // ============================================================
        // 2) Tags
        // ============================================================
        var tagData = new (string Slug, string TrName, string EnName)[]
        {
            ("dotnet", ".NET", ".NET"),
            ("csharp", "C#", "C#"),
            ("postgresql", "PostgreSQL", "PostgreSQL"),
            ("entity-framework", "Entity Framework", "Entity Framework"),
            ("clean-architecture", "Temiz Mimari", "Clean Architecture"),
            ("react", "React", "React"),
            ("typescript", "TypeScript", "TypeScript"),
            ("docker", "Docker", "Docker"),
            ("devops", "DevOps", "DevOps"),
            ("kubernetes", "Kubernetes", "Kubernetes"),
            ("kariyer", "Kariyer", "Career"),
            ("mulakat", "Mülakat", "Interview"),
            ("cv", "CV", "Resume"),
            ("junior", "Junior", "Junior"),
            ("backend", "Backend", "Backend"),
            ("gezi", "Gezi", "Travel"),
            ("rota", "Rota", "Route"),
            ("ucak", "Uçak", "Flight"),
            ("sehir", "Şehir", "City"),
            ("fotograf", "Fotoğraf", "Photography"),
            ("notlar", "Notlar", "Notes"),
            ("kisisel-gelisim", "Kişisel Gelişim", "Personal Development"),
            ("frontend", "Frontend", "Frontend"),
            ("verimlilik", "Verimlilik", "Productivity"),
            ("ai", "Yapay Zeka", "Artificial Intelligence"),
            ("nextjs", "Next.js", "Next.js"),
            ("testing", "Test", "Testing"),
            ("performans", "Performans", "Performance"),
            ("guvenlik", "Güvenlik", "Security"),
            ("api-design", "API Tasarımı", "API Design")
        };

        var tags = tagData.Select(_ => new Tag()).ToList();
        _db.Tags.AddRange(tags);
        await _db.SaveChangesAsync(ct);

        var tagTranslations = new List<TagTranslation>();
        for (int i = 0; i < tags.Count; i++)
        {
            tagTranslations.Add(new TagTranslation
            {
                TagId = tags[i].Id,
                Language = LanguageCode.Tr,
                Name = tagData[i].TrName,
                Slug = tagData[i].Slug
            });
            tagTranslations.Add(new TagTranslation
            {
                TagId = tags[i].Id,
                Language = LanguageCode.En,
                Name = tagData[i].EnName,
                Slug = tagData[i].Slug
            });
        }

        _db.TagTranslations.AddRange(tagTranslations);
        await _db.SaveChangesAsync(ct);

        var tagBySlug = new Dictionary<string, Tag>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < tags.Count; i++)
            tagBySlug[tagData[i].Slug] = tags[i];

        // ============================================================
        // 3) Admin User
        // ============================================================
        var admin = new User
        {
            Email = _opt.AdminEmail.Trim().ToLowerInvariant(),
            DisplayName = "Cem Sedef",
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
                DisplayName = "Cem Sedef",
                Bio = "Full-stack developer ve blog platformu kurucusu. .NET, React ve PostgreSQL ile ölçeklenebilir sistemler geliştiriyor.",
                AvatarUrl = "https://api.dicebear.com/9.x/notionists/svg?seed=cem",
                LinkedInUrl = "https://linkedin.com/in/cemsedef"
            }
        };

        // ============================================================
        // 4) Named Users + AuthorProfiles
        // ============================================================
        var namedUsers = new (string Email, string Name, bool IsAuthor, string? Bio, string? Avatar, string? LinkedIn, string? Instagram)[]
        {
            ("elif.kaya@example.com",    "Elif Kaya",       true,  "Senior backend developer. Mikroservis, PostgreSQL optimizasyonu ve .NET ekosistemi üzerine 10 yıllık deneyim.",                "https://api.dicebear.com/9.x/notionists/svg?seed=elif",   "https://linkedin.com/in/elifkaya",     null),
            ("burak.yilmaz@example.com", "Burak Yılmaz",    true,  "Frontend engineer ve UI/UX meraklısı. React, Next.js ve tasarım sistemleri konusunda deneyimli.",                              "https://api.dicebear.com/9.x/notionists/svg?seed=burak",  "https://linkedin.com/in/burakyilmaz",  "https://instagram.com/burakdev"),
            ("ayse.demir@example.com",   "Ayşe Demir",      true,  "DevOps engineer ve cloud mimarı. AWS, Docker ve Kubernetes üzerine 7 yıllık deneyim.",                                        "https://api.dicebear.com/9.x/notionists/svg?seed=ayse",   "https://linkedin.com/in/aysedemir",    null),
            ("mert.ozkan@example.com",   "Mert Özkan",      true,  "Yazılım danışmanı ve kariyer koçu. İşe alım süreçleri, mülakat hazırlığı ve portföy geliştirme üzerine içerik üretiyor.",     "https://api.dicebear.com/9.x/notionists/svg?seed=mert",   "https://linkedin.com/in/mertozkan",    null),
            ("selin.arslan@example.com", "Selin Arslan",     true,  "Gezi yazarı ve fotoğrafçı. Türkiye ve Avrupa'yı keşfetmeyi, yürüyüş rotalarını ve yerel lezzetleri belgelemeyi seviyor.",     "https://api.dicebear.com/9.x/notionists/svg?seed=selin",  null,                                   "https://instagram.com/selingezgin"),
            ("can.tekin@example.com",    "Can Tekin",        true,  "Full-stack developer. C#, TypeScript ve sistem tasarımı üzerine teknik yazılar yazıyor. TDD savunucusu.",                     "https://api.dicebear.com/9.x/notionists/svg?seed=can",    "https://linkedin.com/in/cantekin",     null),
            ("zeynep.korkmaz@example.com","Zeynep Korkmaz",  true,  "Yazılım mühendisi. Kişisel gelişim, verimlilik ve öğrenme rutinleri konusunda deneyimli.",                                   "https://api.dicebear.com/9.x/notionists/svg?seed=zeynep", "https://linkedin.com/in/zeynepkorkmaz",null),
            ("emre.sahin@example.com",   "Emre Şahin",      true,  "AI/ML engineer. Doğal dil işleme, RAG sistemleri ve yapay zeka uygulamaları üzerine çalışıyor.",                              "https://api.dicebear.com/9.x/notionists/svg?seed=emre",   "https://linkedin.com/in/emresahin",    null),
            // Regular users
            ("deniz.celik@example.com",  "Deniz Çelik",     false, null, null, null, null),
            ("ahmet.polat@example.com",  "Ahmet Polat",     false, null, null, null, null),
            ("gizem.erdogan@example.com","Gizem Erdoğan",   false, null, null, null, null),
            ("onur.aksoy@example.com",   "Onur Aksoy",      false, null, null, null, null),
            ("melis.yildiz@example.com", "Melis Yıldız",    false, null, null, null, null),
            ("kaan.dogan@example.com",   "Kaan Doğan",      false, null, null, null, null),
            ("beren.kurt@example.com",   "Beren Kurt",      false, null, null, null, null),
            ("tolga.aydin@example.com",  "Tolga Aydın",     false, null, null, null, null),
        };

        var allUsers = new List<User>();
        foreach (var nu in namedUsers)
        {
            allUsers.Add(new User
            {
                Email = nu.Email,
                DisplayName = nu.Name,
                Role = UserRole.User,
                PasswordHash = _hasher.Hash("User123!"),
                EmailVerifiedAt = DateTimeOffset.UtcNow
            });
        }

        _db.Users.AddRange(allUsers);
        await _db.SaveChangesAsync(ct);

        for (int i = 0; i < namedUsers.Length; i++)
        {
            if (!namedUsers[i].IsAuthor) continue;
            authors.Add(new AuthorProfile
            {
                UserId = allUsers[i].Id,
                DisplayName = namedUsers[i].Name,
                Bio = namedUsers[i].Bio,
                AvatarUrl = namedUsers[i].Avatar,
                LinkedInUrl = namedUsers[i].LinkedIn,
                InstagramUrl = namedUsers[i].Instagram
            });
        }

        _db.AuthorProfiles.AddRange(authors);
        await _db.SaveChangesAsync(ct);

        var normalUsers = allUsers;
        var allAuthors = await _db.AuthorProfiles.AsNoTracking().ToListAsync(ct);
        var authorByName = allAuthors.ToDictionary(a => a.DisplayName, a => a, StringComparer.OrdinalIgnoreCase);

        // ============================================================
        // 5) Posts (TR + EN çifti)
        // ============================================================
        long PickViews(PostStatus status)
        {
            if (status != PostStatus.Published) return 0;
            var u = rnd.NextDouble();
            var scaled = Math.Pow(u, 0.25);
            return (long)(50 + scaled * 5000);
        }

        var seedPosts = SeedPostData.GetAll();
        var posts = new List<Post>();
        var targetPostCount = Math.Max(1, _opt.Posts);

        for (int i = 0; i < targetPostCount; i++)
        {
            var seed = seedPosts[i % seedPosts.Count];
            var suffix = i >= seedPosts.Count ? $" (Ek {i - seedPosts.Count + 1})" : "";
            var suffixEn = i >= seedPosts.Count ? $" (Extra {i - seedPosts.Count + 1})" : "";

            // TR
            var pTr = new Post
            {
                Title = seed.TrTitle + suffix,
                Summary = seed.TrSummary,
                Content = seed.TrContent,
                CoverImageUrl = seed.Cover,
                Status = seed.Status,
                Language = LanguageCode.Tr,
                CategoryId = catByTr.TryGetValue(seed.CategoryTr, out var cat) ? cat.Id : categories[rnd.Next(categories.Count)].Id,
                AuthorId = authorByName.TryGetValue(seed.AuthorName, out var auth) ? auth.Id : allAuthors[rnd.Next(allAuthors.Count)].Id,
                ViewCount = PickViews(seed.Status)
            };
            pTr.Slug = await GenerateUniquePostSlug(pTr.Title, pTr.Language, ct);
            if (pTr.Status == PostStatus.Published)
                pTr.PublishedAt = DateTimeOffset.UtcNow.AddDays(-Math.Max(1, seed.DaysAgo));
            posts.Add(pTr);

            // EN
            var pEn = new Post
            {
                Title = seed.EnTitle + suffixEn,
                Summary = seed.EnSummary,
                Content = seed.EnContent,
                CoverImageUrl = seed.Cover,
                Status = seed.Status,
                Language = LanguageCode.En,
                CategoryId = pTr.CategoryId,
                AuthorId = pTr.AuthorId,
                ViewCount = PickViews(seed.Status)
            };
            pEn.Slug = await GenerateUniquePostSlug(pEn.Title, pEn.Language, ct);
            if (pEn.Status == PostStatus.Published)
                pEn.PublishedAt = pTr.PublishedAt;
            posts.Add(pEn);
        }

        _db.Posts.AddRange(posts);
        await _db.SaveChangesAsync(ct);

        // ============================================================
        // 6) PostTags
        // ============================================================
        var postTags = new List<PostTag>();
        for (int i = 0; i < targetPostCount; i++)
        {
            var seed = seedPosts[i % seedPosts.Count];
            var trPost = posts[i * 2];
            var enPost = posts[i * 2 + 1];

            foreach (var slug in seed.TagSlugs)
            {
                if (!tagBySlug.TryGetValue(slug, out var tag)) continue;
                postTags.Add(new PostTag { PostId = trPost.Id, TagId = tag.Id });
                postTags.Add(new PostTag { PostId = enPost.Id, TagId = tag.Id });
            }
        }

        postTags = postTags.GroupBy(x => new { x.PostId, x.TagId }).Select(g => g.First()).ToList();
        _db.PostTags.AddRange(postTags);
        await _db.SaveChangesAsync(ct);

        // ============================================================
        // 7) Comments (3 seviye)
        // ============================================================
        var publishedPosts = posts.Where(x => x.Status == PostStatus.Published).ToList();
        var commentFaker = new Faker<Comment>("tr").RuleFor(c => c.Content, f => f.Lorem.Sentences(2));

        Comment MakeComment(Guid postId, Guid? parentId = null)
        {
            var c = commentFaker.Generate();
            c.PostId = postId;
            c.ParentCommentId = parentId;
            var roll = rnd.NextDouble();
            c.Status = roll < 0.70 ? CommentStatus.Approved : roll < 0.95 ? CommentStatus.Pending : CommentStatus.Spam;
            c.LikeCount = 0;
            c.DislikeCount = 0;
            if (rnd.NextDouble() < 0.5 && normalUsers.Count > 0)
            {
                c.UserId = normalUsers[rnd.Next(normalUsers.Count)].Id;
                c.GuestName = null;
                c.GuestEmail = null;
            }
            else
            {
                c.UserId = null;
                c.GuestName = fakerTr.Name.FullName();
                c.GuestEmail = fakerTr.Internet.Email().ToLowerInvariant();
            }
            return c;
        }

        var comments = new List<Comment>();
        foreach (var p in publishedPosts)
        {
            var count = rnd.Next(_opt.CommentsPerPostMin, _opt.CommentsPerPostMax + 1);
            for (int i = 0; i < count; i++)
                comments.Add(MakeComment(p.Id));
        }
        _db.Comments.AddRange(comments);
        await _db.SaveChangesAsync(ct);

        // Level 1 replies
        var replies = new List<Comment>();
        foreach (var parent in comments.Where(c => c.Status == CommentStatus.Approved))
        {
            if (rnd.NextDouble() > 0.35) continue;
            for (int i = 0; i < rnd.Next(1, 3); i++)
                replies.Add(MakeComment(parent.PostId, parent.Id));
        }
        if (replies.Count > 0) { _db.Comments.AddRange(replies); await _db.SaveChangesAsync(ct); }

        // Level 2 replies
        var subReplies = new List<Comment>();
        foreach (var parent in replies.Where(c => c.Status == CommentStatus.Approved))
        {
            if (rnd.NextDouble() > 0.25) continue;
            for (int i = 0; i < rnd.Next(1, 3); i++)
                subReplies.Add(MakeComment(parent.PostId, parent.Id));
        }
        if (subReplies.Count > 0) { _db.Comments.AddRange(subReplies); await _db.SaveChangesAsync(ct); }

        // ============================================================
        // 8) Comment Reactions
        // ============================================================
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
                reactions.Add(new CommentReaction
                {
                    CommentId = c.Id,
                    UserId = u.Id,
                    Type = rnd.NextDouble() < 0.75 ? CommentReactionType.Like : CommentReactionType.Dislike
                });
            }
        }

        reactions = reactions.GroupBy(x => new { x.CommentId, x.UserId }).Select(g => g.First()).ToList();
        if (reactions.Count > 0)
        {
            _db.CommentReactions.AddRange(reactions);
            var likeCounts = reactions.Where(x => x.Type == CommentReactionType.Like).GroupBy(x => x.CommentId).ToDictionary(g => g.Key, g => g.LongCount());
            var dislikeCounts = reactions.Where(x => x.Type == CommentReactionType.Dislike).GroupBy(x => x.CommentId).ToDictionary(g => g.Key, g => g.LongCount());
            foreach (var c in approvedComments)
            {
                c.LikeCount = likeCounts.TryGetValue(c.Id, out var lc) ? lc : 0;
                c.DislikeCount = dislikeCounts.TryGetValue(c.Id, out var dc) ? dc : 0;
            }
            await _db.SaveChangesAsync(ct);
        }

        // ============================================================
        // 9) Favorites
        // ============================================================
        var favorites = new List<UserFavoritePost>();
        foreach (var u in normalUsers)
        {
            var count = rnd.Next(_opt.FavoritesPerUserMin, _opt.FavoritesPerUserMax + 1);
            var picks = publishedPosts.OrderBy(_ => rnd.Next()).Take(count).ToList();
            foreach (var p in picks)
                favorites.Add(new UserFavoritePost { UserId = u.Id, PostId = p.Id });
        }
        favorites = favorites.GroupBy(x => new { x.UserId, x.PostId }).Select(g => g.First()).ToList();
        _db.UserFavoritePosts.AddRange(favorites);
        await _db.SaveChangesAsync(ct);

        // ============================================================
        // 10) SiteSettings + Translations
        // ============================================================
        var featured = publishedPosts.OrderByDescending(p => p.ViewCount).Take(Math.Min(8, publishedPosts.Count)).OrderBy(_ => rnd.Next()).FirstOrDefault();
        var settings = await _db.SiteSettings.FirstOrDefaultAsync(ct);
        if (settings is null)
        {
            settings = new SiteSettings { ThemeMode = "Auto", NewsletterEnabled = true, FeaturedPostId = featured?.Id, ViewCountDelayMs = 10000 };
            _db.SiteSettings.Add(settings);
        }
        else
        {
            settings.FeaturedPostId = featured?.Id;
        }

        _db.SiteSettingsTranslations.AddRange(new[]
        {
            new SiteSettingsTranslation { SiteSettings = settings, Language = LanguageCode.Tr, SiteTitle = "Bilgi Blogu", SiteDescription = "Teknoloji, gezi ve kariyer üzerine paylaşımlar", NewsletterTitle = "Yeni yazılardan haberdar ol", NewsletterDescription = "Haftada bir e-posta, spam yok" },
            new SiteSettingsTranslation { SiteSettings = settings, Language = LanguageCode.En, SiteTitle = "Knowledge Blog", SiteDescription = "Tech · Travel · Career", NewsletterTitle = "Stay Updated", NewsletterDescription = "Weekly email, no spam" }
        });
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
