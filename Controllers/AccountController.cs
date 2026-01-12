using MantananceAppV1.Data;
using MantananceAppV1.Services.AccountServices;
using MantananceAppV1.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MantananceAppV1.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountServices _accountServices;

        public AccountController(IAccountServices accountServices)
        {
            _accountServices = accountServices;
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewData["IsLoginPage"] = true;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vM)
        {
            if (!ModelState.IsValid)
                return View(vM);

            bool isLoggedIn = await _accountServices.LoginAsync(vM);

            if (isLoggedIn)
                return RedirectToAction(nameof(Index), "Home");

            ModelState.AddModelError("", "User Name Or Password is Wrong!");
            return View(vM);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var result = await _accountServices.RegisterAsync(vm);

            if (result.IsSuccess)
                return RedirectToAction(nameof(Login));

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(vm);
        }

        public async Task<IActionResult> LogOut()
        {
            await _accountServices.LogoutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
