using GYMManagmentSystem.Services.Contract;
using GYMManagmentSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GYMManagmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(
     int id,
     CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var memberDetailsToReturn =
                await _memberService.GetMemberDetailsWithPlan(id, now, ct);

            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsToReturn);
        }

        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        [ValidateAntiForgeryToken]//يمنع ان اى حد من جهه خارجيه يعمل submit
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct) {
            if (!ModelState.IsValid)
                return View(model);
            var result=await _memberService.CreateMemberAsync(model);
            if(!result)
            {
                ModelState.AddModelError("", "Cannot Create Member");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id,CancellationToken ct) { 
            var member =await _memberService.GetMemberToUpdate(id,ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "This Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(model);
            var result=await _memberService.UpdateMemberAsync(id,model,ct);
            if(!result)
            {
                ModelState.AddModelError("", "Member Cannot be Edit");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var member = await _memberService.GetMemberDetailsWithPlan(id, now, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")] 
        public async Task<IActionResult> DeleteConfirmed(
            [FromRoute] int id,
            CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = "Failed To Delete Member";
            else
                TempData["SuccessMessage"] = "Member Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
