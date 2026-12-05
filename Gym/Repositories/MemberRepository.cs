using Gym.Contexts;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories
{
    public class MemberRepository:IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }
        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m=>
                m.MemberSubscriptions.
                Where(Ms=>
                Ms.EndDate>DateTime.UtcNow)
                .OrderBy(x=>
                x.StartDate)
                .Take(1)
                )
                .ThenInclude(p=>p.Plan)
                .FirstOrDefaultAsync(m=>m.Id == id,ct);
        }

       
    }
}
