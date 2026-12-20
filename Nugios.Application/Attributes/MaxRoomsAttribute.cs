using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nugios.Application.Options;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Attributes
{
    public class MaxRoomsAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var limit = validationContext.GetRequiredService<IOptions<BookingLimits>>().Value;

            if (value is int quantity && quantity > limit.MaxRooms)
                return new ValidationResult(
                    $"You cannot book more than {limit.MaxRooms} rooms.",
                    [validationContext.MemberName!]);

            return ValidationResult.Success;
        }
    }
}
