namespace Booking.Core.Domain;

public class RoomBooking
{
    public string Id { get; }
    public string RoomName { get; }
    public TimeRange Range { get; }
    public string User { get; }
    public BookingStatus Status { get; private set; }

    public RoomBooking(string id, string roomName, TimeRange range, string user)
    {
        Id = id;
        RoomName = roomName;
        Range = range;
        User = user;
        Status = BookingStatus.Active;
    }
    public bool TryCancel()
    {
        if (Status != BookingStatus.Active)
            return false;

        Status = BookingStatus.Cancelled;
        return true;
    }

    public bool TryComplete()
    {
        if (Status != BookingStatus.Active)
            return false;

        Status = BookingStatus.Completed;
        return true;
    }
}