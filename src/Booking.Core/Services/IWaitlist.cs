using Booking.Core.Domain;

namespace Booking.Core.Services;

public interface IWaitlist
{
    WaitlistEntry Enqueue(string roomName, TimeRange range, int requiredCapacity, Equipment requiredEquipment, string user);
    WaitlistEntry? TryAssignSlot(Room room, TimeRange range);
    IReadOnlyList<WaitlistEntry> All();
}