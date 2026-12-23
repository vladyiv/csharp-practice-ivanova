using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;

namespace Booking.App;

public class ConsoleMenu
{
    private readonly IBookingService _bookings;
    private readonly IWaitlist _waitlist;
    private readonly IRoomRepository _rooms;

    public ConsoleMenu(IBookingService bookings, IWaitlist waitlist, IRoomRepository rooms)
    {
        _bookings = bookings;
        _waitlist = waitlist;
        _rooms = rooms;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("┌─ Выберите действие  ────────────────────-──┐");
            Console.WriteLine("|  1 - Забронировать комнату                 |");
            Console.WriteLine("|  2 - Отменить бронь                        |");
            Console.WriteLine("|  3 - Встать в лист ожидания                |");
            Console.WriteLine("|  4 - Показать все брони                    |");
            Console.WriteLine("|  5 - Показать комнаты                      |");
            Console.WriteLine("|  Чтобы выйти, введите любой другой символ  |");
            Console.WriteLine("└────────────────────────────────────────────┘");
            Console.WriteLine();

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    BookRoom();
                    break;
                case "2":
                    CancelBooking();
                    break;
                case "3":
                    EnqueueWaitlist();
                    break;
                case "4":
                    ShowBookings();
                    break;
                case "5":
                    ShowRooms();
                    break;
                default:
                    break;
            }
        }
    }

    private void BookRoom()
    {
        Console.Write("Введите день: ");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите месяц: ");
        int b = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите год: ");
        int c = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите номер комнаты: ");
        string roomName = Console.ReadLine()!;

        DateOnly date = new DateOnly(c, b, a);
        TimeOnly start = new TimeOnly(10, 0);
        TimeOnly end = new TimeOnly(11, 0);
        string user = "vlada";

        TimeRange range = new TimeRange(date, start, end);
        BookingResult result = _bookings.Create(roomName!, range, user);
        Console.WriteLine($"Результат: {result}");
    }

    private void CancelBooking()
    {
        Console.Write("Введите номер комнаты: ");
        string id = Console.ReadLine()!;
        bool ok = _bookings.Cancel(id!);
        Console.WriteLine(ok ? "Бронь отменена." : "Бронь не найдена или уже отменена.");
    }

    private void EnqueueWaitlist()
    {
        Console.Write("Введите день: ");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите месяц: ");
        int b = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите год: ");
        int c = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите номер комнаты: ");
        string roomName = Console.ReadLine()!;

        DateOnly date = new DateOnly(c, b, a);
        TimeOnly start = new TimeOnly(10, 0);
        TimeOnly end = new TimeOnly(11, 0);
        Console.Write("Введите количество человек: ");
        int capacity = Convert.ToInt32(Console.ReadLine());
        string user = "notvlada";

        TimeRange range = new TimeRange(date, start, end);
        WaitlistEntry entry = _waitlist.Enqueue(roomName!, range, capacity, Equipment.None, user);
        Console.WriteLine($"Заявка создана: {entry.Id}");
    }

    private void ShowBookings()
    {
        IReadOnlyList<RoomBooking> bookings = _bookings.AllBookings();
        if (bookings.Count == 0)
        {
            Console.WriteLine("Броней нет.");
            return;
        }

        foreach (RoomBooking b in bookings)
        {
            Console.WriteLine($"{b.Id} | {b.RoomName} | {b.Range.Date} {b.Range.Start}-{b.Range.End} | {b.User} | {b.Status}");
        }
    }

    private void ShowRooms()
    {
        IReadOnlyList<Room> rooms = _rooms.All();
        foreach (Room r in rooms)
        {
            Console.WriteLine($"{r.Name} | {r.Capacity} чел. | {r.Equipment}");
        }
    }
}