using System.Security.Claims;
using AutenticacionTaller.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionTaller.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _adminService.GetAllUsersAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            var (succeeded, errorMessage) = await _adminService.ChangeUserRoleAsync(userId, newRole);
            if (succeeded)
            {
                TempData["Success"] = "Rol actualizado correctamente.";
            }
            else
            {
                TempData["Error"] = errorMessage;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string userId)
        {
            var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var (succeeded, errorMessage) = await _adminService.ToggleUserActiveAsync(userId, currentAdminId);

            if (succeeded)
            {
                TempData["Success"] = "Estado del usuario actualizado correctamente.";
            }
            else
            {
                TempData["Error"] = errorMessage;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
