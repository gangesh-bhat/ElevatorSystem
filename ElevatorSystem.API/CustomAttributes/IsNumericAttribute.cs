using ElevatorSystem.Domain;
using System.ComponentModel.DataAnnotations;

namespace ElevatorSystem.API.Utilities
{
    public class IsNumericAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || !int.TryParse(value.ToString(), out _))
            {
                return new ValidationResult($"{validationContext.MemberName} must be a numeric value.");
            }
            return ValidationResult.Success;
        }
    }
}
