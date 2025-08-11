using MediatR;

namespace PruebaTecnicaRenting.Application.Tickets.DeleteTicket
{
    public record DeleteTicketCommand(int Id) : IRequest<bool>;
}
