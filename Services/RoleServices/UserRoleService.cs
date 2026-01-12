using MantananceAppV1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MantananceAppV1.Services.RoleServices
{
    public class UserRoleService : IUserRoleService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserRoleService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<ApplicationUser>> GetNonAdminUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            // فلترة الـ Users اللي مش Admin
            var nonAdmins = new List<ApplicationUser>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Contains("Admin"))
                {
                    nonAdmins.Add(user);
                }
            }

            return nonAdmins;
        }

        public async Task<bool> AssignAdminRoleAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var result = await _userManager.AddToRoleAsync(user, "Admin");
            return result.Succeeded;
        }

        public async Task<List<ApplicationUser>> GetAdminUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var admins = new List<ApplicationUser>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Admin"))
                    admins.Add(user);
            }

            return admins;
        }

        public async Task<bool> RemoveAdminRoleAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var result = await _userManager.RemoveFromRoleAsync(user, "Admin");
            return result.Succeeded;
        }

    }
}
