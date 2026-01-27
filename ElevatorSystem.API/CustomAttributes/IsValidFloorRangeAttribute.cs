using ElevatorSystem.Domain;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace ElevatorSystem.API.Utilities
{
    public class IsValidFloorRangeAttribute: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationcontext)
        {
            var configuration = validationcontext.GetRequiredService<IOptions<ElevatorSettings>>().Value;

            if (value is int inputFloor )
            {
                if (inputFloor < configuration.MinFloor || inputFloor > configuration.MaxFloor)
                {
                    return new ValidationResult("Input floor is not within valid range");
                }
            }

            return ValidationResult.Success;
        }
    }
}
