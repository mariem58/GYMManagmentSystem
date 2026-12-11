using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Repositries;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plan = await _planRepository.GetPlansAsync(ct);

            return View(plan);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.isActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be update becase it not active";
                return RedirectToAction(nameof(Index));
            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edit becase it has  active Membership";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]  //server side 
        public async Task<IActionResult> Edit([FromRoute] int id, Plan UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) {
                return View(UpdatedPlan);
            } 
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.isActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be update becase it not active";
                return RedirectToAction(nameof(Index));
            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edit becase it has  active Membership";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct)>0;

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Data Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
               
                return View(UpdatedPlan);
            }
        }



        //[HttpGet]
        //public async Task<IActionResult> Edit(int id, CancellationToken ct)
        //{
        //    var plan = await _planRepository.GetByIdAsync(id, ct);

        //    if (plan == null)
        //    {
        //        return NotFound();
        //    }

        //    return View("Edit", plan);
        //}
    }
}