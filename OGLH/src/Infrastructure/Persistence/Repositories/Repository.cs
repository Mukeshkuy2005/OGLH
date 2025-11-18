using Microsoft.EntityFrameworkCore;
using OGLH.Infrastructure.Persistence;

namespace OGLH.Infrastructure.Persistence.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<TEntity> _set;

    public Repository(AppDbContext db)
    {
        _db = db;
        _set = _db.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        return await _set.FindAsync(new object[]{id}, cancellation);
    }

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellation = default)
    {
        await _set.AddAsync(entity, cancellation);
    }

    public virtual void Update(TEntity entity) => _set.Update(entity);

    public virtual void Remove(TEntity entity) => _set.Remove(entity);

    public virtual async Task<List<TEntity>> ListAsync(CancellationToken cancellation = default)
    {
        return await _set.ToListAsync(cancellation);
    }
}