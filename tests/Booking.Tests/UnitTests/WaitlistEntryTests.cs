using Booking.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.UnitTests
{
    public class WaitlistEntryTests
    {
        private static readonly DateOnly Date = new(2026, 12, 15);

        private static WaitlistEntry CreateEntry(int requiredCapacity, Equipment requiredEquipment)
        {
            TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));
            return new WaitlistEntry("E-1", "R-1", range, requiredCapacity, requiredEquipment, "user-1");
        }

        [Theory]
        [Trait("UserStory", "US-07")]
        [Trait("TestStory", "TS-08 Waitlist (unit)")]
        [InlineData(4, Equipment.None, 6, Equipment.None, true)]
        [InlineData(4, Equipment.None, 4, Equipment.None, true)]
        [InlineData(6, Equipment.Projector, 6, Equipment.Projector, true)]
        [InlineData(6, Equipment.Projector, 6, Equipment.Projector | Equipment.Board, true)]
        [InlineData(6, Equipment.None, 4, Equipment.None, false)]
        [InlineData(4, Equipment.Projector, 4, Equipment.None, false)]
        public void IsSuitable_ReturnsExpected(int requiredCapacity, Equipment requiredEquipment, int roomCapacity, Equipment roomEquipment, bool expected)
        {
            WaitlistEntry entry = CreateEntry(requiredCapacity, requiredEquipment);
            Room room = new Room("R-1", roomCapacity, roomEquipment);

            bool result = entry.IsSuitable(room);

            Assert.Equal(expected, result);
        }
    }
}
