using OGLH.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace OGLH.Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken cancellationToken = default);
        Task<User?> GetByEmailAsync(string email);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        // Added methods required by WebAPI controllers
        Task<User?> GetByIdAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<IEnumerable<User>> GetByIdsAsync(IEnumerable<int> ids);
        /// <summary>Returns all users associated with a school: school admin (SchoolId), teachers of classes, students enrolled in classes.</summary>
        Task<IEnumerable<User>> GetUsersForSchoolAsync(int schoolId);
    }
}
