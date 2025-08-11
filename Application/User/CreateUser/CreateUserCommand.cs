using MediatR;

namespace PruebaTecnicaRenting.Application.User.CreateUser
{
    public record CreateUserCommand(string FullName, string Email, string Password, string Role) : IRequest<int>;
}
