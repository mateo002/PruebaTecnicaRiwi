using MediatR;

namespace PruebaTecnicaRenting.Application.Tickets.GetAllTickets
{
    public record GetAllTicketsQuery() : IRequest<IEnumerable<TicketDto>>;
}
