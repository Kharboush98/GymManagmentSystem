using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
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
            var res = await _memberService.GetAllMembersAsync(ct);
            return View(res);
        }

        // Get BaseUrl/Member/Details/1
        public async Task<IActionResult> Details(int id , CancellationToken ct) 
        {
            var res = await _memberService.GetMemberDetailsAsync(id, ct);
            if (res is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction("Index"); 
            }

            return View(res);
        }


        public IActionResult Create()
        {
            return View();
        }
    }
}
