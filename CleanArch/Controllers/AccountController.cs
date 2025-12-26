using Application.Interfaces;
using Application.Services;
using Application.ViewModels;
using Domain.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanArch.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        #region Register
        [Route("Register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register(RegisterViewModel register)
        {
            if (!ModelState.IsValid)
                return View(register);

            CheckUser check = _userService.CheckUser(register.UserName, register.Email);
            if (check != CheckUser.Ok)
            {
                ViewBag.Check = check;
                return View(register);
            }

            User user = new User()
            {
                UserName = register.UserName,
                Email = register.Email.Trim().ToLower(),
                Password = PasswordHelper.HashPassword(register.Password),
            };
            _userService.RegisterUser(user);

            return View("SuccessRegister", register);
        }
        #endregion

        #region Login
        [Route("Login")]
        public IActionResult Login(string ReturnUrl = "/")
        {
            ViewBag.ReturnUrl = ReturnUrl;
            return View();
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginViewModel login, string ReturnUrl="/")
        {
            if(!ModelState.IsValid) 
                return View(login);

            if (!_userService.IsExistUser(login.Email, login.Password))
            {
                ModelState.AddModelError("Email", "Incorrect username or password");
                return View(login);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, login.Email),
                new Claim(ClaimTypes.NameIdentifier, login.Email), 
            };
            var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = login.RememberMe
            };

            HttpContext.SignInAsync(principal, properties);

            return Redirect(ReturnUrl);
        }
        #endregion


        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }
    }
}
