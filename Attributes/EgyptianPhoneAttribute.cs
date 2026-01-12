using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MantananceAppV1.Attributes
{
    public class EgyptianPhoneAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("Phone number is required.");

            string phone = value.ToString();

            if (!Regex.IsMatch(phone, @"^\d{11}$"))
                return new ValidationResult("Phone number must be exactly 11 digits.");

            if (!Regex.IsMatch(phone, @"^(010|011|012|015)\d{8}$"))
                return new ValidationResult("Invalid Egyptian phone number.");

            return ValidationResult.Success;
        }
    }
}
