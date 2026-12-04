using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _MembershipRepository;
        public PlanController(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
          _planRepository = planRepository;  
            _MembershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index ()
        {
            var plans = await _planRepository.GetAllPlansAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }
            
            var plan=await _planRepository.GetPlanByIdAsync(id,ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";

                return RedirectToAction(nameof(Index));
            }
            if(!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";

                return RedirectToAction(nameof(Index));
            }
            var hasActiveMembership = await _MembershipRepository.AnyAsync(m => m.PlanID == id && m.EndDate > DateTime.UtcNow,ct);
            if (hasActiveMembership) {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";

                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,Plan UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) { return View(UpdatedPlan); }
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";

                return RedirectToAction(nameof(Index));
            }
            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";

                return RedirectToAction(nameof(Index));
            }
            var hasActiveMembership = await _MembershipRepository.AnyAsync(m => m.PlanID == id && m.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";

                return RedirectToAction(nameof(Index));
            }

            plan.Description=UpdatedPlan.Description;
            plan.DurationDays=UpdatedPlan.DurationDays;
            plan.Price=UpdatedPlan.Price;
            plan.UpdatedAt=DateTime.UtcNow;
            int rowsAffected = await _planRepository.UpdatePlanAsync(ct);
            if (rowsAffected > 0) 
            {
                TempData["SuccessMessage"] = "Plan Updated Successsfuly.";
                return RedirectToAction(nameof(Index));
            }
            else {
                ModelState.AddModelError(string.Empty, "Plan Faild To Update !!");
                 return View(UpdatedPlan);
            }

        }
    }
}
