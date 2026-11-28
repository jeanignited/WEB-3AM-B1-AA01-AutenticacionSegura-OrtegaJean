using Microsoft.AspNetCore.Identity;

namespace AutenticacionTaller.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
