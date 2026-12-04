using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repositories
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership,bool>> Condition,CancellationToken ct);
    }
}
