using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Blog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var asm = Assembly.GetExecutingAssembly();

        // Validators (Application assembly)
        services.AddValidatorsFromAssembly(asm);

        // Handlers ONLY (Contracts/DTO/Query/Response vb. DI'a girmesin)
        services.Scan(scan => scan
            .FromAssemblies(asm)
            .AddClasses(c => c.Where(t =>
                t.Namespace != null &&
                t.Namespace.Contains(".Features.") &&
                t.Namespace.Contains(".Handlers.") &&     
                t.Name.EndsWith("Handler")                
            ))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}
