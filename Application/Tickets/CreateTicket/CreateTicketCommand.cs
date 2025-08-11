using MediatR;

namespace PruebaTecnicaRenting.Application.Tickets.CreateTicket
{
    public record CreateTicketCommand(string Title, string? Description, int? AssignedToId, int? EventId) : IRequest<int>;
}
