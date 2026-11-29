using AgriOneInventorySystem.Application.Features.Auth.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly ISender _sender;
        public RegisterController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult<RegisterUserDto>> RegisterUser(RegisterUserCommand command)
        {
            var user = await _sender.Send(command);

            return Ok(user);
        }
    }
}
