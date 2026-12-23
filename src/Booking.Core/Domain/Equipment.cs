namespace Booking.Core.Domain;

[Flags]
public enum Equipment
{
    None = 0,
    Projector = 1,
    Board = 2,
    VideoConference = 4
}