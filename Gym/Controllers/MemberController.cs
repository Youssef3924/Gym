using AutoMapper;
using Gym.Repositories;
using Gym.Services.Classes;
using Gym.Services.Interfaces;
using Gym.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Query;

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


        #region Create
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

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id,CancellationToken ct) 
        {
            var result =await _MemberService.GetMemberDetailsByUpdateMemberViewModelAsync(id,ct);
            if (result is null) {
                TempData["ErroeMessage"] = "Member Not Fount!";
                return RedirectToAction(nameof(Index)); 
            };
            if (id <0)
            {
                TempData["ErroeMessage"] = "Member Not Found!";
                return RedirectToAction(nameof(Index));
            };
            return View(result);
            
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) { return View(model); };
            var result = await _MemberService.UpdateMemberAsync(model,id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Updated Successsfuly.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Member Faild To Update !!");
                return View(model);
            }

        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute]int id,CancellationToken ct) 
        {
            if (id <= 0) 
            {
                TempData["ErrorMessage"] = "Invalid Member ID";
                return RedirectToAction
                    (nameof(Index));
            }
            var member=await _MemberService.GetMemberDetailsAsync(id);
            if(member is null) {

                TempData["ErrorMessage"] = "No Member With This ID";
                return RedirectToAction
                    (nameof(Index));
            }
            return View(member);
        
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm ([FromRoute]int id,CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID";
                return RedirectToAction
                    (nameof(Index));
            }
            var member = await _MemberService.GetMemberDetailsAsync(id);
            if (member is null)
            {

                TempData["ErrorMessage"] = "No Member With This ID";
                return RedirectToAction
                    (nameof(Index));
            }
            var Deleted=await _MemberService.RemoveMemberAsync(id);
            if (!Deleted) 
            {
                TempData["ErrorMessage"] = "Can Not Delete This Member";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
                return RedirectToAction(nameof(Index));

            }


        }

        #endregion

    }

}
