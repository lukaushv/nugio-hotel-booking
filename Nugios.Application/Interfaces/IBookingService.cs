using Nugios.Application.Dtos.Requests;
using Nugios.Application.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nugios.Application.Interfaces
{
    public interface IBookingService
    {
        Task<IReadOnlyList<AvailabilityResponse>> GetAvailabilityAsync(GetAvailabilityRequest request, CancellationToken cancellationToken);
        Task<CreateBookingResponse> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken);
        Task<BookingDetailsResponse> GetBookingAsync(int bookingId, CancellationToken cancellationToken);
    }
}
