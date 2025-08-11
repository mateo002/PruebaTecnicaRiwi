using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaRenting.Application.Tickets.CreateTicket;
using PruebaTecnicaRenting.Application.Tickets.DeleteTicket;
using PruebaTecnicaRenting.Application.Tickets.GetAllTickets;
using PruebaTecnicaRenting.Application.Tickets.GetTicketById;
using PruebaTecnicaRenting.Application.Tickets.UpdateTicket;

namespace PruebaTecnicaRenting.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TicketsController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllTicketsQuery()));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var t = await _mediator.Send(new GetTicketByIdQuery(id));
            if (t is null) return NotFound();
            return Ok(t);
        }

        [HttpPost]
        [Authorize(Roles = "Agent,Supervisor,Admin")]
        public async Task<IActionResult> Create([FromBody] CreateTicketCommand cmd)
        {
            if (string.IsNullOrWhiteSpace(cmd.Title)) return BadRequest("Title is required.");
            var id = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Agent,Supervisor,Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketCommand cmd)
        {
            if (id != cmd.Id) return BadRequest("Id mismatch.");
            var ok = await _mediator.Send(cmd);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Supervisor,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _mediator.Send(new DeleteTicketCommand(id));
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
