namespace OGLH.Infrastructure.Persistence.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellation = default);
    Task AddAsync(TEntity entity, CancellationToken cancellation = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<List<TEntity>> ListAsync(CancellationToken cancellation = default);
}