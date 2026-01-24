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
            .Select(name => new Category { Name = name, Slug = Slugify(name) })
            .ToList();

        _db.Categories.AddRange(categories);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 2) Tags
        // ------------------------------------------------------------
        var tagPool = new[]
        {
            "dotnet", "csharp", "postgresql", "entity-framework", "clean-architecture",
            "react", "typescript", "docker", "devops", "kubernetes",
            "kariyer", "mülakat", "cv", "junior", "backend",
            "gezi", "rota", "uçak", "şehir", "fotoğraf"
        };

        var tags = tagPool.Select(slug => new Tag
        {
            Name = slug.Replace("-", " "),
            Slug = slug
        }).ToList();

        _db.Tags.AddRange(tags);
        await _db.SaveChangesAsync(ct);

        // ------------------------------------------------------------
        // 3) Admin User (+ admin author)
        // ------------------------------------------------------------
        var admin = new User
        {
            Email = _opt.AdminEmail.Trim().ToLowerInvariant(),
            DisplayName = "Admin",
            Role = UserRole.Admin,
            PasswordHash = _hasher.Hash(_opt.AdminPassword)
        };
        _db.Users.Add(admin);
        await _db.SaveChangesAsync(ct);

        var authors = new List<AuthorProfile>
        {
            new AuthorProfile
            {
                UserId = admin.Id,
                DisplayName = "Admin",
                Bio = "Site yöneticisi.",
                AvatarUrl = null
            }
        };

        // ------------------------------------------------------------
        // 4) Normal Users + 일부 AuthorProfile
        // ------------------------------------------------------------
        var userFaker = new Faker<User>("tr")
            .RuleFor(x => x.Email, f => f.Internet.Email().ToLowerInvariant())
            .RuleFor(x => x.DisplayName, f => f.Name.FullName())
            .RuleFor(x => x.Role, _ => UserRole.User)
            .RuleFor(x => x.PasswordHash, _ => _hasher.Hash("User123!"));

        var users = userFaker.Generate(Math.Max(0, _opt.Users));
        _db.Users.AddRange(users);
        await _db.SaveChangesAsync(ct);

        // Yazar olacak user sayısı (yaklaşık %40)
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
        // 5) Posts (gerçekçi dağılım + viewcount + publishedAt)
        // ------------------------------------------------------------
        var allAuthors = await _db.AuthorProfiles.AsNoTracking().ToListAsync(ct);

        PostStatus PickStatus()
        {
            var roll = rnd.NextDouble();
            if (roll < 0.65) return PostStatus.Published;
            if (roll < 0.95) return PostStatus.Draft;

            // Eğer Archived enum’un yoksa bu satırı Draft'a çevir
            return Enum.IsDefined(typeof(PostStatus), "Archived")
                ? (PostStatus)Enum.Parse(typeof(PostStatus), "Archived")
                : PostStatus.Draft;
        }

        DateTimeOffset PickPublishedAt()
        {
            // %80 son 90 gün, %20 90-365 gün
            var roll = rnd.NextDouble();
            if (roll < 0.8) return DateTimeOffset.UtcNow.AddDays(-rnd.Next(1, 90));
            return DateTimeOffset.UtcNow.AddDays(-rnd.Next(90, 365));
        }

        long PickViews(PostStatus status)
        {
            if (status != PostStatus.Published) return 0;

            // Kuyruklu dağılım: çoğu düşük, azı yüksek
            var u = rnd.NextDouble();          // 0..1
            var scaled = Math.Pow(u, 0.25);    // kuyruğu büyütür
            return (long)(50 + scaled * 5000); // 50..5050
        }

        int PickTagCount(PostStatus status)
        {
            if (status == PostStatus.Published) return rnd.Next(2, 7);
            return rnd.Next(0, 4);
        }

        var postFaker = new Faker<Post>("tr")
            .RuleFor(p => p.Title, f => f.Lorem.Sentence(6, 3).TrimEnd('.'))
            .RuleFor(p => p.Summary, f => f.Lorem.Paragraphs(1))
            .RuleFor(p => p.Content, f => string.Join("\n\n", f.Lorem.Paragraphs(5)))
            .RuleFor(p => p.CoverImageUrl, f => f.Image.PicsumUrl());

        var posts = new List<Post>();

        for (int i = 0; i < Math.Max(1, _opt.Posts); i++)
        {
            var p = postFaker.Generate();

            p.CategoryId = categories[rnd.Next(categories.Count)].Id;
            p.AuthorId = allAuthors[rnd.Next(allAuthors.Count)].Id;

            p.Status = PickStatus();
            p.Slug = await GenerateUniquePostSlug(p.Title, ct);

            if (p.Status == PostStatus.Published)
                p.PublishedAt = PickPublishedAt();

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

                // yarı guest / yarı user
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

        // ------------------------------------------------------------
        // 8) Favorites (published posts arasından)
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
        // 9) Settings + FeaturedPost (en çok okunanlardan seç)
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
                SiteTitle = "My Blog",
                SiteDescription = "Tech • Travel • Career",
                ThemeMode = "Auto",
                NewsletterEnabled = true,
                NewsletterTitle = "Newsletter",
                NewsletterDescription = "Yeni yazılardan haberdar ol!",
                FeaturedPostId = featured?.Id
            };
            _db.SiteSettings.Add(settings);
        }
        else
        {
            settings.FeaturedPostId = featured?.Id;
        }

        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Seeding completed.");
        _logger.LogInformation("Admin credentials: {Email} / {Password}", _opt.AdminEmail, _opt.AdminPassword);
    }

    private async Task<string> GenerateUniquePostSlug(string title, CancellationToken ct)
    {
        var baseSlug = Slugify(title);
        var slug = baseSlug;
        var i = 2;

        while (await _db.Posts.AnyAsync(x => x.Slug == slug, ct))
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
