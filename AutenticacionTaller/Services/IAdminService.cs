using AutenticacionTaller.Models;

namespace AutenticacionTaller.Services
{
    public interface IAdminService
    {
        Task<List<UserAdminViewModel>> GetAllUsersAsync();
        Task<(bool Succeeded, string? ErrorMessage)> ChangeUserRoleAsync(string targetUserId, string newRole);
        Task<(bool Succeeded, string? ErrorMessage)> ToggleUserActiveAsync(string targetUserId, string currentAdminId);
    }
}
