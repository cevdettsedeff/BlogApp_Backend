namespace Blog.Api.Options;

public sealed class ClientLoggingOptions
{
    public int MaxBatchSize { get; set; } = 50;
    public int MaxMessageLength { get; set; } = 1000;
    public int MaxMetaLength { get; set; } = 4000;
}

