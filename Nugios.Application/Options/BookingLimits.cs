using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Nugios.Application.Options
{
    public class BookingLimits
    {
        [Range(1, int.MaxValue)]
        public int MaxNights { get; init; }
        [Range(1, int.MaxValue)]
        public int MaxRooms { get; init; }
    }
}
