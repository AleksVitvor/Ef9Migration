namespace HangfireInfra;

using Hangfire.PostgreSql;

using Microsoft.Extensions.DependencyInjection;

using Npgsql;

public class ConnectionFactory(IServiceProvider serviceProvider) : IConnectionFactory
{
    public NpgsqlConnection GetOrCreateConnection() => serviceProvider.GetRequiredService<NpgsqlDataSource>().CreateConnection();
}