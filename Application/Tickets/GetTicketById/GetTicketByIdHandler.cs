using AutoMapper;
using MediatR;
using PruebaTecnicaRenting.Domain.Entities;
using PruebaTecnicaRenting.Domain.Repositories;

namespace PruebaTecnicaRenting.Application.Tickets.GetTicketById
{
    public class GetTicketByIdHandler : IRequestHandler<GetTicketByIdQuery, TicketDto?>
    {
        private readonly IRepository<Ticket> _ticketRepository;
        private readonly IMapper _mapper;

        public GetTicketByIdHandler(IRepository<Ticket> ticketRepository, IMapper mapper)
        {
            _ticketRepository = ticketRepository;
            _mapper = mapper;
        }

        public async Task<TicketDto?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
        {
            var ticket = await _ticketRepository.FindAsync(request.Id);

            return ticket is null
                ? null
                : _mapper.Map<TicketDto>(ticket);
        }
    }
}
