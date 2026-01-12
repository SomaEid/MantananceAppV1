using MantananceAppV1.Data;
using MantananceAppV1.Models;
using MantananceAppV1.ViewModels;

namespace MantananceAppV1.Services.GalleryServices
{
    public interface IGalleryServices
    {
        Task<string> UploadAsync(IFormFile image);
        Task CreateAsync(GalleryVM model, ApplicationUser user);
        Task<List<Gallery>> GalleryFilteration(string department);
        bool IsImage(IFormFile file, out string errorMessage);
        Task<bool> DeleteAsync(int id);
    }
}
