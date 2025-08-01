namespace Application.Services;

using Domain;

public interface IUserService
{
    Task CreateUser(CancellationToken cancellationToken);

    Task<User?> GetUser(Guid id, CancellationToken cancellationToken);
}

public class UserService(ApplicationDbContext applicationDbContext) : IUserService
{
    public async Task CreateUser(CancellationToken cancellationToken)
    {
        await applicationDbContext.Users.AddAsync(new User { Id = Guid.NewGuid(), Type = UserType.General }, cancellationToken);
        await applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetUser(Guid id, CancellationToken cancellationToken)
    {
        return await applicationDbContext.Users.FindAsync([id], cancellationToken: cancellationToken);
    }
}