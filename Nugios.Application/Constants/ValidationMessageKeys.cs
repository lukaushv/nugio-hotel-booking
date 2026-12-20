using System;
using System.Collections.Generic;
using System.Text;

namespace Nugios.Application.Constants
{
    public static class ValidationMessageKeys
    {
        public const string CheckInInPast = "CHECK_IN_IN_PAST";
        public const string CheckOutBeforeCheckIn = "CHECK_OUT_BEFORE_CHECK_IN";
        public const string MaxNightsExceeded = "MAX_NIGHTS_EXCEEDED";
        public const string MaxRoomsExceeded = "MAX_ROOMS_EXCEEDED";
        public const string MustBePositive = "MUST_BE_POSITIVE";
    }
}
