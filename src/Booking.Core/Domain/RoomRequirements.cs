namespace Booking.Core.Domain;

public readonly record struct RoomRequirements(int MinCapacity, Equipment RequiredEquipment);