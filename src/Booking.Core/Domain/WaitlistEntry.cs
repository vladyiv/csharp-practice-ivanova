namespace Booking.Core.Domain;

public class WaitlistEntry
{
    public string Id { get; }
    public string RoomName { get; }
    public TimeRange Range { get; }
    public int RequiredCapacity { get; }
    public Equipment RequiredEquipment { get; }
    public string User { get; }

    public WaitlistEntry(string id, string roomName, TimeRange range, int requiredCapacity, Equipment requiredEquipment, string user)
    {
        Id = id;
        RoomName = roomName;
        Range = range;
        RequiredCapacity = requiredCapacity;
        RequiredEquipment = requiredEquipment;
        User = user;
    }

    public bool IsSuitable(Room room)
    {
        RoomRequirements requirements = new RoomRequirements(RequiredCapacity, RequiredEquipment);
        return room.Matches(requirements);
    }
}