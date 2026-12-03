using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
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
    }
}
