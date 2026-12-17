using GymManagmentSystem.Services.Classes;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
using GymManagmentSystem.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var session = await _sessionService.GetAllSessionsAsync(ct);
            return View(session);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var res = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (res is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(res);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to create Session");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name");
                return View(model);
            }

            TempData["SuccessMessage"] = "Session created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name");

            if (session is null)
            {
                TempData["ErrorMessage"] = "session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var res = await _sessionService.UpdateSessionAsync(id, model, ct);

            if (!res)
            {
                ModelState.AddModelError("", "Failed to update Session");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name");
                return View(model);
            }


            TempData["SuccessMessage"] = "session updated successfully";
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteMemberAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Session deleted successfully";
            else
                TempData["ErrorMessage"] = "Session cannot be deleted";

            return RedirectToAction(nameof(Index));

        }

    }
}
