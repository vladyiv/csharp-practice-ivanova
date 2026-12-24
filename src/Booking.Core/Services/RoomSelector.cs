using Booking.Core.Domain;
using Booking.Core.Storage;

namespace Booking.Core.Services;

public class RoomSelector : IRoomSelector
{
    private readonly IRoomRepository _rooms;

    public RoomSelector(IRoomRepository rooms)
    {
        _rooms = rooms;
    }

    public Room? Select(RoomRequirements requirements)
    {
        foreach (Room room in _rooms.All())
        {
            if (room.Matches(requirements))
                return room;
        }

        return null;
    }
}