using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<int> AddAsync(TEntity Entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default);
        public Task<TEntity?> GetByIdAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default, bool IsTracked = false);

        public Task<int> UpdateAsync(CancellationToken ct = default);

        public Task<int> RemoveAsync(TEntity Entity, CancellationToken ct = default);
    }
}
