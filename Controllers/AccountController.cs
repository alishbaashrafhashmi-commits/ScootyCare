
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Scotty_Care.Models.ViewModels;

namespace Scotty_Care.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Role != "Owner" && model.Role != "Buyer")
            {
                ModelState.AddModelError("Role", "Invalid account type.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);

                await _signInManager.SignInAsync(user, isPersistent: false);

                if (model.Role == "Owner")
                {
                    return RedirectToAction("Index", "Owner");
                }

                return RedirectToAction("Index", "Buyer");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null &&
                    await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                if (user != null &&
                    await _userManager.IsInRoleAsync(user, "Owner"))
                {
                    return RedirectToAction("Index", "Owner");
                }

                if (user != null &&
                    await _userManager.IsInRoleAsync(user, "Buyer"))
                {
                    return RedirectToAction("Index", "Buyer");
                }

                await _signInManager.SignOutAsync();

                ModelState.AddModelError(string.Empty,
                    "Your account does not have a valid role.");

                return View(model);
            }

            ModelState.AddModelError(string.Empty,
                "Invalid email or password.");

            return View(model);
        }

        // Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
