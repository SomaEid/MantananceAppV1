using MantananceAppV1.Services.RoleServices;
using MantananceAppV1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MantananceAppV1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {

        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUserRoleService _userRoleService;
        public RoleController(RoleManager<IdentityRole> roleManager, IUserRoleService userRoleService)
        {
            _roleManager = roleManager;
            _userRoleService = userRoleService;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError("", "Role name is required");
                return View();
            }

            if (await _roleManager.RoleExistsAsync(roleName))
            {
                ModelState.AddModelError("", "Role already exists");
                return View();
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View();
            }

            TempData["SuccessMessage"] = "Role created successfully";
            return RedirectToAction(nameof(Create));
        }

      
        public async Task<IActionResult> AssignRole()
        {
            var model = new AssignRoleVM
            {
                Users = await _userRoleService.GetNonAdminUsersAsync()  // <-- غيرنا هنا
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(AssignRoleVM model)
        {
            if (!ModelState.IsValid)
            {
                model.Users = await _userRoleService.GetNonAdminUsersAsync(); // <-- غيرنا هنا
                return View(model);
            }

            var success = await _userRoleService.AssignAdminRoleAsync(model.SelectedUserId);
            if (success)
            {
                TempData["SuccessMessage"] = "تم تعيين الدور Admin بنجاح!";
                return RedirectToAction(nameof(AssignRole));
            }

            ModelState.AddModelError("", "حدث خطأ أثناء تعيين الدور");
            model.Users = await _userRoleService.GetNonAdminUsersAsync(); // <-- غيرنا هنا
            return View(model);
        }

        // GET: Admins Table
        public async Task<IActionResult> AdminsTable()
        {
            var model = await _userRoleService.GetAdminUsersAsync();
            return View(model);
        }

        // POST: Remove Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveAdmin(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction(nameof(AdminsTable));

            var success = await _userRoleService.RemoveAdminRoleAsync(userId);
            if (success)
                TempData["SuccessMessage"] = "تم إزالة الدور Admin بنجاح!";

            return RedirectToAction(nameof(AdminsTable));
        }
    }
}
