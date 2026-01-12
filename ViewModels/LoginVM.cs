using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MantananceAppV1.ViewModels
{
    public class LoginVM
    {
        [DisplayName("User Name")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
