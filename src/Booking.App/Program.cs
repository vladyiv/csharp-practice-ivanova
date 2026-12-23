using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using Microsoft.Extensions.Time.Testing;

namespace Booking.App
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            InMemoryRoomRepository repo = new InMemoryRoomRepository();
            repo.Add(new Room("R-1", 4, Equipment.None));
            repo.Add(new Room("R-2", 6, Equipment.Projector));
            repo.Add(new Room("R-3", 10, Equipment.VideoConference | Equipment.Board));

            Waitlist waitlist = new Waitlist();
            FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 23, 0, 0, 0, TimeSpan.Zero));
            BookingService service = new BookingService(repo, waitlist, clock);

            ConsoleMenu menu = new ConsoleMenu(service, waitlist, repo);
            menu.Run();
        }
    }
}