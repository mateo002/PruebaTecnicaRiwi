using MediatR;
using PruebaTecnicaRenting.Domain.Entities;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.Tickets.DeleteTicket
{
    public class DeleteTicketHandler : IRequestHandler<DeleteTicketCommand, bool>
    {
        private readonly IRepository<Ticket> _ticketRepository;

        public DeleteTicketHandler(IRepository<Ticket> ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<bool> Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
        {
            var ticket = await _ticketRepository.FindAsync(request.Id);
            if (ticket is null)
                return false;

            await _ticketRepository.RemoveAsync(ticket);
            return true;
        }
    }
}
