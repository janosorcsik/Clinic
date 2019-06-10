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
        //private readonly IAuthorizationService _authorizationService;

        public UsersController(IUserService userService//, IAuthorizationService authorizationService
            )
        {
            _userService = userService;
        //    _authorizationService = authorizationService;
        }

        [AllowAnonymous]
        [HttpPost("auth")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public IActionResult Authenticate([FromBody]LoginModel login)
        {
            var token = _userService.Authenticate(login.Email, login.Password);

            if (!string.IsNullOrWhiteSpace(token))
            {
                return Ok(token);
            }

            return NotFound();
        }

        /*[Authorize(Roles = Role.Admin)]
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            // csak saját magát kérdezheti le
            var isAuthorized = await _authorizationService.AuthorizeAsync(User, id, Policies.IsOwner).ConfigureAwait(false);
            if (!isAuthorized.Succeeded)
            {
                return Forbid();
            }

            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }*/
    }
}
