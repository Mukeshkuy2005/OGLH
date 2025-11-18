using OGLH.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using OGLH.Infrastructure.Persistence;
using OGLH.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OGLH.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _set.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _set.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _set.ToListAsync();
    }

    public async Task<IEnumerable<User>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await _set.Where(u => ids.Contains(u.Id)).ToListAsync();
    }
}