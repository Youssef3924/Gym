using Gym.ViewModels.PlanViewModels;

namespace Gym.Services.Interfaces
{
    public interface IPlanService
    {
        Task <IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanByIdAsync(int id,CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(UpdatePlanViewModel UpdatedPlan,int id,CancellationToken ct = default);
        Task<bool> ToggleStatusAsync(int id , CancellationToken ct);
    }
}
