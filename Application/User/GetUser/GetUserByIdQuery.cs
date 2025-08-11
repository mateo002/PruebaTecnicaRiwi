using MediatR;
using PruebaTecnicaRenting.Application.User.Shared;

namespace PruebaTecnicaRenting.Application.User.GetUser
{
    public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;
}
