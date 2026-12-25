using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.UnitTests
{
    public class RoomSelectorTests
    {
        private static RoomSelector CreateSelector()
        {
            InMemoryRoomRepository repo = new InMemoryRoomRepository();
            repo.Add(new Room("R-1", 4, Equipment.None));
            repo.Add(new Room("R-2", 6, Equipment.Projector));
            repo.Add(new Room("R-3", 20, Equipment.None));
            return new RoomSelector(repo);
        }

        [Fact]
        [Trait("UserStory", "US-08")]
        [Trait("TestStory", "TS-10 Room selection (unit)")]
        public void Select_ByCapacityAndEquipment_ReturnsSuitable()
        {
            RoomSelector selector = CreateSelector();
            RoomRequirements req = new RoomRequirements(6, Equipment.Projector);

            Room? room = selector.Select(req);

            Assert.NotNull(room);
            Assert.Equal("R-2", room.Name);
        }

        [Fact]
        [Trait("UserStory", "US-08")]
        [Trait("TestStory", "TS-10 Room selection (unit)")]
        public void Select_NoEquipmentRequired_ReturnsFirstSuitable()
        {
            RoomSelector selector = CreateSelector();
            RoomRequirements req = new RoomRequirements(4, Equipment.None);

            Room? room = selector.Select(req);

            Assert.NotNull(room);
            Assert.Equal("R-1", room.Name);
        }

        [Fact]
        [Trait("UserStory", "US-08")]
        [Trait("TestStory", "TS-10 Room selection (unit)")]
        public void Select_NoSuitableRoom_ReturnsNull()
        {
            RoomSelector selector = CreateSelector();
            RoomRequirements req = new RoomRequirements(30, Equipment.None);

            Room? room = selector.Select(req);

            Assert.Null(room);
        }
    }
}
