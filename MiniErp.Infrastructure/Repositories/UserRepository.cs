using Microsoft.EntityFrameworkCore;
using MiniErp.Application.Abstractions;
using MiniErp.Domain.Entities;
using MiniErp.Infrastructure.Persistence;

namespace MiniErp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ErpDbContext _dbContext;

    public UserRepository(ErpDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        _dbContext.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
