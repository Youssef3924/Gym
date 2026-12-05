using AutoMapper;
using Gym.Repositories;
using Gym.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers
{
    public class MemberController:Controller
    {
        public IMemberService MemberService { get; }
 

        public MemberController( IMemberService memberService)
        {
            MemberService = memberService;
            
        }

      

        public async Task<IActionResult> Index() 
        {
            var Members = await MemberService.GetAllMembersAsync();
            return View(Members);
        }

        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct) 
        {
            var Member=await MemberService.GetMemberDetailsAsync(id,ct);
            if (Member is null) 
            {
                TempData["ErrorMessage"] = "No Member With This Id";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);
        }
    }
}
