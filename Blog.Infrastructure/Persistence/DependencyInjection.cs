using Microsoft.EntityFrameworkCore;
using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Infrastructure.Auth;
using Blog.Infrastructure.Common;
using Blog.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Blog.Infrastructure.Seeding;

namespace Blog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        var cs = configuration.GetConnectionString("Postgres")
                 ?? throw new InvalidOperationException("ConnectionStrings:Postgres missing");

        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseNpgsql(cs);
            opt.UseSnakeCaseNamingConvention(); // tablo/kolon isimleri snake_case olur
        });

        // IAppDbContext -> AppDbContext
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // Auth & common services
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IGoogleAuthService, GoogleAuthService>();
        services.AddSingleton<IClock, SystemClock>();

        // Database Seed
        services.Configure<SeedOptions>(configuration.GetSection("Seed"));
        services.AddScoped<IDataSeeder, DataSeeder>();
        return services;
    }
}
