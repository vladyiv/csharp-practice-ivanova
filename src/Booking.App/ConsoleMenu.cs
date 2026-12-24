using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        string username = LogIn();
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("┌─ Выберите действие  ────────────────────-──┐");
            Console.WriteLine("|  1 - Забронировать комнату                 |");
            Console.WriteLine("|  2 - Отменить бронь                        |");
            Console.WriteLine("|  3 - Встать в лист ожидания                |");
            Console.WriteLine("|  4 - Показать все брони                    |");
            Console.WriteLine("|  5 - Показать все комнаты                  |");
            Console.WriteLine("|  6 - Показать список ожидания              |");
            Console.WriteLine("|  7 - Войти под другой учётной записью      |");
            Console.WriteLine("|  Чтобы выйти, введите любой другой символ  |");
            Console.WriteLine("└────────────────────────────────────────────┘");
            Console.WriteLine();

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    BookRoom(username);
                    break;
                case "2":
                    CancelBooking(username);
                    break;
                case "3":
                    EnqueueWaitlist(username);
                    break;
                case "4":
                    ShowBookings();
                    break;
                case "5":
                    ShowRooms();
                    break;
                case "6":
                    ShowWaitlist();
                    break;
                case "7":
                    username = LogIn();
                    break;
                default:
                    break;
            }
        }
    }

    private DateOnly DateConverter(string rawDate)
    {
        string[] dateParts = rawDate.Split(".");
        return new DateOnly(Convert.ToInt32(dateParts[2]), Convert.ToInt32(dateParts[1]), Convert.ToInt32(dateParts[0]));
    }

    private TimeRange TimeRangeConverter(DateOnly date, string rawStart, string rawEnd)
    {
        string[] startParts = rawStart.Split(":");
        string[] endParts = rawEnd.Split(":");
        return new TimeRange(date, new TimeOnly(Convert.ToInt32(startParts[0]), Convert.ToInt32(startParts[1])), new TimeOnly(Convert.ToInt32(endParts[0]), Convert.ToInt32(endParts[1])));
    }

    private void BookRoom(string username)
    {
        Console.Write("Введите дату (DD.MM.YYYY): ");
        string rawDate = Console.ReadLine();
        DateOnly date = DateConverter(rawDate);

        Console.WriteLine("Доступные комнаты:");
        IReadOnlyList<Room> rooms = _rooms.All();
        foreach (Room r in rooms)
        {
            Console.WriteLine($"{r.Name} | {r.Capacity} чел. | Оборудование: {r.Equipment}");
        }
        Console.Write("Выберите комнату: ");
        string roomName = Console.ReadLine();

        Console.Write("Введите начало брони (HH:MM): ");
        string rawStart = Console.ReadLine();
        Console.Write("Введите окончание брони (HH:MM): ");
        string rawEnd = Console.ReadLine();
        TimeRange range = TimeRangeConverter(date, rawStart, rawEnd);

        Console.Write("Введите количество человек: ");
        int capacity = Convert.ToInt32(Console.ReadLine());

        Equipment eq = Equipment.None;

        RoomRequirements req = new RoomRequirements(capacity, eq);
        BookingResult result = _bookings.CreateByRequirements(req, range, username);
        Console.WriteLine($"Результат: {result}");

        if (result == BookingResult.Success)
        {
            Console.WriteLine("Ваша бронь:");
            IReadOnlyList<RoomBooking> all = _bookings.AllBookings();
            RoomBooking last = all[all.Count - 1];
            Console.WriteLine($"{last.Id} | {last.RoomName} | {last.Range.Date}, {last.Range.Start} - {last.Range.End} | {last.User} | {last.Status}");
            return;
        }

        if (result == BookingResult.Conflict)
        {
            Console.WriteLine("Ваша бронь пересеклась с другой имеющейся бронью.");
            Console.WriteLine("1 - Перенести бронь");
            Console.WriteLine("2 - Встать в очередь");
            Console.WriteLine("3 - Отменить оформление брони");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Введите начало брони (HH:MM): ");
                    rawStart = Console.ReadLine();
                    Console.Write("Введите окончание брони (HH:MM): ");
                    rawEnd = Console.ReadLine();
                    range = TimeRangeConverter(date, rawStart, rawEnd);

                    result = _bookings.Create(roomName, range, username);
                    Console.WriteLine($"Результат: {result}");
                    break;
                case "2":
                    Console.Write("Введите дату (DD.MM.YYYY): ");
                    rawDate = Console.ReadLine();
                    date = DateConverter(rawDate);

                    Console.Write("Введите количество людей");
                    capacity = Convert.ToInt32(Console.ReadLine()); 

                    range = TimeRangeConverter(date, rawStart, rawEnd);

                    WaitlistEntry entry = _waitlist.Enqueue(roomName!, range, capacity, Equipment.None, username);
                    Console.WriteLine($"Заявка создана: {entry.Id}.");
                    break;
                default: break;
            }
        }
    }

    private void CancelBooking(string username)
    {
        Console.Write("Введите номер брони: ");
        string id = Console.ReadLine()!;
        bool ok = _bookings.Cancel(id, username);
        Console.WriteLine(ok ? "Бронь отменена." : "Бронь не найдена или уже отменена.");
    }

    private void EnqueueWaitlist(string username)
    {
        Console.Write("Введите дату (DD.MM.YYYY): ");
        string rawDate = Console.ReadLine();
        DateOnly date = DateConverter(rawDate);

        Console.WriteLine("Доступные комнаты:");
        IReadOnlyList<Room> rooms = _rooms.All();
        foreach (Room r in rooms)
        {
            Console.WriteLine($"{r.Name} | {r.Capacity} чел. | Оборудование: {r.Equipment}");
        }
        Console.Write("Выберите комнату: ");
        string roomName = Console.ReadLine();

        Console.Write("Введите начало брони (HH:MM): ");
        string rawStart = Console.ReadLine();
        Console.Write("Введите окончание брони (HH:MM): ");
        string rawEnd = Console.ReadLine();

        TimeRange range = TimeRangeConverter(date, rawStart, rawEnd);

        Console.Write("Введите количество человек: ");
        int capacity = Convert.ToInt32(Console.ReadLine());

        WaitlistEntry entry = _waitlist.Enqueue(roomName, range, capacity, Equipment.None, username);
        Console.WriteLine($"Заявка создана: {entry.Id}.");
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
            Console.WriteLine($"{b.Id} | {b.RoomName} | {b.Range.Date}, {b.Range.Start} - {b.Range.End} | {b.User} | {b.Status}");
        }
    }

    private void ShowRooms()
    {
        IReadOnlyList<Room> rooms = _rooms.All();
        foreach (Room r in rooms)
        {
            Console.WriteLine($"{r.Name} | {r.Capacity} чел. | Оборудование: {r.Equipment}");
        }
    }

    private void ShowWaitlist()
    {
        IReadOnlyList<WaitlistEntry> waitlist = _waitlist.All();
        foreach (WaitlistEntry we in waitlist)
        {
            Console.WriteLine($"{we.Id} | {we.RoomName} | {we.Range.Date}, {we.Range.Start} - {we.Range.End} | {we.RequiredCapacity} чел. | Оборудование: {we.RequiredEquipment} |  {we.User}");
        }
    }

    private string LogIn()
    {
        Console.Write("Введите username: ");
        string username = Console.ReadLine();
        Console.WriteLine($"Добро пожаловать, {username}!");
        return username;
    }
}