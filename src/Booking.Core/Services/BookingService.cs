using Booking.Core.Domain;
using Booking.Core.Rules;
using Booking.Core.Storage;

namespace Booking.Core.Services;

public class BookingService : IBookingService
{
    private readonly IRoomRepository _rooms;
    private readonly List<RoomBooking> _bookings = new List<RoomBooking>();
    private readonly TimeProvider _clock;
    private int _nextBookingId = 1;

    public BookingService(IRoomRepository rooms, TimeProvider clock)
    {
        _rooms = rooms;
        _clock = clock;
    }

    public BookingResult Create(string roomName, TimeRange range, string user)
    {
        if (!BookingRules.NotInPast(range, _clock.GetUtcNow())) return BookingResult.InPast;

        if (!BookingRules.WithinWorkingHours(range)) return BookingResult.OutsideWorkingHours;

        if (!BookingRules.WithinMaxDuration(range)) return BookingResult.ExceedsMaxDuration;

        Room room = _rooms.Get(roomName)!;
        if (room is null) return BookingResult.NoSuitableRoom;

        bool hasConflict = _bookings.Any(b => b.RoomName == roomName && b.Status == BookingStatus.Active && b.Range.Overlaps(range));

        if (hasConflict) return BookingResult.Conflict;

        RoomBooking booking = new RoomBooking($"B-{_nextBookingId++}", roomName, range, user);
        _bookings.Add(booking);
        return BookingResult.Success;
    }

    public bool Cancel(string bookingId)
    {
        RoomBooking? booking = null;
        foreach (RoomBooking b in _bookings)
        {
            if (b.Id == bookingId)
            {
                booking = b;
                break;
            }
        }

        if (booking is null)
            return false;

        return booking.TryCancel();
    }

    public IReadOnlyList<RoomBooking> AllBookings() => _bookings;
}