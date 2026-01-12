using MantananceAppV1.Models;
using Microsoft.AspNetCore.Identity;

namespace MantananceAppV1.Data
{
    public class ApplicationUser: IdentityUser
    {
        public List<Gallery> GalleryItems { get; set; } = default!;

    }
}
