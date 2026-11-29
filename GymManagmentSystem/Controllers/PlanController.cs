using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        //private readonly IMembershipRepository _membershipRepo;
        private readonly IPlanService _planService;

        //dependecyInjection
        public PlanController(IPlanService planService)
        {
            this._planService = planService;
        }

        // Get BaseUrl/plan or Get BaseUrl/plan/Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);

            return View(plans);
        }

        // Get BaseUrl/plan/Edit/1
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var res = await _planService.GetPlanToUpdateAsync(id, ct);

            if(res is null)
            {
                TempData["ErrorMessage"] = "Can't edit this Plan";
                return RedirectToAction(nameof(Index));
            }

            return View(res);
        }


        // Get BaseUrl/plan/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id , UpdatePlanViewModel updatedPlan , CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var res = await _planService.UpdatePlanAsync(id, updatedPlan , ct);

            if (!res)
            {
                ModelState.AddModelError("", "Failed to update this plan");
                return View(updatedPlan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }


        //
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct)
        {
            var res = await _planService.ToggleActivationAsync(id, ct);

            if(res)
                TempData["SuccessMessage"] = "Plan Status Changed successfully";
            else
                TempData["ErrorMessage"] = "Failed to change Plan Status";

            return RedirectToAction(nameof(Index));
        }
    }
}
