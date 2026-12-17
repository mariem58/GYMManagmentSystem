using GYMManagmentSystem.Services.Contract;
using Microsoft.AspNetCore.Mvc;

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
    }
}
