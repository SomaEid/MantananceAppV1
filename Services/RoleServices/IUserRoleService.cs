using MantananceAppV1.Data;

namespace MantananceAppV1.Services.RoleServices
{
    public interface IUserRoleService
    {
        Task<List<ApplicationUser>> GetNonAdminUsersAsync();
        Task<bool> AssignAdminRoleAsync(string userId);
        Task<List<ApplicationUser>> GetAdminUsersAsync();
        Task<bool> RemoveAdminRoleAsync(string userId);
    }
}
