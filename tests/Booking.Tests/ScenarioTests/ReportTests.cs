using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using Microsoft.Extensions.Time.Testing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.ScenarioTests
{
    public class ReportScenarios
    {
        private static readonly DateOnly Date = new(2026, 12, 15);

        [Fact]
        [Trait("UserStory", "US-10")]
        [Trait("TestStory", "TS-14 Report")]
        public void GetUtilization_CountsOnlyActive()
        {
            InMemoryRoomRepository repo = new InMemoryRoomRepository();
            repo.Add(new Room("R-1", 4, Equipment.None));
            Waitlist waitlist = new Waitlist();
            RoomSelector selector = new RoomSelector(repo);
            FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
            BookingService service = new BookingService(repo, waitlist, selector, clock);
            ReportService reports = new ReportService(service);

            service.Create("R-1", new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0)), "u1");
            service.Create("R-1", new TimeRange(Date, new TimeOnly(12, 0), new TimeOnly(13, 0)), "u2");
            service.Create("R-1", new TimeRange(Date, new TimeOnly(14, 0), new TimeOnly(15, 0)), "u3");
            RoomBooking third = service.AllBookings()[2];
            service.Cancel(third.Id, "u3");

            UtilizationReport report = reports.GetUtilization("R-1", Date, Date);

            Assert.Equal(2, report.OccupiedHours);
            Assert.Equal(9, report.TotalHours);
            Assert.Equal(7, report.AvailableHours);
        }
    }
}
