using Gym.Entities;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;
namespace Gym.Repositories
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(int id ,CancellationToken ct=default);

       


    }
}
