using Booking.Core.Domain;

namespace Booking.Core.Services;

public class Waitlist : IWaitlist
{
    private readonly List<WaitlistEntry> _entries = new List<WaitlistEntry>();
    private int _nextEntryId = 1;

    public IReadOnlyList<WaitlistEntry> All() => _entries;

    public WaitlistEntry Enqueue(string roomName, TimeRange range, int requiredCapacity, Equipment requiredEquipment, string user)
    {
        WaitlistEntry entry = new WaitlistEntry($"E-{_nextEntryId++}", roomName, range, requiredCapacity, requiredEquipment, user);
        _entries.Add(entry);
        return entry;
    }

    public WaitlistEntry? TryAssignSlot(Room room, TimeRange range)
    {
        foreach (WaitlistEntry entry in _entries)
        {
            if (entry.RoomName == room.Name && entry.Range.Date == range.Date && entry.Range.Overlaps(range) && entry.IsSuitable(room))
            {
                _entries.Remove(entry);
                return entry;
            }
        }
        return null;
    }
}