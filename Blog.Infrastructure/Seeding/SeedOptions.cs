namespace Blog.Infrastructure.Seeding;

public sealed class SeedOptions
{
    public bool Enabled { get; set; } = false;
    public string AdminEmail { get; set; } = "admin@blog.local";
    public string AdminPassword { get; set; } = "Admin123!";

    public int Users { get; set; } = 10;
    public int Categories { get; set; } = 6;
    public int Posts { get; set; } = 30;

    public int CommentsPerPostMin { get; set; } = 0;
    public int CommentsPerPostMax { get; set; } = 5;

    public int FavoritesPerUserMin { get; set; } = 0;
    public int FavoritesPerUserMax { get; set; } = 6;
}
