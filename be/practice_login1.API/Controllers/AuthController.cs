using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using practice_login1.Application.Commons.Messages.Auth.Login;
using practice_login1.Application.Features.Auth.Command;

namespace practice_login1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login_req request)
        {
            var command = new LoginCommand(request);
            var result = await _mediator.Send(command);
            return Ok(result);
        }


    }
}
