using Gym.Entities;

namespace Gym.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);

        Task<Plan?> GetPlanByIdAsync(int id ,CancellationToken ct = default);
          Task<int> UpdatePlanAsync( CancellationToken ct=default);

    }
}
