using OGLH.Domain.Entities;
using OGLH.Domain.Enums;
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

    public async Task<IEnumerable<User>> GetUsersForSchoolAsync(int schoolId)
    {
        var teacherIds = await _db.Classes
            .Where(c => c.SchoolId == schoolId)
            .Select(c => c.TeacherId)
            .Distinct()
            .ToListAsync();
        var classIds = await _db.Classes
            .Where(c => c.SchoolId == schoolId)
            .Select(c => c.Id)
            .ToListAsync();
        var studentIds = await _db.Enrollments
            .Where(e => classIds.Contains(e.ClassId))
            .Select(e => e.StudentId)
            .Distinct()
            .ToListAsync();
        var allIds = new HashSet<int>(teacherIds);
        foreach (var id in studentIds) allIds.Add(id);
        var schoolAdmins = await _set.Where(u => u.SchoolId == schoolId).Select(u => u.Id).ToListAsync();
        foreach (var id in schoolAdmins) allIds.Add(id);
        if (allIds.Count == 0)
            return new List<User>();
        return await _set.Where(u => allIds.Contains(u.Id)).ToListAsync();
    }
}