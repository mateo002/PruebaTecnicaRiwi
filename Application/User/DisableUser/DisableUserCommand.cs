using MediatR;

namespace PruebaTecnicaRenting.Application.User.DisableUser
{
    public record DisableUserCommand(int Id) : IRequest<bool>;
}
