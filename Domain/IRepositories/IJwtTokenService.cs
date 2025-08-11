using PruebaTecnicaRenting.Domain.Entities;

namespace PruebaTecnicaRenting.Domain.IRepositories
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
