using Booking.Core.Domain;

namespace Booking.Tests.UnitTests
{
    public class RoomTests
    {
        [Fact]
        [Trait("UserStory", "US-03")]
        [Trait("TestStory", "TS-03 Room registration")]
        public void ValidateProperties()
        {
            Room room = new Room("R-1", 6, Equipment.Projector);

            Assert.Equal("R-1", room.Name);
            Assert.Equal(6, room.Capacity);
            Assert.Equal(Equipment.Projector, room.Equipment);
        }

        [Theory]
        [Trait("UserStory", "US-03")]
        [Trait("TestStory", "TS-03 Room registration")]
        [InlineData(0)]
        [InlineData(-1)]
        public void CapacityLessThanOne_Exception(int capacity)
        {
            Assert.Throws<ArgumentException>(() => new Room("R-1", capacity, Equipment.None));
        }

        [Theory]
        [Trait("UserStory", "US-03")]
        [Trait("TestStory", "TS-03 Room registration")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void EmptyName_Exception(string? name)
        {
            Assert.Throws<ArgumentException>(() => new Room(name!, 4, Equipment.None));
        }

        [Theory]
        [Trait("UserStory", "US-03")]
        [Trait("TestStory", "TS-03 Room registration")]
        [InlineData(4, Equipment.None, 4, Equipment.None, true)]
        [InlineData(6, Equipment.Projector, 4, Equipment.None, true)]
        [InlineData(6, Equipment.Projector | Equipment.Board, 6, Equipment.Projector, true)]
        [InlineData(4, Equipment.None, 6, Equipment.None, false)]
        [InlineData(4, Equipment.None, 4, Equipment.Projector, false)]
        public void Matches_ReturnsExpected(
            int capacity, Equipment eq, int reqCapacity, Equipment reqEq, bool expected)
        {
            Room room = new Room("R-1", capacity, eq);
            RoomRequirements req = new RoomRequirements(reqCapacity, reqEq);

            Assert.Equal(expected, room.Matches(req));
        }
    }
}
