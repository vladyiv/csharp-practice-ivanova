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
            Console.WriteLine("┌─ Выберите действие  ───────────────────────┐");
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

    private void BookRoom(string username)
    {
        Console.Write("Введите дату (DD.MM.YYYY): ");
        string? rawDate = Console.ReadLine() ;

        if (!TryParseDate(rawDate, out DateOnly date))
        {
            Console.WriteLine("Неверный формат даты. Используйте DD.MM.YYYY.");
            return;
        }

        ShowRooms();
        Console.Write("Выберите комнату: ");
        string? roomName = Console.ReadLine() ;

        Console.Write("Введите начало брони (HH:MM): ");
        string? rawStart = Console.ReadLine() ;

        Console.Write("Введите окончание брони (HH:MM): ");
        string? rawEnd = Console.ReadLine() ;

        if (!TryParseTime(rawStart, out TimeOnly start) || !TryParseTime(rawEnd, out TimeOnly end))
        {
            Console.WriteLine("Неверный формат времени. Используйте HH:MM.");
            return;
        }

        TimeRange range;
        try
        {
            range = new TimeRange(date, start, end);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        Console.Write("Введите количество человек: ");
        int capacity = Convert.ToInt32(Console.ReadLine());

        Equipment eq = Equipment.None;

        RoomRequirements req = new RoomRequirements(capacity, eq);
        BookingResult result = _bookings.CreateByRequirements(req, range, username);
        Console.WriteLine($"Результат: {result}");

        if (result == BookingResult.Success)
        {            
            IReadOnlyList<RoomBooking> all = _bookings.AllBookings();
            RoomBooking last = all[all.Count - 1];
            Console.WriteLine("Ваша бронь:");
            Console.WriteLine($"{last.Id} | {last.RoomName} | {last.Range.Date}, {last.Range.Start} - {last.Range.End} | {last.User} | {last.Status}");
            return;
        }

        if (result == BookingResult.Conflict)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Ваша бронь пересеклась с другой имеющейся бронью.");
                Console.WriteLine("1 - Перенести бронь");
                Console.WriteLine("2 - Встать в очередь");
                Console.WriteLine("3 - Отменить оформление брони");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        if (TryTransferBooking(date, username, ref roomName, range))
                            return;
                        break;

                    case "2":
                        WaitlistEntry entry = _waitlist.Enqueue(roomName, range, capacity, Equipment.None, username);
                        Console.WriteLine("Ваша заявка:");
                        Console.WriteLine($"{entry.Id} | {entry.RoomName} | {entry.Range.Date}, {entry.Range.Start} - {entry.Range.End} | {entry.RequiredCapacity} чел. | Оборудование: {entry.RequiredEquipment} |  {entry.User}");
                        break;

                    case "3":
                        Console.WriteLine("Оформление брони отменено.");
                        return;

                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }
    }

    private void CancelBooking(string username)
    {
        Console.Write("Введите номер брони: ");
        string id = Console.ReadLine()!;
        _bookings.Cancel(id, username);
    }

    private void EnqueueWaitlist(string username)
    {
        Console.Write("Введите дату (DD.MM.YYYY): ");
        string? rawDate = Console.ReadLine() ;

        if (!TryParseDate(rawDate, out DateOnly date))
        {
            Console.WriteLine("Неверный формат даты.");
            return;
        }

        ShowRooms();
        Console.Write("Выберите комнату: ");
        string? roomName = Console.ReadLine() ;

        Console.Write("Введите начало брони (HH:MM): ");
        string? rawStart = Console.ReadLine() ;
        Console.Write("Введите окончание брони (HH:MM): ");
        string? rawEnd = Console.ReadLine() ;

        if (!TryParseTime(rawStart, out TimeOnly start) || !TryParseTime(rawEnd, out TimeOnly end))
        {
            Console.WriteLine("Неверный формат времени.");
            return;
        }
        TimeRange range;
        try
        {
            range = new TimeRange(date, start, end);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        Console.Write("Введите количество человек: ");
        int capacity = Logic.SafeInputIntPos();

        WaitlistEntry entry = _waitlist.Enqueue(roomName, range, capacity, Equipment.None, username);
        Console.WriteLine("Ваша заявка:");
        Console.WriteLine($"{entry.Id} | {entry.RoomName} | {entry.Range.Date}, {entry.Range.Start} - {entry.Range.End} | {entry.RequiredCapacity} чел. | Оборудование: {entry.RequiredEquipment} |  {entry.User}");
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
    private void ShowRoom(Room room) => Console.WriteLine($"{room.Name} | {room.Capacity} чел. | Оборудование: {room.Equipment}");

    private void ShowRooms()
    {
        IReadOnlyList<Room> rooms = _rooms.All();
        foreach (Room r in rooms) ShowRoom(r);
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
        string? username = Console.ReadLine();
        Console.WriteLine($"Добро пожаловать, {username}!");
        return username;
    }

    public static bool TryParseDate(string? raw, out DateOnly date)
    {
        date = default;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        return DateOnly.TryParseExact(raw.Trim(), "dd.MM.yyyy", out date);
    }

    public static bool TryParseTime(string? raw, out TimeOnly time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        string[] parts = raw.Trim().Split(':');
        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes))
            return false;

        if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59)
            return false;

        time = new TimeOnly(hours, minutes);
        return true;
    }

    public static bool TryParseTimeRange(DateOnly date, string? rawStart, string? rawEnd, out TimeRange range)
    {
        range = default;

        if (!TryParseTime(rawStart, out TimeOnly start) || !TryParseTime(rawEnd, out TimeOnly end))
            return false;

        if (start >= end)
            return false;

        range = new TimeRange(date, start, end);
        return true;
    }

    private bool TryTransferBooking(DateOnly date, string username, ref string roomName, TimeRange oldRange)
    {
        Console.Write("Введите начало брони (HH:MM): ");
        string? rawStart = Console.ReadLine() ;
        Console.Write("Введите окончание брони (HH:MM): ");
        string? rawEnd = Console.ReadLine() ;

        if (!TryParseTime(rawStart, out TimeOnly start) || !TryParseTime(rawEnd, out TimeOnly end))
        {
            Console.WriteLine("Неверный формат времени. Используйте HH:MM.");
            return false;
        }

        TimeRange range;
        try
        {
            range = new TimeRange(date, start, end);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }

        BookingResult result = _bookings.Create(roomName, range, username);
        Console.WriteLine($"Результат: {result}");

        if (result == BookingResult.Success)
        {
            IReadOnlyList<RoomBooking> all = _bookings.AllBookings();
            RoomBooking last = all[all.Count - 1];
            Console.WriteLine("Ваша бронь:");
            Console.WriteLine($"{last.Id} | {last.RoomName} | {last.Range.Date}, {last.Range.Start} - {last.Range.End} | {last.User} | {last.Status}");
            return true;
        }

        if (result == BookingResult.Conflict)
            Console.WriteLine("Это время тоже занято. Попробуйте другое.");

        return false;
    }
}