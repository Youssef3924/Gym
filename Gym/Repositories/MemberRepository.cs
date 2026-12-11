using Gym.Contexts;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;

namespace Gym.Repositories
{
    public class MemberRepository:GenericRepository<Member>, IMemberRepository
    {
        

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            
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
