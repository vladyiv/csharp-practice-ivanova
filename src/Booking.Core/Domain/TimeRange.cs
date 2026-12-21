namespace Booking.Core.Domain;

public readonly record struct TimeRange
{
    public DateOnly Date { get; }
    public TimeOnly Start { get; }
    public TimeOnly End { get; }
    public TimeRange(DateOnly date, TimeOnly start, TimeOnly end)
    {
        Date = date;
        Start = start;
        End = end;
        if (Start >= End) throw new ArgumentException("Время начала должно быть раньше времени окончания!");
    }

    public bool Overlaps(TimeRange other) => Date == other.Date && Start < other.End && other.Start < End;
}