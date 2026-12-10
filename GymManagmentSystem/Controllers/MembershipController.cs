using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            ViewBag.Members = new SelectList (await _membershipService.GetMembersForDropDownAsync(ct) , "Id" , "Name");
            ViewBag.Plans = new SelectList (await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");


            return View(new CreateMembershipViewModel()
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Now
            });
        }
    }
}
