using Gym.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlanController : Controller
    {
         private readonly GymDbContext _dbContext=new GymDbContext();
        public async Task<IActionResult> Index ()
        {
            var plans = await _dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
