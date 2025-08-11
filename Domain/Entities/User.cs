using System.ComponentModel.DataAnnotations;
using PruebaTecnicaRenting.Domain.Entities.Base;

namespace PruebaTecnicaRenting.Domain.Entities
{
    public enum UserRole
    {
        Admin = 1,
        User = 2
    }

    public class User : BaseEntity<int>
    {
        [Required]  
        [MaxLength(100)]
        public string FullName { get; set; } = default!;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = default!;

        [Required]
        public string PasswordHash { get; set; } = default!;

        [Required]
        public UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
