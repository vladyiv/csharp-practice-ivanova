using Booking.Core.Domain;

namespace Booking.Tests.UnitTests
{
    public class TimeRangeTests
    {
        private static readonly DateOnly Date = new DateOnly(2026, 12, 15);

        [Theory]
        [Trait("UserStory", "US-01")]
        [Trait("TestStory", "TS-01 Time range")]
        [InlineData(10, 0, 11, 0)]
        public void StartBeforeEnd_Validation(int startHours, int startMinutes, int endHours, int endMinutes)
        {
            TimeRange range = new TimeRange(Date, new TimeOnly(startHours, startMinutes), new TimeOnly(endHours, endMinutes));

            Assert.Equal(Date, range.Date);
            Assert.Equal(new TimeOnly(startHours, startMinutes), range.Start);
            Assert.Equal(new TimeOnly(endHours, endMinutes), range.End);
        }

        [Theory]
        [Trait("UserStory", "US-01")]
        [Trait("TestStory", "TS-01 Time range")]
        [InlineData(11, 0, 10, 0)]
        [InlineData(10, 0, 10, 0)]
        public void StartNotBeforeEnd_Exception(int startHours, int startMinutes, int endHours, int endMinutes)
        {
            Assert.Throws<ArgumentException>(() => new TimeRange(Date, new TimeOnly(startHours, startMinutes), new TimeOnly(endHours, endMinutes)));
        }
    }
}
