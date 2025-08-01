namespace Application;

using Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Npgsql;

public static class DbContextSetupExtension
{
    public static IServiceCollection AddContext(this IServiceCollection services, NpgsqlDataSource dataSource)
    {
        services.AddDbContext<ApplicationDbContext>(
            options => options.UseNpgsql(dataSource, o => o.MapEnum<UserType>()));

        return services;
    }
}