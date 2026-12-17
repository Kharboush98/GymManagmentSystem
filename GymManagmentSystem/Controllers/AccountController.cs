using GymManagmentSystem.Entities.Identity;
using GymManagmentSystem.MailHelpers;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager,
                                 IMailService mailService)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._mailService = mailService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var res = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

                if(res.Succeeded)
                    return RedirectToAction("Index", "Home");

                if(res.IsLockedOut)
                {
                    ModelState.AddModelError("", "Account Loacked try again later");
                    return View();
                }
            }

            ModelState.AddModelError("", "Invalid Email or Password");
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }


        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                // Generate Link
                var resetLink = Url.ActionLink("ResetPassword" , "Account", new
                {
                    email = model.Email,
                    token
                });

                //Send Email
                await _mailService.SendEmail(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailTemplates.ResetPassword(user.FirstName, resetLink!)
                });
            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        public IActionResult CheckYourInbox()
        {
            return View();
        }

        public IActionResult ResetPassword(string email, string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel() { Email = email, Token = token});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return RedirectToAction(nameof(Login));

            var res = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if(res.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Changed, Please Log in";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in res.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }


        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
