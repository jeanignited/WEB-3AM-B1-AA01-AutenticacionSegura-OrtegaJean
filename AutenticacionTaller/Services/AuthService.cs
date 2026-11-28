using AutenticacionTaller.Models;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionTaller.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        // --- Registro ---
        public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
        {
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "El correo electrónico ya se encuentra registrado."
                });
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                NombreCompleto = model.NombreCompleto,
                Activo = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Cliente");
            }

            return result;
        }

        // --- Login y Logout ---
        public async Task<(bool Succeeded, bool IsLockedOut, string? ErrorMessage)> LoginAsync(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return (false, false, "Correo o contraseña incorrectos.");
            }

            var check = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);

            if (check.IsLockedOut)
            {
                return (false, true, "Cuenta bloqueada temporalmente por múltiples intentos fallidos. Intenta de nuevo en unos minutos.");
            }

            if (!check.Succeeded)
            {
                return (false, false, "Correo o contraseña incorrectos.");
            }

            if (!user.Activo)
            {
                return (false, false, "Tu cuenta se encuentra deshabilitada. Contacta al administrador.");
            }

            await _signInManager.SignInAsync(user, model.RememberMe);
            return (true, false, null);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        // --- Recuperación de contraseña ---
        public async Task<string?> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !user.Activo)
            {
                return null;
            }

            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task SendPasswordResetEmailAsync(string email, string resetLink)
        {
            var body = $@"
                <h3>Restablecer contraseña - Taller Automotriz</h3>
                <p>Recibimos una solicitud para restablecer tu contraseña.</p>
                <p>Haz clic en el siguiente enlace para crear una nueva contraseña:</p>
                <p><a href='{resetLink}'>Restablecer mi contraseña</a></p>
                <p>Si no solicitaste este cambio, puedes ignorar este correo.</p>";

            await _emailService.SendEmailAsync(email, "Restablecer contraseña - Taller Automotriz", body);
        }

        public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "No se pudo restablecer la contraseña."
                });
            }

            return await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        }

        // --- Perfil ---
        public async Task<ProfileViewModel?> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);

            return new ProfileViewModel
            {
                NombreCompleto = user.NombreCompleto,
                Email = user.Email ?? string.Empty,
                Rol = roles.FirstOrDefault() ?? "Cliente",
                Activo = user.Activo
            };
        }

        public async Task<IdentityResult> ChangePasswordAsync(string userId, ProfileViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Usuario no encontrado."
                });
            }

            return await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        }
    }
}
