using Gym.Contexts;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext )
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetPlanByIdAsync(int id ,CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id],ct);
        }

        public async Task<int> UpdatePlanAsync( CancellationToken ct=default)
        {
            try {
               return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }

    }
}
