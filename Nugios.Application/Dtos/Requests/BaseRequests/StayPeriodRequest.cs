using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nugios.Application.Attributes;
using Nugios.Application.Options;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Dtos.Requests.BaseRequests
{
    public abstract record StayPeriodRequest : IValidatableObject
    {
        [NotInPast]
        public DateOnly CheckIn { get; init; }

        public DateOnly CheckOut { get; init; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckOut <= CheckIn)
            {
                yield return new ValidationResult(
                    "CheckOut must be after CheckIn.", [nameof(CheckOut)]);
                yield break;
            }

            var limits = validationContext.GetRequiredService<IOptions<BookingLimits>>().Value;

            if (CheckOut.DayNumber - CheckIn.DayNumber > limits.MaxNights)
                yield return new ValidationResult(
                    $"The stay cannot be longer than {limits.MaxNights} nights.", [nameof(CheckOut)]);
        }
    }
}
