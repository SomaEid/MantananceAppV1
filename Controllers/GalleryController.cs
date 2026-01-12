using MantananceAppV1.Data;
using MantananceAppV1.Services.GalleryServices;
using MantananceAppV1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MantananceAppV1.Controllers
{
    public class GalleryController : Controller
    {
        private readonly IGalleryServices _galleryService;

        private readonly UserManager<ApplicationUser> _userManager;
        public GalleryController(IGalleryServices galleryService, UserManager<ApplicationUser> userManager)
        {
            _galleryService = galleryService;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> CreateAsync(GalleryVM vM)
        {

            if (!_galleryService.IsImage(vM.Image, out string error))
            {
                ModelState.AddModelError("Image", error);
                return View(vM);
            }

            if (!ModelState.IsValid)
                return View(vM);

            // جلب كل بيانات المستخدم الحالي
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            await _galleryService.CreateAsync(vM, user);
            TempData["SuccessMessage"] = "تم الحفظ بنجاح";

            return RedirectToAction(nameof(Create));
        }

        [HttpGet]
        public async Task<IActionResult> GalleryFilteration(string department)
        {
            if (string.IsNullOrWhiteSpace(department))
                return BadRequest();

            var galleryItems = await _galleryService.GalleryFilteration(department);

            ViewBag.DepartmentName = department;

            return View(galleryItems);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, string department)
        {
            await _galleryService.DeleteAsync(id);

            return RedirectToAction(
                nameof(GalleryFilteration),
                new { department = department }
            );
        }
    }
}
