using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Nugios.Application.Attributes;
using Nugios.Application.Constants;
using Nugios.Application.Localization;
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
            var localizer = validationContext.GetRequiredService<IStringLocalizer<ErrorMessages>>();

            if (CheckOut <= CheckIn)
            {
                yield return new ValidationResult(
                    localizer[ValidationMessageKeys.CheckOutBeforeCheckIn], [nameof(CheckOut)]);
                yield break;
            }

            var limits = validationContext.GetRequiredService<IOptions<BookingLimits>>().Value;

            if (CheckOut.DayNumber - CheckIn.DayNumber > limits.MaxNights)
                yield return new ValidationResult(
                    localizer[ValidationMessageKeys.MaxNightsExceeded, limits.MaxNights], [nameof(CheckOut)]);
        }
    }
}
