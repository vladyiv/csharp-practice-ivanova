using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using Microsoft.Extensions.Time.Testing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.ScenarioTests
{
    public class RoomSelectionScenarios
    {
        private static readonly DateOnly Date = new DateOnly(2026, 12, 15);

        private static BookingService CreateService()
        {
            InMemoryRoomRepository repo = new InMemoryRoomRepository();
            repo.Add(new Room("R-1", 4, Equipment.None));
            repo.Add(new Room("R-2", 6, Equipment.Projector));
            repo.Add(new Room("R-3", 20, Equipment.None));

            Waitlist waitlist = new Waitlist();
            RoomSelector selector = new RoomSelector(repo);
            FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));

            BookingService service = new BookingService(repo, waitlist, selector, clock);
            return service;
        }

        private static TimeRange Range(int sh, int sm, int eh, int em)
        {
            return new TimeRange(Date, new TimeOnly(sh, sm), new TimeOnly(eh, em));
        }

        [Fact]
        [Trait("UserStory", "US-08")]
        [Trait("TestStory", "TS-10 Room selection")]
        public void CreateByRequirements_SelectsSuitableRoom()
        {
            BookingService service = CreateService();
            RoomRequirements req = new RoomRequirements(6, Equipment.Projector);
            TimeRange range = Range(10, 0, 11, 0);

            BookingResult result = service.CreateByRequirements(req, range, "user-1");

            Assert.Equal(BookingResult.Success, result);
            RoomBooking booking = Assert.Single(service.AllBookings());
            Assert.Equal("R-2", booking.RoomName);
        }

        [Fact]
        [Trait("UserStory", "US-08")]
        [Trait("TestStory", "TS-10 Room selection")]
        public void CreateByRequirements_NoSuitableRoom_ReturnsNoSuitableRoom()
        {
            BookingService service = CreateService();
            RoomRequirements req = new RoomRequirements(30, Equipment.None);
            TimeRange range = Range(10, 0, 11, 0);

            BookingResult result = service.CreateByRequirements(req, range, "user-1");

            Assert.Equal(BookingResult.NoSuitableRoom, result);
            Assert.Empty(service.AllBookings());
        }
    }
}
