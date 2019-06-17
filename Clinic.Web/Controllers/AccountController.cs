using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Clinic.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Web.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login(string returnUrl = "")
        {
            var model = new LoginViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                //         var claims = new List<Claim>
                // {
                //    new Claim(ClaimTypes.Name, myUser.Name)
                // };
                //         var props = new AuthenticationProperties
                //         {
                //           IsPersistent = persistCookie,
                //           ExpiresUtc = DateTime.UtcNow.AddYears(1)
                //         };

                //         var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                //         await HttpContext.Authentication.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), props);
            }

            return View(model);
        }
    }
}
