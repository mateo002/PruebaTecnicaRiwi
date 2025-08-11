using MediatR;
using PruebaTecnicaRenting.Domain.Entities;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.Tickets.CreateTicket
{
    public class CreateTicketHandler : IRequestHandler<CreateTicketCommand, int>
    {
        private readonly IRepository<Ticket> _ticketRepository;

        public CreateTicketHandler(IRepository<Ticket> ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<int> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            var ticket = new Ticket
            {
                Title = request.Title,
                Description = request.Description,
                AssignedToId = request.AssignedToId,
                EventId = request.EventId,
                Status = TicketStatus.Open // si tienes este enum en tu entidad
            };

            await _ticketRepository.AddAsync(ticket);

            return ticket.Id;
        }
    }
}
