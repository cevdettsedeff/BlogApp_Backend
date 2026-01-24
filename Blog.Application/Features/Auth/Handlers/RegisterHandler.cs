using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Register;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers;

public interface IRegisterHandler
{
    Task<RegisterResponse> Handle(RegisterRequest request, CancellationToken ct);
}

public sealed class RegisterHandler : IRegisterHandler
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;

    public RegisterHandler(IAppDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<RegisterResponse> Handle(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(x => x.Email == email, ct);
        if (exists)
            throw new InvalidOperationException("Email already in use.");

        var user = new User
        {
            DisplayName = request.DisplayName.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            Role = Blog.Domain.Enums.UserRole.User
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return new RegisterResponse(user.Id);
    }
}
