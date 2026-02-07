namespace Blog.Api.Options
{
    public sealed class CommentsPagingOptions
    {
        public int DefaultPageSize { get; set; } = 5;
        public int MaxPageSize { get; set; } = 20;
    }
}
