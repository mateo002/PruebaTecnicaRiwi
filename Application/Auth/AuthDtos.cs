namespace PruebaTecnicaRenting.Application.Auth
{
    public record LoginRequest(string Email, string Password);
    public record LoginResponse(string Token, string FullName, string Role);
}
