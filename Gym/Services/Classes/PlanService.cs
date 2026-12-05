using AutoMapper;
using Gym.Entities;
using Gym.Repositories;
using Gym.Services.Interfaces;
using Gym.ViewModels.PlanViewModels;

namespace Gym.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IMapper mapper;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository,IMapper mapper)
        {
            _planRepository = planRepository;
            _MembershipRepository = membershipRepository;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct=default)
        {
            var plans = await _planRepository.GetAllPlansAsync();
            var PlansViewModel = mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans);
            return PlansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct=default)
        {

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return null;
            }
            if (!plan.IsActive)
            {
                return null;

            }
            bool hasActiveMembership = await HasActiveMembership(id, ct);
            if (hasActiveMembership)
            {
                return null;

            }
            var PlanViewModel = mapper.Map<Plan,UpdatePlanViewModel>(plan);
            return PlanViewModel;
        }

        private async Task<bool> HasActiveMembership(int id, CancellationToken ct)
        {
            return await _MembershipRepository.AnyAsync(m => m.PlanID == id && m.EndDate > DateTime.UtcNow, ct);
        }

        public async Task<bool> UpdatePlanAsync(UpdatePlanViewModel UpdatedPlan, int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return false;
            }
            if (!plan.IsActive)
            {
                return false;

            }
            var hasActiveMembership = await _MembershipRepository.AnyAsync(m => m.PlanID == id && m.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMembership)
            {
                return false;
            }

            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.UpdatedAt = DateTime.UtcNow;
            return await _planRepository.UpdatePlanAsync(ct) > 0;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct)
        {
            var result = await _planRepository.GetPlanByIdAsync(id, ct);
            if(result is null) { return false; }
            if(result.IsActive && await HasActiveMembership(id,ct)) 
            {
                return false;
            }
            result.IsActive = !result.IsActive;
            return await _planRepository.UpdatePlanAsync(ct) > 0;
        }
    }
}
