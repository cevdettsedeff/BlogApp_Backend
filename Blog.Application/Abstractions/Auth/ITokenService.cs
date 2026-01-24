
using Blog.Domain.Entities;

namespace Blog.Application.Abstractions.Auth;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAt) CreateAccessToken(User user);
    string CreateRefreshToken(); // raw token üretir.
}
