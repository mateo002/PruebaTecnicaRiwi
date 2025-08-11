using System.ComponentModel.DataAnnotations;
using PruebaTecnicaRenting.Domain.Entities.Base;

namespace PruebaTecnicaRenting.Domain.Entities
{
    public enum TicketStatus
    {
        Open = 0,
        InProgress = 1,
        Closed = 2
    }

    public class Ticket : BaseEntity<int>
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public int? AssignedToId { get; set; }
        public int? EventId { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
