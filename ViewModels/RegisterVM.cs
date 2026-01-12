using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using MantananceAppV1.Attributes;

namespace MantananceAppV1.ViewModels
{
    public class RegisterVM
    {

        [DisplayName("User Name")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password")]
        [DisplayName("Confirm Password")]
        public string ConfirmPassword { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [EgyptianPhone]
        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }
    }
}
