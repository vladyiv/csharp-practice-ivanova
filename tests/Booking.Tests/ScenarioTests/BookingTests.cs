using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.ScenarioTests
{
    public class BookingScenarios
    {
        private static readonly DateOnly Date = new DateOnly (2026, 12, 15);

        private static (BookingService service, InMemoryRoomRepository repo) CreateService()
        {
            InMemoryRoomRepository repo = new InMemoryRoomRepository();
            repo.Add(new Room("R-1", 4, Equipment.None));
            BookingService service = new BookingService(repo, TimeProvider.System);
            return (service, repo);
        }

        [Fact]
        [Trait("UserStory", "US-04")]
        [Trait("TestStory", "TS-04 Successful booking")]
        public void Create_OnFreeSlot_Succeeds()
        {
            (BookingService service, InMemoryRoomRepository _) = CreateService();
            TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));

            BookingResult result = service.Create("R-1", range, "user-1");

            Assert.Equal(BookingResult.Success, result);
            RoomBooking booking = Assert.Single(service.AllBookings());
            Assert.Equal("B-1", booking.Id);
            Assert.Equal(BookingStatus.Active, booking.Status);
        }

        [Fact]
        [Trait("UserStory", "US-04")]
        [Trait("TestStory", "TS-05 Booking conflict")]
        public void Create_OnConflict_IsRejected()
        {
            (BookingService service, InMemoryRoomRepository _) = CreateService();
            TimeRange existing = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));
            service.Create("R-1", existing, "user-1");

            TimeRange overlapping = new TimeRange(Date, new TimeOnly(10, 30), new TimeOnly(11, 30));
            BookingResult result = service.Create("R-1", overlapping, "user-2");

            Assert.Equal(BookingResult.Conflict, result);
            Assert.Single(service.AllBookings());
        }
    }
}
