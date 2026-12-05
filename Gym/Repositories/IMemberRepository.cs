using Gym.Entities;
namespace Gym.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct=default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(int id ,CancellationToken ct=default);
    }
}
