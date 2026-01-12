using MantananceAppV1.Data;
using MantananceAppV1.Models;
using MantananceAppV1.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Specialized;
using System.Security.Claims;

namespace MantananceAppV1.Services.GalleryServices
{
    public class GalleryServices : IGalleryServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public GalleryServices(IWebHostEnvironment env, ApplicationDbContext context)
        {
            _env = env;
            _context = context;
        }

        public async Task<string> UploadAsync(IFormFile image)
        {
            var folderPath = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var fullPath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await image.CopyToAsync(stream);

            return $"/images/{fileName}";
        }

        public async Task CreateAsync(GalleryVM model, ApplicationUser user)
        {

            var imagePath = await UploadAsync(model.Image);

            var item = new Gallery
            {
                ImagePath = imagePath,
                Description = model.Description,
                DepartmentName = model.DepartmentName,
                ApplicationUserId = user.Id,
                Name = user.UserName,
                PhoneNumber = user.PhoneNumber,
                CreatedAt = DateTime.Now
            };

            _context.GalleryItems.Add(item);
            await _context.SaveChangesAsync();
        }


        public async Task<List<Gallery>> GalleryFilteration(string department)
            => await _context.GalleryItems
                .Where(g => g.DepartmentName == department)
                .OrderByDescending
                (g => g.CreatedAt)
                .ToListAsync();

        private readonly string[] _permittedContentTypes =
        {
        "image/jpeg",
        "image/png",
        "image/gif",
        "image/svg+xml"
        };

        private readonly string[] _permittedExtensions =
        {
        ".jpg", ".jpeg", ".png", ".gif", ".svg"
        };
        public bool IsImage(IFormFile file, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (file == null || file.Length == 0)
            {
                errorMessage = "من فضلك اختر صورة.";
                return false;
            }

            // 1️⃣ Check Content Type
            if (!_permittedContentTypes.Contains(file.ContentType))
            {
                errorMessage = "الملف المختار ليس صورة صالحة.";
                return false;
            }

            // 2️⃣ Check Extension
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!_permittedExtensions.Contains(extension))
            {
                errorMessage = "صيغة الصورة غير مدعومة.";
                return false;
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var gallery = await _context.GalleryItems.FindAsync(id);

            if (gallery == null)
                return false;

            // حذف الصورة من wwwroot
            if (!string.IsNullOrEmpty(gallery.ImagePath))
            {
                var imagePath = Path.Combine(
                    _env.WebRootPath,
                    gallery.ImagePath.TrimStart('/')
                );

                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }

            _context.GalleryItems.Remove(gallery);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
