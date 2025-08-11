namespace PruebaTecnicaRenting.Domain.IRepositories
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string hash, string password);
    }
}
