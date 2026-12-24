using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using Microsoft.Extensions.Time.Testing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.Tests.ScenarioTests;

public class WaitlistTests
{
    private static readonly DateOnly Date = new(2026, 12, 15);
    private static TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));

    private static (BookingService service, Waitlist waitlist) CreateService()
    {
        InMemoryRoomRepository repo = new InMemoryRoomRepository();
        repo.Add(new Room("R-1", 6, Equipment.None));
        Waitlist waitlist = new Waitlist();
        RoomSelector roomSelector = new RoomSelector(repo);
        FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
        BookingService service = new BookingService(repo, waitlist, roomSelector, clock);
        return (service, waitlist);
    }      

    [Fact]
    [Trait("UserStory", "US-07")]
    [Trait("TestStory", "TS-08 Waitlist")]
    public void Enqueue_WhenRoomBusy_CreatesWaitingEntry()
    {
        (BookingService service, Waitlist waitlist) = CreateService();
        service.Create("R-1", range, "user-1");

        WaitlistEntry entry = waitlist.Enqueue("R-1", range, 4, Equipment.None, "user-2");

        Assert.Equal("E-1", entry.Id);
        Assert.Equal("R-1", entry.RoomName);
        Assert.Equal(range, entry.Range);
        Assert.Equal("user-2", entry.User);
    }

    [Fact]
    [Trait("UserStory", "US-07")]
    [Trait("TestStory", "TS-08 Waitlist")]
    public void Cancel_AssignsSlotToFirstSuitable()
    {
        (BookingService service, Waitlist waitlist) = CreateService();
        service.Create("R-1", range, "user-1");
        RoomBooking firstBooking = service.AllBookings()[0];

        waitlist.Enqueue("R-1", range, 4, Equipment.None, "user-2");
        waitlist.Enqueue("R-1", range, 4, Equipment.None, "user-3");

        service.Cancel(firstBooking.Id, firstBooking.User);

        Assert.Equal(2, service.AllBookings().Count);
        RoomBooking reassigned = service.AllBookings()[1];
        Assert.Equal("user-2", reassigned.User);
        Assert.Equal(range, reassigned.Range);
    }

    [Fact]
    [Trait("UserStory", "US-07")]
    [Trait("TestStory", "TS-09 Skip unsuitable assigns")]
    public void Cancel_SkipsUnsuitableAssigns()
    {
        (BookingService service, Waitlist waitlist) = CreateService();
        service.Create("R-1", range, "user-1");
        RoomBooking firstBooking = service.AllBookings()[0];

        waitlist.Enqueue("R-1", range, 10, Equipment.None, "user-big");
        waitlist.Enqueue("R-1", range, 4, Equipment.None, "user-small");

        service.Cancel(firstBooking.Id, firstBooking.User);

        Assert.Equal(2, service.AllBookings().Count);
        RoomBooking reassigned = service.AllBookings()[1];
        Assert.Equal("user-small", reassigned.User);
    }
}
