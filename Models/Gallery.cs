using MantananceAppV1.Data;
using System.ComponentModel.DataAnnotations;

namespace MantananceAppV1.Models
{
    public class Gallery
    {
        public int Id { get; set; }
        [Required]
        public string ImagePath { get; set; }

        [Required, MaxLength(500)]
        public string Description { get; set; }

        [Required, MaxLength(100)]
        public string DepartmentName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? ApplicationUserId { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public ApplicationUser ApplicationUser { get; set; } = default!;
    }
}
