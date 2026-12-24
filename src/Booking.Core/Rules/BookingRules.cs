using Booking.Core.Domain;

namespace Booking.Core.Rules;

public static class BookingRules
{
    public static readonly TimeOnly WorkStart = new TimeOnly(9, 0);
    public static readonly TimeOnly WorkEnd = new TimeOnly(18, 0);
    public static readonly TimeSpan MaxDuration = TimeSpan.FromHours(4);

    public static bool WithinWorkingHours(TimeRange range) => range.Start >= WorkStart && range.End <= WorkEnd;

    public static bool WithinMaxDuration(TimeRange range) => range.End - range.Start <= MaxDuration;

    public static bool NotInPast(TimeRange range, DateTimeOffset now) => range.Date >= DateOnly.FromDateTime(now.DateTime);
}