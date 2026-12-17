using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagmentSystem.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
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
                return RedirectToAction(nameof(Index)); 
            }

            return View(res);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _memberService.CreateMemberAsync(model, ct);

            if(!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone already exists or is not old enough");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index)); 
            }

            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id , UpdateMemberViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var res = await _memberService.UpdateMemberAsync(id, model, ct);

            if(!res)
            {
                ModelState.AddModelError("", "A Member with this email or phone already exists or is not old enough");
                return View(model);
            }


            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if(result)
                TempData["SuccessMessage"] = "Member deleted successfully";
            else
                TempData["ErrorMessage"] = "Member cannot be deleted";

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Picture(int id , CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);  
            if(string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null)
                return NotFound();

            return File(file.Value.FileStream, file.Value.ContentType);
        }
    }
}
