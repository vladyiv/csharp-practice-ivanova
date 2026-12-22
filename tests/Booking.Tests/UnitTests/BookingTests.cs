using Booking.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.UnitTests;

public class BookingTests
{
    private static readonly DateOnly Date = new DateOnly(2026, 12, 15);

    [Fact]
    [Trait("UserStory", "US-04")]
    [Trait("TestStory", "TS-04")]
    public void CreateActiveBooking()
    {
        TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));

        RoomBooking booking = new RoomBooking("B-1", "R-1", range, "user-1");

        Assert.Equal("B-1", booking.Id);
        Assert.Equal("R-1", booking.RoomName);
        Assert.Equal(range, booking.Range);
        Assert.Equal("user-1", booking.User);
        Assert.Equal(BookingStatus.Active, booking.Status);
    }
}
