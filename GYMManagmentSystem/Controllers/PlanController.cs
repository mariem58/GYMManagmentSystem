using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Repositries;
using GYMManagmentSystem.Services;
using GYMManagmentSystem.Services.Contract;
using GYMManagmentSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {

            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModel = await _planService.GetAllPlansAsync();

            return View(plansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var viewModel = await _planService.getPlanToUpdateAsync(id);
            if (viewModel == null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be updated";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }



        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,
            UpdatePlanViewModel updatedPlan,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }


            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (result)
            {
                TempData["SuccessMessage"] =
                    "Plan updated succesfully.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "",
                "Plan could not be updated.");

            return View(updatedPlan);
        }

        [ValidateAntiForgeryToken] //
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var result =await _planService.ToggleActivationAsync(id);
            if (result)
                TempData["SuccessMessage"] = "Plan Activity Changes";
            else
                TempData["ErrorMessage"] = "Plan can not Change Activity";

            return RedirectToAction(nameof(Index));
         
        }


    }
     
}