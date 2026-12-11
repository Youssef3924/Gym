using AutoMapper.Execution;
using Gym.Contexts;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {

        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> _Set;
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _Set=dbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity Entity, CancellationToken ct = default)
        {
            _Set.Add(Entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(expression, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _Set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default, bool IsTracked = false)
        {
            IQueryable<TEntity> query = _Set;
            if (!IsTracked)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(expression, ct);
        }

        public async Task<int> RemoveAsync(TEntity Entity, CancellationToken ct = default)
        {
            _Set.Remove(Entity);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

    }
}
