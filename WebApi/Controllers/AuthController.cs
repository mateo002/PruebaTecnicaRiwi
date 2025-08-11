using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaRenting.Application.Login;


namespace PruebaTecnicaRenting.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Application.Auth.LoginRequest request)
        {
            var response = await _mediator.Send(new LoginCommand(request.Email, request.Password));
            if (response is null) return Unauthorized();
            return Ok(response);
        }
    }
}
