using Booking.Core.Domain;
using Booking.Core.Rules;
using Booking.Core.Storage;

namespace Booking.Core.Services;

public class BookingService : IBookingService
{
    private readonly IRoomRepository _rooms;
    private readonly IWaitlist _waitlist;
    private readonly IRoomSelector _selector;
    private readonly List<RoomBooking> _bookings = new List<RoomBooking>();
    private readonly TimeProvider _clock;
    private int _nextBookingId = 1;

    public BookingService(IRoomRepository rooms, IWaitlist waitlist, IRoomSelector selector, TimeProvider clock)
    {
        _rooms = rooms;
        _waitlist = waitlist;
        _selector = selector;
        _clock = clock;
    }

    public BookingResult Create(string roomName, TimeRange range, string user)
    {
        if (!BookingRules.NotInPast(range, _clock.GetUtcNow())) return BookingResult.InPast;
        
        if (!BookingRules.WithinWorkingHours(range)) return BookingResult.OutsideWorkingHours;

        if (!BookingRules.WithinMaxDuration(range)) return BookingResult.ExceedsMaxDuration;

        Room? room = _rooms.Get(roomName);
        if (room is null) return BookingResult.NoSuitableRoom;

        bool hasConflict = _bookings.Any(b => b.RoomName == roomName && b.Status == BookingStatus.Active && b.Range.Overlaps(range));

        if (hasConflict) return BookingResult.Conflict;

        RoomBooking booking = new RoomBooking($"B-{_nextBookingId++}", roomName, range, user);
        _bookings.Add(booking);

        return BookingResult.Success;
    }

    public BookingResult CreateByRequirements(RoomRequirements requirements, TimeRange range, string user)
    {
        Room? room = _selector.Select(requirements);
        if (room is null)
            return BookingResult.NoSuitableRoom;

        return Create(room.Name, range, user);
    }

    public bool Cancel(string bookingId, string username)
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

        if (booking is null) return false;
        
        if (booking.User != username) return false;
        

        bool cancelled = booking.TryCancel();
        if (!cancelled) return false;
            

        Room? room = _rooms.Get(booking.RoomName);
        if (room is not null)
        {
            WaitlistEntry? entry = _waitlist.TryAssignSlot(room, booking.Range);
            if (entry is not null)
            {
                RoomBooking newBooking = new RoomBooking($"B-{_nextBookingId++}", booking.RoomName, entry.Range, entry.User);
                _bookings.Add(newBooking);
            }
        }
        return true;
    }

    public bool Complete(string bookingId, string username)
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

        if (booking.User != username)
            return false;

        return booking.TryComplete();
    }

    public IReadOnlyList<RoomBooking> AllBookings() => _bookings;
}