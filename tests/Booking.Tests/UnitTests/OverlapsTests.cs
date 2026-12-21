using Booking.Core.Domain;
using System;
using System.Collections.Generic;
using Booking.Core.Domain;

namespace Booking.Tests.UnitTests
{
    public class OverlapsTests
    {
        private static readonly DateOnly Date = new(2026, 12, 15);

        [Theory]
        [Trait("UserStory", "US-02")]
        [Trait("TestStory", "TS-02")]
        [InlineData(10, 0, 11, 0, 11, 0, 12, 0, false)]
        [InlineData(10, 0, 11, 0, 10, 30, 11, 30, true)]
        [InlineData(10, 0, 12, 0, 10, 30, 11, 0, true)]
        [InlineData(10, 0, 11, 0, 10, 0, 11, 0, true)]
        [InlineData(10, 0, 11, 0, 10, 30, 10, 45, true)]
        [InlineData(10, 0, 11, 0, 9, 0, 10, 0, false)]
        public void Overlaps_ReturnsExpected(
            int aStartHours, int aStartMinutes, int aEndHours, int aEndMinutes,
            int bStartHours, int bStartMinutes, int bEndHours, int bEndMinutes,
            bool expected)
        {
            TimeRange a = new TimeRange(Date, new TimeOnly(aStartHours, aStartMinutes), new TimeOnly(aEndHours, aEndMinutes));
            TimeRange b = new TimeRange(Date, new TimeOnly(bStartHours, bStartMinutes), new TimeOnly(bEndHours, bEndMinutes));

            Assert.Equal(expected, a.Overlaps(b));
            Assert.Equal(expected, b.Overlaps(a));
        }
    }
}
