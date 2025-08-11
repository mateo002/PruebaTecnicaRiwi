using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaRenting.Application.User.CreateUser;
using PruebaTecnicaRenting.Application.User.DisableUser;
using PruebaTecnicaRenting.Application.User.GetUser;
using PruebaTecnicaRenting.Application.User.Shared;

namespace PruebaTecnicaRenting.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpGet]
        public async Task<IEnumerable<UserDto>> List() =>
            await _mediator.Send(new GetUsersQuery());

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await _mediator.Send(new GetUserByIdQuery(id));
            if (user is null) return NotFound();
            return Ok(user);
        }

        [HttpPut("{id}/disable")]
        public async Task<IActionResult> Disable(int id)
        {
            var result = await _mediator.Send(new DisableUserCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
