using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("LibraryDb")
            ?? throw new InvalidOperationException("Missing connection string 'LibraryDb'.");
        services.AddDbContext<LibraryDbContext>(o => o.UseSqlServer(connection));
        services.AddIdentity<ApplicationUser, IdentityRole>(o => o.Password.RequiredLength = 8)
            .AddEntityFrameworkStores<LibraryDbContext>()
            .AddDefaultTokenProviders();
        return services;
    }
}