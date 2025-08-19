namespace Database;

using Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Npgsql;

public static class DatabaseConnectionExtension
{
    public static NpgsqlDataSource GetDatabaseConnection(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("psql");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.MapEnum<UserType>();
        
        // It works with Build(), but not working with BuildMultiHost()
        var dataSource = dataSourceBuilder.BuildMultiHost().WithTargetSession(TargetSessionAttributes.ReadWrite);
        
        return dataSource;
    }
}