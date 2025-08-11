using AutoMapper;
using MediatR;
using PruebaTecnicaRenting.Domain.Entities;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.Tickets.GetAllTickets
{
    public class GetAllTicketsHandler : IRequestHandler<GetAllTicketsQuery, IEnumerable<TicketDto>>
    {
        private readonly IRepository<Ticket> _ticketRepository;
        private readonly IMapper _mapper;

        public GetAllTicketsHandler(IRepository<Ticket> ticketRepository, IMapper mapper)
        {
            _ticketRepository = ticketRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TicketDto>> Handle(GetAllTicketsQuery request, CancellationToken cancellationToken)
        {
            // Usamos el método GetAsync sin filtros para obtener todos los tickets
            var tickets = await _ticketRepository.GetAsync(isTracking: false);

            return _mapper.Map<IEnumerable<TicketDto>>(tickets);
        }
    }
}
