using Booking.Core.Domain;

namespace Booking.Core.Services;

public interface IReportService
{
    UtilizationReport GetUtilization(string roomName, DateOnly from, DateOnly to);
}