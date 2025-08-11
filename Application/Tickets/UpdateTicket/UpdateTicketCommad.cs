using MediatR;

namespace PruebaTecnicaRenting.Application.Tickets.UpdateTicket
{
    public record UpdateTicketCommand(int Id, string Title, string? Description, int? AssignedToId, int? EventId, int Status) : IRequest<bool>;
}
