using AgriOneInventorySystem.Application.Features.Auth;
using AgriOneInventorySystem.Application.Features.Auth.Commands;
using AgriOneInventorySystem.Application.Features.Auth.Commands.Login;
using AgriOneInventorySystem.Application.Features.Auth.Commands.ManageAccount;
using AgriOneInventorySystem.Application.Features.Auth.Commands.RecoverPassword;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ISender _sender;

        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<LoginResponseDto>> LoginUser([FromBody] LoginUserDto request)
        {
            var user = await _sender.Send(new LoginUserCommand(request.Username, request.Password));

            if (user == null)
            {
                return BadRequest();
            }

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(1)
            };

            Response.Cookies.Append("AuthToken", user.Token, cookieOptions);

            return Ok(user);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new { user = User.Identity?.Name });
        }

        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Append("AuthToken", "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(1)
            });

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("manage-account")]
        public async Task<IActionResult> ManageAccount(ManageAccountRequest request, CancellationToken cancellationToken)
        {
            var username = User.Identity?.Name;
            if (username is null) return Unauthorized();

            var success = await _sender.Send(
                new ManageAccountCommand(
                    username,
                    request.Username,
                    request.CurrentPassword,
                    request.NewPassword
                ),
                cancellationToken);

            return success
                ? Ok(new { message = "Account updated successfully." })
                : BadRequest(new { message = "Unable to update account." });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("manage-account")]
        public IActionResult GetAccount()
        {
            var username = User.Identity?.Name;
            if (username is null) return Unauthorized();

            return Ok(new { username });
        }

        [AllowAnonymous]
        [HttpPost("recover-password")]
        public async Task<IActionResult> RecoverPassword(RecoverPasswordRequest request, CancellationToken cancellationToken)
        {
            var success = await _sender.Send(
                new RecoverPasswordCommand(request.Username, request.RecoveryKey, request.NewPassword), cancellationToken);

            return success ? Ok(new { message = "Password recovered." }) : BadRequest(new { message = "Invalid recovery details." });
        }

    }
}
