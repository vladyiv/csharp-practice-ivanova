using Booking.Core.Domain;

namespace Booking.Tests.UnitTests;

public class BookingTests
{
    private static readonly DateOnly Date = new DateOnly(2026, 12, 15);
    private static TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));

    [Fact]
    [Trait("UserStory", "US-04")]
    [Trait("TestStory", "TS-04 Successful Booking (unit)")]
    public void Create_ActiveBooking()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");

        Assert.Equal("B-1", booking.Id);
        Assert.Equal("R-1", booking.RoomName);
        Assert.Equal(range, booking.Range);
        Assert.Equal("user-1", booking.User);
        Assert.Equal(BookingStatus.Active, booking.Status);
    }
    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses (unit)")]
    public void TryCancel_Active_Cancelled()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");

        bool result = booking.TryCancel();

        Assert.True(result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses (unit)")]
    public void TryCancel_Cancelled_ReturnsFalse()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0)), "user-1");
        booking.TryCancel();

        bool result = booking.TryCancel();

        Assert.False(result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    [Trait("UserStory", "US-04")]
    [Trait("TestStory", "TS-04 Successful booking")]
    public void TryComplete_Active_ReturnsTrueAndCompleted()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");

        bool result = booking.TryComplete();

        Assert.True(result);
        Assert.Equal(BookingStatus.Completed, booking.Status);
    }

    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses")]
    public void TryComplete_Cancelled_ReturnsFalse()
    {
        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");
        booking.TryCancel();

        bool result = booking.TryComplete();

        Assert.False(result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }
}
