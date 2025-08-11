using MediatR;
using PruebaTecnicaRenting.Application.Auth;

namespace PruebaTecnicaRenting.Application.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<LoginResponse?>;
}
