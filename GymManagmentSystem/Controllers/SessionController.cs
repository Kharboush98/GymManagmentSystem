using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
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

    }
}
