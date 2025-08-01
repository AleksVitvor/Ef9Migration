namespace HangfireTasks;

using Application.Services;

public class HangfireJob(IUserService userService)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await userService.CreateUser(cancellationToken);
    }
}