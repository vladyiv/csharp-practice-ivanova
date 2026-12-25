using Booking.Core.Domain;
using Booking.Core.Storage;

namespace Booking.Core.Services;

public interface IBookingService
{
    BookingResult Create(string roomName, TimeRange range, string user);
    BookingResult CreateByRequirements(RoomRequirements requirements, TimeRange range, string user);
    bool Cancel(string bookingId, string username);
    bool Complete(string bookingId, string username);
    IReadOnlyList<RoomBooking> AllBookings();
}