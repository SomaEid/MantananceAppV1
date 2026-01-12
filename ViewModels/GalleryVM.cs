using System.ComponentModel.DataAnnotations;

namespace MantananceAppV1.ViewModels
{
    public class GalleryVM
    {
        public int Id { get; set; }

        [Required]
        public IFormFile Image { get; set; }

        [Required, MaxLength(500)]
        public string Description { get; set; }

        [Required, MaxLength(100)]
        public string DepartmentName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
