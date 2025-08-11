namespace PruebaTecnicaRenting.Application.User.Shared
{
    public record UserDto(int Id, string FullName, string Email, string Role, bool IsActive);
}
