using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Nugios.Application.Constants;
using Nugios.Application.Localization;
using Nugios.Application.Options;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Attributes
{
    public class MaxRoomsAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var limit = validationContext.GetRequiredService<IOptions<BookingLimits>>().Value;
            var localizer = validationContext.GetRequiredService<IStringLocalizer<ErrorMessages>>();

            if (value is int quantity && quantity > limit.MaxRooms)
                return new ValidationResult(
                    localizer[ValidationMessageKeys.MaxRoomsExceeded, limit.MaxRooms],
                    [validationContext.MemberName!]);

            return ValidationResult.Success;
        }
    }
}
