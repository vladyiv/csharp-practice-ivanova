namespace Booking.Core.Domain;

public class Room
{
    public string Name { get; }
    public int Capacity { get; }
    public Equipment Equipment { get; }

    public Room(string name, int capacity, Equipment equipment)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название комнаты не может быть пустым!");
        if (capacity < 1)
            throw new ArgumentException("Вместимость должна быть не меньше 1 человека!");

        Name = name;
        Capacity = capacity;
        Equipment = equipment;
    }

    public bool Matches(RoomRequirements req) => Capacity >= req.MinCapacity && (Equipment & req.RequiredEquipment) == req.RequiredEquipment;
}