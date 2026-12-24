using Booking.Core.Domain;
using Booking.Core.Rules;

namespace Booking.Tests.UnitTests;

public class BookingRulesTests
{
    private static readonly DateOnly Date = new DateOnly(2026, 12, 15);
    private static TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));

    [Theory]
    [Trait("UserStory", "US-05")]
    [Trait("TestStory", "TS-06 Working hours and max duration")]
    [InlineData(8, 0, 9, 0, false)]
    [InlineData(18, 0, 19, 0, false)]
    [InlineData(9, 0, 10, 0, true)]
    [InlineData(10, 0, 11, 0, true)]
    [InlineData(17, 0, 18, 0, true)]
    public void WithinWorkingHours_ReturnsExpected(int startHours, int startMinutes, int endHours, int endMinutes, bool expected)
    {
        Assert.Equal(expected, BookingRules.WithinWorkingHours(new TimeRange(Date, new TimeOnly(startHours, startMinutes), new TimeOnly(endHours, endMinutes))));
    }

    [Theory]
    [Trait("UserStory", "US-05")]
    [Trait("TestStory", "TS-06 Working hours and max duration")]
    [InlineData(10, 0, 14, 0, true)]
    [InlineData(10, 0, 15, 0, false)]
    [InlineData(10, 0, 13, 0, true)]
    public void WithinMaxDuration_ReturnsExpected(int startHours, int startMinutes, int endHours, int endMinutes, bool expected)
    {
        Assert.Equal(expected, BookingRules.WithinMaxDuration(new TimeRange(Date, new TimeOnly(startHours, startMinutes), new TimeOnly(endHours, endMinutes))));
    }

    [Theory]
    [Trait("UserStory", "US-05")]
    [Trait("TestStory", "TS-06 Working hours and max duration")]
    [InlineData(2026, 12, 15, true)]
    [InlineData(2026, 12, 16, true)]
    [InlineData(2026, 12, 14, false)]
    public void NotInPast_ReturnsExpected(int y, int m, int d, bool expected)
    {
        TimeRange range = new TimeRange(new DateOnly(y, m, d), new TimeOnly(10, 0), new TimeOnly(11, 0));
        DateTimeOffset now = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

        Assert.Equal(expected, BookingRules.NotInPast(range, now));
    }
    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses")]
    public void TryCancel_Active_ReturnsTrue()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");

        bool result = booking.TryCancel();

        Assert.True(result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses")]
    public void TryCancel_Cancelled_ReturnsFalse()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");
        booking.TryCancel();

        bool result = booking.TryCancel();

        Assert.False(result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }
}