using AutoMapper;
using Gym.Repositories;
using Gym.Services.Interfaces;
using Gym.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Gym.Controllers
{
    public class MemberController:Controller
    {
        public IMemberService _MemberService { get; }
 

        public MemberController( IMemberService memberService)
        {
            _MemberService = memberService;
            
        }

      

        public async Task<IActionResult> Index() 
        {
            var Members = await _MemberService.GetAllMembersAsync();
            return View(Members);
        }

        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct) 
        {
            var Member=await _MemberService.GetMemberDetailsAsync(id,ct);
            if (Member is null) 
            {
                TempData["ErrorMessage"] = "No Member With This Id";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);
        }


        #region
        [HttpGet]
        public IActionResult Create() 
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct=default) 
        {
            if (!ModelState.IsValid) 
            {
                return View (model); 
            }

            var result = await _MemberService.CreateMemberAsync(model, ct);

            if(result) 
            {
                TempData["SuccessMessage"] = "Member Added Successflully";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                ModelState.AddModelError(string.Empty, "Invalid Operation :Check Email Or Phone Number Or Age");
                return View(model);
            }   
        }
        #endregion

    }

}
