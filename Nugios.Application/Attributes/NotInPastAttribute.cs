using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Nugios.Application.Constants;
using Nugios.Application.Localization;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Attributes
{
    public class NotInPastAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var localizer = validationContext.GetRequiredService<IStringLocalizer<ErrorMessages>>();
            if(value is DateOnly date && date < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return new ValidationResult(
                    localizer[ValidationMessageKeys.CheckInInPast],
                    [validationContext.MemberName!]
                    );
            }

            return ValidationResult.Success;
        }
    }
}
