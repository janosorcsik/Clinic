using System.Threading.Tasks;
using Clinic.Api.Entities;
using Clinic.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Async([FromBody]LoginModel login)
        {
            var token = await _userService.AuthenticateAsync(login.Email, login.Password).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(token))
            {
                return Ok(token);
            }

            return NotFound();
        }
    }
}
