using Booking.Core.Domain;
using Booking.Core.Services;
using Booking.Core.Storage;

namespace Booking.App;

public class ConsoleMenu
{
    private readonly IBookingService _bookings;
    private readonly IWaitlist _waitlist;
    private readonly IRoomRepository _rooms;
    private readonly IReportService _reports;

    public ConsoleMenu(IBookingService bookings, IWaitlist waitlist, IRoomRepository rooms, IReportService reports)
    {
        _bookings = bookings;
        _waitlist = waitlist;
        _rooms = rooms;
        _reports = reports;
    }

    public void Run()
    {
        //_bookings.Create("R-1", new TimeRange(new DateOnly(2026, 12, 25), new TimeOnly(12, 0), new TimeOnly(13, 0)), "vlada");
        //_bookings.Create("R-1", new TimeRange(new DateOnly(2026, 12, 25), new TimeOnly(13, 0), new TimeOnly(14, 0)), "notvlada");
        string username = LogIn();
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("┌─ Выберите действие  ──────────────────────────┐");
            Console.WriteLine("|  1 - Забронировать конкретную комнату         |");
            Console.WriteLine("|  2 - Подобрать комнату под мои требования     |");
            Console.WriteLine("|  3 - Отменить бронь                           |");
            Console.WriteLine("|  4 - Изменить статус брони на 'Completed'     |");
            Console.WriteLine("|  5 - Встать в очередь                         |");
            Console.WriteLine("|  6 - Показать все брони                       |");
            Console.WriteLine("|  7 - Показать все комнаты                     |");
            Console.WriteLine("|  8 - Показать заявки в очереди                |");
            Console.WriteLine("|  9 - Показать отчёт за период                 |");
            Console.WriteLine("|  0 - Войти под другой учётной записью         |");
            Console.WriteLine("|  Чтобы выйти, введите любой другой символ     |");
            Console.WriteLine("└───────────────────────────────────────────────┘");
            Console.WriteLine();

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    BookRoom(username);
                    break;
                case "2":
                    BookSuitable(username);
                    break;
                case "3":
                    CancelBooking(username);
                    break;
                case "4":
                    CompleteBooking(username);
                    break;
                case "5":
                    EnqueueWaitlist(username);
                    break;
                case "6":
                    ShowBookings();
                    break;
                case "7":
                    ShowRooms();
                    break;
                case "8":
                    ShowWaitlist();
                    break;
                case "9":
                    ShowReport();
                    break;
                case "0":
                    username = LogIn();
                    break;
                default:
                    return;
            }
        }
    }

    // Бронь комнаты (обычная)
    private void BookRoom(string username)
    {
        if (!TryReadTimeRange(out DateOnly date, out TimeRange range))
            return;

        ShowRooms();
        Console.Write("Выберите комнату: ");
        string roomName = Console.ReadLine() ?? "";

        Room? room = _rooms.Get(roomName);
        if (room is null)
        {
            Console.WriteLine("Комната не найдена.");
            return;
        }

        BookingResult result = _bookings.Create(roomName, range, username);
        Console.WriteLine($"Результат: {result}");

        HandleBookingResult(result, date, username, roomName, range);
    }

    // Бронь с предпочтениями
    private void BookSuitable(string username)
    {
        while (true)
        {
            if (!TryReadTimeRange(out DateOnly date, out TimeRange range))
                return;

            Console.Write("Введите количество человек: ");
            int capacity = Logic.SafeInputIntPos();

            Equipment eq = ReadEquipment();
            RoomRequirements req = new RoomRequirements(capacity, eq);

            BookingResult result = _bookings.CreateByRequirements(req, range, username);

            if (result == BookingResult.NoSuitableRoom)
            {
                Console.WriteLine("Нет комнаты, подходящей под ваши требования :(");
                Console.WriteLine("1 - Изменить требования");
                Console.WriteLine("2 - Отменить оформление");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                if (choice == "1")
                    continue;

                Console.WriteLine("Оформление отменено.");
                return;
            }

            if (result == BookingResult.Conflict)
            {
                Console.WriteLine("Подходящая комната занята в это время :( Попробуйте другое время или встаньте в очередь (пункт 5).");
                return;
            }

            HandleBookingResult(result, date, username, string.Empty, range);
            return;
        }
    }

    // Отмена
    private void CancelBooking(string username)
    {
        Console.Write("Введите номер брони: ");
        string id = Console.ReadLine()!;
        if (_bookings.Cancel(id, username)) Console.WriteLine("Бронь отменена.");
        else Console.WriteLine("Бронь не найдена или уже отменена.");
    }

    // Завершить бронь
    private void CompleteBooking(string username)
    {
        Console.Write("Введите номер брони: ");
        string id = Console.ReadLine() ?? "";

        bool ok = _bookings.Complete(id, username);
        Console.WriteLine(ok ? "Бронь завершена." : "Не удалось завершить бронь.");
    }

    // Встать в очередь
    private void EnqueueWaitlist(string username)
    {
        if (!TryReadTimeRange(out DateOnly date, out TimeRange range))
            return;

        ShowRooms();
        Console.Write("Выберите комнату: ");
        string? roomName = Console.ReadLine() ?? "";

        Room? room = _rooms.Get(roomName);
        if (room is null)
        {
            Console.WriteLine("Комната не найдена.");
            return;
        }

        Console.Write("Введите количество человек: ");
        int capacity = Logic.SafeInputIntPos();

        Equipment eq = ReadEquipment();

        WaitlistEntry entry = _waitlist.Enqueue(roomName, range, capacity, eq, username);
        Console.WriteLine("Ваша заявка в очереди:");
        Console.WriteLine($"{entry.Id} | {entry.RoomName} | {entry.Range.Date}, {entry.Range.Start} - {entry.Range.End} | {entry.RequiredCapacity} чел. | Оборудование: {entry.RequiredEquipment} |  {entry.User}");
    }

    // Показать брони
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

    // Показать комнаты
    private void ShowRoom(Room room) => Console.WriteLine($"{room.Name} | {room.Capacity} чел. | Оборудование: {room.Equipment}");

    private void ShowRooms()
    {
        IReadOnlyList<Room> rooms = _rooms.All();
        foreach (Room r in rooms) ShowRoom(r);
    }

    // Показать очередь
    private void ShowWaitlist()
    {
        IReadOnlyList<WaitlistEntry> waitlist = _waitlist.All();
        if (waitlist.Count == 0)
        {
            Console.WriteLine("Очередь пуста.");
            return;
        }
        foreach (WaitlistEntry we in waitlist)
        {
            Console.WriteLine($"{we.Id} | {we.RoomName} | {we.Range.Date}, {we.Range.Start} - {we.Range.End} | {we.RequiredCapacity} чел. | Оборудование: {we.RequiredEquipment} |  {we.User}");
        }
    }
    
    // Отчёт
    private void ShowReport()
    {
        ShowRooms();
        Console.Write("Комната: ");
        string roomName = Console.ReadLine() ?? "";

        Room? room = _rooms.Get(roomName);
        if (room is null)
        {
            Console.WriteLine("Комната не найдена.");
            return;
        }

        Console.Write("Начало периода с (DD.MM.YYYY): ");
        if (!TryParseDate(Console.ReadLine(), out DateOnly from))
        {
            Console.WriteLine("Неверный формат даты.");
            return;
        }

        Console.Write("Окончание периода (DD.MM.YYYY): ");
        if (!TryParseDate(Console.ReadLine(), out DateOnly to))
        {
            Console.WriteLine("Неверный формат даты.");
            return;
        }

        if (from > to)
        {
            Console.WriteLine("Начало периода позже окончания.");
            return;
        }

        UtilizationReport report = _reports.GetUtilization(roomName, from, to);
        Console.WriteLine($"Занятые часы: {report.OccupiedHours} ч.");
        Console.WriteLine($"Доступные часы: {report.AvailableHours} ч.");
        Console.WriteLine($"Всё рабочее время: {report.TotalHours} ч.");
    }

    // Вход
    private string LogIn()
    {
        Console.Write("Введите username: ");
        string username = Logic.SafeInputString();
        Console.WriteLine($"Добро пожаловать, {username}!");
        return username;
    }


    // Вспомогательные

    private bool TryReadTimeRange(out DateOnly date, out TimeRange range)
    {
        date = default;
        range = default;

        Console.Write("Введите дату (DD.MM.YYYY): ");
        if (!TryParseDate(Console.ReadLine(), out date))
        {
            Console.WriteLine("Неверный формат!");
            return false;
        }

        Console.Write("Введите начало брони (HH:MM): ");
        string? rawStart = Console.ReadLine();

        Console.Write("Введите окончание брони (HH:MM): ");
        string? rawEnd = Console.ReadLine();

        if (!TryParseTimeRange(date, rawStart, rawEnd, out range))
        {
            Console.WriteLine("Неверный формат!");
            return false;
        }
        return true;
    }

    private static Equipment ReadEquipment()
    {
        Equipment eq = Equipment.None;

        Console.Write("Нужен проектор? (y/n): ");
        if ((Console.ReadLine() ?? string.Empty).Trim().ToLower() == "y")
            eq |= Equipment.Projector;

        Console.Write("Нужна доска? (y/n): ");
        if ((Console.ReadLine() ?? string.Empty).Trim().ToLower() == "y")
            eq |= Equipment.Board;

        Console.Write("Нужна видеоконференция? (y/n): ");
        if ((Console.ReadLine() ?? string.Empty).Trim().ToLower() == "y")
            eq |= Equipment.VideoConference;

        return eq;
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

    private bool TryTransferBooking(DateOnly date, string username, string roomName)
    {
        Console.Write("Введите начало брони (HH:MM): ");
        string? rawStart = Console.ReadLine();
        Console.Write("Введите окончание брони (HH:MM): ");
        string? rawEnd = Console.ReadLine();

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

    private void HandleBookingResult(BookingResult result, DateOnly date, string username, string roomName, TimeRange range)
    {
        switch (result)
        {
            case BookingResult.Success:
                IReadOnlyList<RoomBooking> all = _bookings.AllBookings();
                RoomBooking last = all[all.Count - 1];
                Console.WriteLine("Ваша бронь:");
                Console.WriteLine($"{last.Id} | {last.RoomName} | {last.Range.Date}, {last.Range.Start} - {last.Range.End} | {last.User} | {last.Status}");
                return;

            case BookingResult.InPast:
                Console.WriteLine("Нельзя оформлять бронь задним числом!");
                return;

            case BookingResult.ExceedsMaxDuration:
                Console.WriteLine("Максимальная длительность брони — 4 часа!");
                return;

            case BookingResult.OutsideWorkingHours:
                Console.WriteLine("Бронирование доступно только с 9:00 до 18:00!");
                return;

            case BookingResult.NoSuitableRoom:
                Console.WriteLine("Нет комнаты, подходящей под ваши требования :(");
                return;

            case BookingResult.Conflict:
                HandleConflict(date, username, roomName, range);
                return;

            default:
                Console.WriteLine($"Результат: {result}");
                return;
        }
    }

    private void HandleConflict(DateOnly date, string username, string roomName, TimeRange range)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Ваша бронь пересеклась с другой имеющейся бронью :(");
            Console.WriteLine("1 - Перенести бронь");
            Console.WriteLine("2 - Встать в очередь");
            Console.WriteLine("3 - Отменить оформление брони");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    if (TryTransferBooking(date, username, roomName))
                        return;
                    break;

                case "2":
                    Console.Write("Введите количество человек: ");
                    int capacity = Logic.SafeInputIntPos();

                    WaitlistEntry entry = _waitlist.Enqueue(roomName, range, capacity, Equipment.None, username);
                    Console.WriteLine("Ваша заявка:");
                    Console.WriteLine($"{entry.Id} | {entry.RoomName} | {entry.Range.Date}, {entry.Range.Start} - {entry.Range.End} | {entry.RequiredCapacity} чел. | {entry.RequiredEquipment} | {entry.User}");
                    return;

                case "3":
                    Console.WriteLine("Оформление брони отменено.");
                    return;

                default:
                    Console.WriteLine("Некорректный ввод.");
                    break;
            }
        }
    }
}