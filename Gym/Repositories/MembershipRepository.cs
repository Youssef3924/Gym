using Gym.Contexts;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext=dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> Condition, CancellationToken ct)
        {
            return await _dbContext.Memberships.AnyAsync(Condition, ct);
        }
    }
}
