using GymManagement.DAL.Dbcontexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace G_NET_9_ASP_.NET_MVC_Final_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<applicationuser> userManager;
        private readonly SignInManager<applicationuser> signInManager;
        private readonly ILogger logger;

        public AccountController(UserManager<applicationuser> userManager, SignInManager<applicationuser> signInManager, ILogger logger)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.logger = logger;
        }
        [HttpGet]
        public IActionResult login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> login(LoginViewModel login, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(login);
            var user = await userManager.FindByEmailAsync(login.Email);
            if (user is null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid email or password.");
                return View(login);
            }
            var result = await signInManager.PasswordSignInAsync(
              user.UserName, login.Password, login.RememberMe, false);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            if (result.IsLockedOut)
            {
                ModelState.AddModelError("InvalidLogin", "This account is temporarily locked. Try again later.");
                return View(login);
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError("InvalidLogin", "Sign-in is not allowed for this account.");
            }
            else
            {
                ModelState.AddModelError("InvalidLogin", "Invalid email or password.");
            }
            return View(login);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(login));
        }
        [HttpGet]
        public IActionResult AccessDenied() => View();

    }
}
}
