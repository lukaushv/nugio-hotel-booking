using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Nugios.Application.Constants;
using Nugios.Application.Localization;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Attributes
{
    public class PositiveAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int number && number <= 0)
            {
                var localizer = validationContext.GetRequiredService<IStringLocalizer<ErrorMessages>>();

                return new ValidationResult(
                        localizer[ValidationMessageKeys.MustBePositive],
                        [validationContext.MemberName!]
                    );
            }

            return ValidationResult.Success;

        }
    }
}
