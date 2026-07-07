using HotelBooking.Models;
using HotelBooking.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers
{
    public class AuthController:Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(registerViewModel);
            }
            var user = new ApplicationUser()
            {
              FullName = registerViewModel.FullName,
              Email = registerViewModel.Email,
              UserName = registerViewModel.Email  
            };
            var result = await userManager.CreateAsync(user,registerViewModel.Password);
            if (result.Succeeded)
            {
                await signInManager.SignInAsync(user,isPersistent:false);
                return RedirectToAction("Index","Home");
            }
            foreach(var Error in result.Errors)
            {
                ModelState.AddModelError("",Error.Description);
            }
            return View(registerViewModel);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(LoginViewModel loginViewModel)
        {
            if(!ModelState.IsValid)
             return View(loginViewModel);
            var result = await signInManager.PasswordSignInAsync(
                loginViewModel.Email,
                loginViewModel.Password,
                loginViewModel.RememberMe,
                false
            );

            if (result.Succeeded)
             return RedirectToAction("Index","Home");
            ModelState.AddModelError("","Invalid Email or Password");
            return View(loginViewModel);
        }

        [HttpPost]
        public async Task<ActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index","Home");
        }
    }
}