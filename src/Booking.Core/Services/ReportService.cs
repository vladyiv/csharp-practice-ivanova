using Booking.Core.Domain;

namespace Booking.Core.Services;

public class ReportService : IReportService
{
    private const int workingHours = 9;
    private readonly IBookingService _bookings;

    public ReportService(IBookingService bookings)
    {
        _bookings = bookings;
    }

    public UtilizationReport GetUtilization(string roomName, DateOnly from, DateOnly to)
    {
        int occupied = 0;

        foreach (RoomBooking booking in _bookings.AllBookings())
        {
            if (booking.RoomName != roomName)
                continue;
            if (booking.Status == BookingStatus.Cancelled)
                continue;
            if (booking.Range.Date < from || booking.Range.Date > to)
                continue;

            occupied += (int)(booking.Range.End - booking.Range.Start).TotalHours;
        }

        int days = to.DayNumber - from.DayNumber + 1;
        int total = days * workingHours;
        int available = total - occupied;        

        return new UtilizationReport(occupied, available, total);
    }
}