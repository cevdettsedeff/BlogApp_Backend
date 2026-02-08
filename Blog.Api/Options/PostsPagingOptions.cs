namespace Blog.Api.Options
{
    public sealed class PostsPagingOptions
    {
        public int DefaultPageSize { get; set; } = 12;
        public int MaxPageSize { get; set; } = 36;
    }
}
