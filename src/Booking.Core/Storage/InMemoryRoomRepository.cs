using Booking.Core.Domain;

namespace Booking.Core.Storage;

public class InMemoryRoomRepository : IRoomRepository
{
    private readonly List<Room> _rooms = new List<Room>();

    public void Add(Room room) => _rooms.Add(room);

    public Room? Get(string name) => _rooms.FirstOrDefault(r => r.Name == name);

    public IReadOnlyList<Room> All() => _rooms;
}