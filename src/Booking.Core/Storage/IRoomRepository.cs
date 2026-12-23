using Booking.Core.Domain;

namespace Booking.Core.Storage;

public interface IRoomRepository
{
    void Add(Room room);
    Room? Get(string name);
    IReadOnlyList<Room> All();
}