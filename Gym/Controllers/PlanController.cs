using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories;
using Gym.Services.Interfaces;
using Gym.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService ;
        public PlanController(IPlanService planService )
        {
          _planService = planService ;
        }
        public async Task<IActionResult> Index (CancellationToken ct)
        {
            var result = await _planService.GetAllPlansAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var result =await _planService.GetPlanByIdAsync(id);
            if(result == null) 
            {
                TempData["ErrorMessage"] = "Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }
           

            return View(result);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {

            if (!ModelState.IsValid) { return View(UpdatedPlan); }
            var result = await _planService.UpdatePlanAsync(UpdatedPlan,id,ct);
            if (result) 
            {
                TempData["SuccessMessage"] = "Plan Updated Successsfuly.";
                return RedirectToAction(nameof(Index));
            }
            else {
                ModelState.AddModelError(string.Empty, "Plan Faild To Update !!");
                 return View(UpdatedPlan);
            }

        }
        [HttpPost]
        public async Task<IActionResult> Togglestatus([FromRoute] int id, CancellationToken ct) 
        {
            var result=await _planService.ToggleStatusAsync(id,ct);   
            if (result == false) 
            {
                TempData["ErrorMessage"] = "Can't Change Plan Status";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan's Status Changed Successfully";

            return RedirectToAction(nameof(Index));

        }
    }
}
