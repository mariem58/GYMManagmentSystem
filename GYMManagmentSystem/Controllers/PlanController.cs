using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Repositries;
using GYMManagmentSystem.ViewModels.PlanViewModels;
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
            var plans = await _planRepository.GetPlansAsync(ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.isActive
                
            });

            return View(plansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null)
            {
                return NotFound();
            }

            if (!plan.isActive)
            {
                TempData["ErrorMessage"] = "Inactive plans cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            var memberships = await _membershipRepository.GetAllAsync(ct);

            var matchedMemberships = memberships
                .Where(m => m.PlanId == id
                    && m.StartDate <= DateTime.Now
                    && m.EndDate > DateTime.Now)
                .ToList();

            if (matchedMemberships.Any())
            {
                foreach (var membership in matchedMemberships)
                {
                    Console.WriteLine($"Membership ID: {membership.Id}");
                    Console.WriteLine($"Plan ID: {membership.PlanId}");
                    Console.WriteLine($"Member ID: {membership.MemberId}");
                    Console.WriteLine($"Start Date: {membership.StartDate}");
                    Console.WriteLine($"End Date: {membership.EndDate}");
                }

                TempData["ErrorMessage"] =
                    $"Found {matchedMemberships.Count} active memberships.";

                return RedirectToAction(nameof(Index));
            }

            var viewModel = new UpdatePlanViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            UpdatePlanViewModel updatedPlan,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var plan = await _planRepository.GetByIdAsync(
                updatedPlan.Id, ct);

            if (plan is null)
            {
                return NotFound();
            }

            if (!plan.isActive)
            {
                TempData["ErrorMessage"] =
                    "Inactive plans cannot be edited.";

                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships =
                await _membershipRepository.AnyAsync(
                    m => m.PlanId == updatedPlan.Id
                         && m.EndDate > DateTime.Now,
                    ct);

            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] =
                    "This plan cannot be edited because it has active memberships.";

                return RedirectToAction(nameof(Index));
            }

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Plan updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "",
                "Plan could not be updated.");

            return View(updatedPlan);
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