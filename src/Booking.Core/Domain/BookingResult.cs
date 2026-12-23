namespace Booking.Core.Domain;

public enum BookingResult
{
    Success,
    Conflict,
    OutsideWorkingHours,
    ExceedsMaxDuration,
    InPast,
    NoSuitableRoom
}