using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Attributes
{
    public class NotInPastAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value is DateOnly date && date < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return new ValidationResult(
                    ErrorMessage ?? $"{validationContext.DisplayName} cannot be in the past.",
                    [validationContext.MemberName!]
                    );
            }

            return ValidationResult.Success;
        }
    }
}
