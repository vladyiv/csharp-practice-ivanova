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
            IRoomSelector selector = new RoomSelector(repo);
            TimeProvider clock = TimeProvider.System;

            BookingService service = new BookingService(repo, waitlist, selector, clock);

            ReportService reports = new ReportService(service);
            ConsoleMenu menu = new ConsoleMenu(service, waitlist, repo, reports);
            menu.Run();
        }
    }
}