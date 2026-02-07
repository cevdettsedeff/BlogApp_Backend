namespace Blog.Application.Options
{
    public sealed class SecurityOptions
    {
        public int RefreshTokenDays { get; set; } = 30;
        public bool RequireEmailVerified { get; set; } = false;
        public int EmailVerificationTokenMinutes { get; set; } = 60;
        public int PasswordResetTokenMinutes { get; set; } = 30;
        public string TwoFactorIssuer { get; set; } = "BlogApp";
        public LockoutOptions Lockout { get; set; } = new();
        public RefreshCookieOptions RefreshCookie { get; set; } = new();
    }

    public sealed class LockoutOptions
    {
        public int MaxFailedAttempts { get; set; } = 5;
        public int LockoutMinutes { get; set; } = 15;
    }

    public sealed class RefreshCookieOptions
    {
        public string Name { get; set; } = "refresh_token";
        public string SameSite { get; set; } = "Lax";
        public bool Secure { get; set; } = true;
        public string Path { get; set; } = "/api/auth";
    }
}
