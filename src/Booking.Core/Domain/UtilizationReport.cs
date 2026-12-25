namespace Booking.Core.Domain;

public record UtilizationReport(int OccupiedHours, int AvailableHours, int TotalHours);
