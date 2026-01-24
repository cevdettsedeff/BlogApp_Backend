namespace Blog.Application.Abstractions.Auth
{
    public interface ICurrentUser
    {
        Guid? UserId { get; }
        bool IsAuthenticated { get; }
    }
}
