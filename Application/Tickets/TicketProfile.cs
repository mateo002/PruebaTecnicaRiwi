using AutoMapper;
using PruebaTecnicaRenting.Domain.Entities;

namespace PruebaTecnicaRenting.Application.Tickets
{
    public class TicketProfile : Profile
    {
        public TicketProfile()
        {
            CreateMap<Ticket, TicketDto>()
                .ForMember(d => d.Status, opt => opt.MapFrom(s => (int)s.Status))
                .ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => s.CreatedAt.ToString("o")))
                .ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => s.UpdatedAt.HasValue ? s.UpdatedAt.Value.ToString("o") : null));
        }
    }
}
