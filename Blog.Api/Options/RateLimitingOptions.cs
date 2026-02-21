namespace Blog.Api.Options
{
    public sealed class RateLimitingOptions
    {
        public FixedWindowOptions Auth { get; set; } = new();
        public FixedWindowOptions Reactions { get; set; } = new();
        public FixedWindowOptions ClientLogs { get; set; } = new();
    }

    public sealed class FixedWindowOptions
    {
        public int PermitLimit { get; set; } = 10;
        public int WindowSeconds { get; set; } = 60;
    }
}
