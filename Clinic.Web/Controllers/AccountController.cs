using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Clinic.Core.Constants;
using Clinic.Web.ApiClient.Interfaces;
using Clinic.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthorizationClient _authorizationClient;

        public AccountController(IAuthorizationClient authorizationClient)
        {
            _authorizationClient = authorizationClient ?? throw new ArgumentNullException(nameof(authorizationClient));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = "")
        {
            var model = new LoginViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginAsync(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _authorizationClient.LoginAsync(new LoginModel
                {
                    Password = model.Password,
                    Email = model.Email
                }).ConfigureAwait(false);

                if (result != null)
                {
                    var handler = new JwtSecurityTokenHandler();

                    if (handler.CanReadToken(result))
                    {
                        var jsonToken = handler.ReadJwtToken(result);

                        var claims = jsonToken.Claims.ToList();

                        var tokenClaim = new Claim(ClaimType.Token, result);

                        claims.Add(tokenClaim);

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                        var principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal).ConfigureAwait(false);

                        if (Url.IsLocalUrl(model.ReturnUrl))
                        {
                            return Redirect(model.ReturnUrl);
                        }
                        else
                        {
                            return RedirectToAction(nameof(HomeController.Index), "Home");
                        }
                    }
                }
            }

            return View("Login", model);
        }

        [HttpGet]
        public async Task<IActionResult> LogoutAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).ConfigureAwait(false);

            return RedirectToAction("Index", "Home");
        }
    }
}