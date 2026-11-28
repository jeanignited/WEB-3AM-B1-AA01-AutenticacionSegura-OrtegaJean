using AutenticacionTaller.Models;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionTaller.Services
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegisterViewModel model);
        Task<(bool Succeeded, bool IsLockedOut, string? ErrorMessage)> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
        Task<string?> GeneratePasswordResetTokenAsync(string email);
        Task SendPasswordResetEmailAsync(string email, string resetLink);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model);
        Task<ProfileViewModel?> GetProfileAsync(string userId);
        Task<IdentityResult> ChangePasswordAsync(string userId, ProfileViewModel model);
    }
}
