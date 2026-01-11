using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using practice_login1.Application.Commons.Messages.User.CreateUser;
using practice_login1.Application.Features.Users.Commands;

namespace practice_login1.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // Action method to create a new user
        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUser_req request)
        {
            var command = new CreateUserCommand(request);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
