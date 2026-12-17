using GymManagmentSystem.Services.Classes;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
using GymManagmentSystem.ViewModels.Trainer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        // Get BaseUrl/trainer or Get BaseUrl/trainer/Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainer = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainer);
        }

        //Create Trainer
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var res = await _trainerService.CreateTrainerAsync(model, ct);

            if (!res)
            {
                ModelState.AddModelError("", "A Trainer with this email or phone already exists or is not old enough");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }

        // Details
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var res = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (res is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(res);
        }

        //Delete
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var res = await _trainerService.DeleteTrainerAsync(id, ct);

            if (res)
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] = "Trainer cannot be deleted";

            return RedirectToAction(nameof(Index));
        }

        //edit 
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var res = await _trainerService.UpdateMemberAsync(id, model, ct);

            if (!res)
            {
                ModelState.AddModelError("", "A Trainer with this email or phone already exists or is not old enough");
                return View(model);
            }


            TempData["SuccessMessage"] = "Trainer updated successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
