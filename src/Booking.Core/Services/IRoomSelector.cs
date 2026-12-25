using Booking.Core.Domain;

namespace Booking.Core.Services;

public interface IRoomSelector
{
    Room? Select(RoomRequirements requirements);
}