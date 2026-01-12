using MantananceAppV1.Data;
using System.ComponentModel.DataAnnotations;

namespace MantananceAppV1.ViewModels
{
    public class AssignRoleVM
    {
        [Required(ErrorMessage = "اختر مستخدم")]
        public string SelectedUserId { get; set; }

        public List<ApplicationUser> Users { get; set; } = new();
    }
}
