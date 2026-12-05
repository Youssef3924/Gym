using Gym.Entities;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Linq.Expressions;
namespace Gym.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct=default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(int id ,CancellationToken ct=default);

        Task<int>AddMemberAsync(Member member,CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default);
    }
}
