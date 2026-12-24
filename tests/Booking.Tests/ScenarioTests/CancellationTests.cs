using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using Microsoft.Extensions.Time.Testing;

namespace Booking.Tests.ScenarioTests;

public class CancellationTests
{
    private static readonly DateOnly Date = new DateOnly(2026, 12, 15);
    private static TimeRange range = new TimeRange(Date, new TimeOnly(10, 0), new TimeOnly(11, 0));

    private static BookingService CreateService()
    {
        InMemoryRoomRepository repo = new InMemoryRoomRepository();
        repo.Add(new Room("R-1", 4, Equipment.None));
        Waitlist waitlist = new Waitlist();
        RoomSelector roomSelector = new RoomSelector(repo);
        FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
        return new BookingService(repo, waitlist, roomSelector, clock);
    }

    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses")]
    public void Cancel_Active_FreesSlot()
    {        
        BookingService service = CreateService();
        service.Create("R-1", range, "user-1");
        RoomBooking booking = service.AllBookings()[0];

        bool result = service.Cancel(booking.Id, "user-1");

        Assert.True(result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        BookingResult rebook = service.Create("R-1", new TimeRange(Date, new TimeOnly(10, 30), new TimeOnly(11, 30)), "user-2");
        Assert.Equal(BookingResult.Success, rebook);
    }

    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses")]
    public void Cancel_Twice_ReturnsFalse()
    {
        BookingService service = CreateService();
        service.Create("R-1", range, "user-1");
        RoomBooking booking = service.AllBookings()[0];
        service.Cancel(booking.Id, "user-1");

        bool second = service.Cancel(booking.Id, "user-1");

        Assert.False(second);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    [Trait("UserStory", "US-06")]
    [Trait("TestStory", "TS-07 Cancel with various statuses")]
    public void Cancel_NonExistent_ReturnsFalse()
    {
        BookingService service = CreateService();
        bool result = service.Cancel("B-999", "user-1");
        Assert.False(result);
    }
}
