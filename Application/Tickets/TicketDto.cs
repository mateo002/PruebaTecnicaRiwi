namespace PruebaTecnicaRenting.Application.Tickets
{
    public record TicketDto(int Id, string Title, string? Description, int? AssignedToId, int? EventId, int Status, string CreatedAt, string? UpdatedAt);
}
