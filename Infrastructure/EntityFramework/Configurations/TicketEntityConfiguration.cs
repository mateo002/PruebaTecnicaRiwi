using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaRenting.Domain.Entities;

namespace PruebaTecnicaRenting.Infrastructure.EntityFramework.Configurations
{
    public class TicketEntityConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Tickets");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Description);
            builder.Property(x => x.Status)
                   .HasConversion<int>()
                   .IsRequired();
            builder.Property(x => x.AssignedToId);
            builder.Property(x => x.EventId);
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.UpdatedAt);
        }
    }
}
