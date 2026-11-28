using AutenticacionTaller.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionTaller.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<UserAdminViewModel>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            var list = new List<UserAdminViewModel>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                list.Add(new UserAdminViewModel
                {
                    Id = user.Id,
                    NombreCompleto = user.NombreCompleto,
                    Email = user.Email ?? string.Empty,
                    Rol = roles.FirstOrDefault() ?? "Cliente",
                    Activo = user.Activo
                });
            }

            return list;
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ChangeUserRoleAsync(string targetUserId, string newRole)
        {
            if (newRole != "Cliente" && newRole != "Administrador")
            {
                return (false, "Rol no válido.");
            }

            var targetUser = await _userManager.FindByIdAsync(targetUserId);
            if (targetUser == null)
            {
                return (false, "Usuario no encontrado.");
            }

            var currentRoles = await _userManager.GetRolesAsync(targetUser);
            if (currentRoles.Contains("Administrador") && newRole != "Administrador" && targetUser.Activo)
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var activeAdminsCount = admins.Count(u => u.Activo);
                if (activeAdminsCount <= 1)
                {
                    return (false, "No se puede quitar el rol al último administrador activo.");
                }
            }

            var removeResult = await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
            if (!removeResult.Succeeded)
            {
                return (false, "Error al actualizar el rol del usuario.");
            }

            var addResult = await _userManager.AddToRoleAsync(targetUser, newRole);
            if (!addResult.Succeeded)
            {
                return (false, "Error al asignar el nuevo rol.");
            }

            await _userManager.UpdateSecurityStampAsync(targetUser);
            return (true, null);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ToggleUserActiveAsync(string targetUserId, string currentAdminId)
        {
            if (targetUserId == currentAdminId)
            {
                return (false, "No puedes deshabilitar tu propia cuenta.");
            }

            var targetUser = await _userManager.FindByIdAsync(targetUserId);
            if (targetUser == null)
            {
                return (false, "Usuario no encontrado.");
            }

            if (targetUser.Activo && await _userManager.IsInRoleAsync(targetUser, "Administrador"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var activeAdminsCount = admins.Count(u => u.Activo);
                if (activeAdminsCount <= 1)
                {
                    return (false, "No se puede deshabilitar al último administrador activo.");
                }
            }

            targetUser.Activo = !targetUser.Activo;
            var result = await _userManager.UpdateAsync(targetUser);
            if (!result.Succeeded)
            {
                return (false, "No se pudo actualizar el estado del usuario.");
            }

            if (!targetUser.Activo)
            {
                await _userManager.UpdateSecurityStampAsync(targetUser);
            }

            return (true, null);
        }
    }
}
