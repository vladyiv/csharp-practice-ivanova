using Booking.Core.Domain;
using Booking.Core.Storage;

namespace Booking.Core.Services;

public interface IBookingService
{
    BookingResult Create(string roomName, TimeRange range, string user);
    IReadOnlyList<RoomBooking> AllBookings();
}