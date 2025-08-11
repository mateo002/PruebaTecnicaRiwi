using MediatR;

namespace PruebaTecnicaRenting.Application.Tickets.GetTicketById
{
    public record GetTicketByIdQuery(int Id) : IRequest<TicketDto?>;
}
