using MediatR;
using PruebaTecnicaRenting.Domain.Entities;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.Tickets.UpdateTicket
{
    public class UpdateTicketHandler : IRequestHandler<UpdateTicketCommand, bool>
    {
        private readonly IRepository<Ticket> _ticketRepository;

        public UpdateTicketHandler(IRepository<Ticket> ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<bool> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
        {
            var ticket = await _ticketRepository.FindAsync(request.Id);
            if (ticket is null)
                return false;

            ticket.Title = request.Title;
            ticket.Description = request.Description;
            ticket.AssignedToId = request.AssignedToId;
            ticket.EventId = request.EventId;
            ticket.Status = (TicketStatus)request.Status;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(ticket);
            return true;
        }
    }
}
