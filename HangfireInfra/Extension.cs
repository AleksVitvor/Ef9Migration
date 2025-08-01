namespace HangfireInfra;

using Hangfire;

using HangfireTasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

public static class Extension
{
    public static IApplicationBuilder StartJobs(this IApplicationBuilder applicationBuilder)
    {
        using var scope = applicationBuilder.ApplicationServices.CreateScope();

        var manager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
        var hj = scope.ServiceProvider.GetRequiredService<HangfireJob>();

        manager.RemoveIfExists(nameof(HangfireJob));
        manager.AddOrUpdate(nameof(HangfireJob), () => hj.ExecuteAsync(CancellationToken.None), Cron.Minutely);

        return applicationBuilder;
    }
}