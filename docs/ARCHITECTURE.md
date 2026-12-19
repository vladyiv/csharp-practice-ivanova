# Архитектура: Сервис бронирования переговорных

## 1. Обзор

Приложение «Сервис бронирования переговорных» позволяет арендовывать комнаты с необходимой вместительностью и оборудованием на определённое время через консольное меню. Предусмотрены разные сценарии: успешная бронь, отмена брони, конфликт с существующей бронью, отправление заявки в очередь или нарушение правил бронирования. Приложение работает с разовыми операциями бронирования и отмены, серией броней, очередью и отчётами. Соблюдается правило зависимостей: `Core` ни от чего не зависит и не использует `Console`, UI и сеть. `App` и `Tests` зависят от `Core`, а не друг от друга.


## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `Booling.Core` | classlib | Бизнес-логика: модели, правила, сервисы, интерфейсы | — |
| `Booking.App` | console  | Ввод-вывод, меню, вызов сервисов Core | `Core` |
| `Booking.Tests` | xUnit | Модульные и сценарные тесты | `Core` |

## 3. Компоненты

```mermaid
flowchart LR
    User(["Пользователь"]) --> Menu

    subgraph App["Booking.App — интерфейс"]
        Menu["ConsoleMenu"]
    end

    subgraph Core["Booking.Core — бизнес-логика"]
        Service["BookingService"]
        Rules["BookingRules (static)"]
        Domain["Domain: TimeRange, Room, Booking, WaitlistEntry, RoomRequirements, UtilizationReport"]
        Ports["Интерфейсы: IBookingService, IRoomRepository, IWaitlist, IRoomSelector, IReportService"]
        Storage["Storage: InMemoryRoomRepository"]
    end

    Tests["Booking.Tests"] --> Service
    Menu --> Ports
    Service --> Rules
    Service --> Domain
    Service --> Ports
    Storage -. реализует .-> Ports
```

## 4. Модель предметной области

```mermaid
classDiagram
    class TimeRange {
        <<readonly record struct>>
        +DateOnly Date
        +TimeOnly Start
        +TimeOnly End
        +Overlaps(TimeRange other) bool
    }

    class Equipment {
        <<flags enum>>
        +None
        +Projector
        +Board
    }

    class RoomRequirements {
        <<readonly record struct>>
        +int MinCapacity
        +Equipment RequiredEquipment
    }

    class Room {
        +string Name
        +int Capacity
        +Equipment Equipment
        +Matches(RoomRequirements req) bool
    }

    class BookingStatus {
        <<enum>>
        +Active
        +Cancelled
        +Completed
    }

    class Booking {
        +int Id
        +string RoomName
        +TimeRange Range
        +string User
        +BookingStatus Status
        +TryCancel() bool
    }

    class WaitlistEntryStatus {
        <<enum>>
        +Waiting
        +Assigned
        +Cancelled
    }

    class WaitlistEntry {
        +int Id
        +string RoomName
        +TimeRange Range
        +RoomRequirements Requirements
        +WaitlistEntryStatus Status
        +IsSuitable(Room room) bool
    }

    class UtilizationReport {
        <<record>>
        +int OccupiedHours
        +int AvailableHours
        +int TotalHours
    }

    class IBookingService {
        <<interface>>
        +Create(string roomName, TimeRange range, string user) BookingResult
        +Cancel(int bookingId) bool
    }

    class IRoomRepository {
        <<interface>>
        +Add(Room room)
        +Get(string name) Room?
        +All() IReadOnlyList~Room~
    }

    class IWaitlist {
        <<interface>>
        +Enqueue(WaitlistEntry entry)
        +TryAssignSlot(Room room, TimeRange range) WaitlistEntry?
    }

    class IRoomSelector {
        <<interface>>
        +Select(RoomRequirements req) Room?
    }

    class IReportService {
        <<interface>>
        +GetUtilization(string roomName, DateOnly from, DateOnly to) UtilizationReport
    }

    class BookingService {
        -IRoomRepository rooms
        -IWaitlist waitlist
        -IRoomSelector selector
        -TimeProvider clock
        +Create(...) BookingResult
        +Cancel(...) bool
    }

    class Waitlist {
        -Queue~WaitlistEntry~ queue
        +Enqueue(...)
        +TryAssignSlot(...) WaitlistEntry?
    }

    class RoomSelector {
        -IRoomRepository rooms
        +Select(RoomRequirements req) Room?
    }

    class ReportService {
        -IBookingService bookings
        +GetUtilization(...) UtilizationReport
    }

    class InMemoryRoomRepository {
        +Add(...)
        +Get(...)
        +All() IReadOnlyList~Room~
    }

    class BookingRules {
        <<static>>
        +WithinWorkingHours(TimeRange r) bool
        +WithinMaxDuration(TimeRange r, TimeSpan max) bool
        +NotInPast(TimeRange r, DateTimeOffset now) bool
    }

    class RecurrenceRule {
        +Expand(DateOnly from, DateOnly to) IEnumerable~TimeRange~
        +RolloverIfWeekend(DateOnly d) DateOnly
    }

    class BookingResult {
        <<enum>>
        +Success
        +Conflict
        +OutsideWorkingHours
        +ExceedsMaxDuration
        +InPast
        +NoSuitableRoom
    }

    class ConsoleMenu {
        +Run()
    }

    IBookingService <|.. BookingService
    IRoomRepository <|.. InMemoryRoomRepository
    IWaitlist <|.. Waitlist
    IRoomSelector <|.. RoomSelector
    IReportService <|.. ReportService

    ConsoleMenu --> IBookingService
    BookingService --> IRoomRepository
    BookingService --> IWaitlist
    BookingService --> IRoomSelector
    BookingService --> BookingRules
    BookingService --> BookingResult
    BookingService --> TimeProvider
    Waitlist --> WaitlistEntry
    RoomSelector --> RoomRequirements
    ReportService --> UtilizationReport
    RoomSelector --> IRoomRepository
```

## 5. Ключевой сценарий

```mermaid
sequenceDiagram
    actor U as Клиент
    participant M as ConsoleMenu
    participant S as IBookingService
    participant Repo as IRoomRepository
    participant Sel as IRoomSelector
    participant WL as IWaitlist
    U->>M: «Забронировать»
    M->>S: Create(roomName, range, user)
    S->>Repo: Get(roomName)
    Repo-->>S: Room
    S->>S: BookingRules.* (рабочие часы, длительность, не в прошлом)
    alt правила нарушены
        S-->>M: BookingResult.OutsideWorkingHours / ExceedsMaxDuration / InPast
    else правила ок
        S->>S: проверить пересечения
        alt конфликт
            S->>WL: Enqueue(entry)
            S-->>M: BookingResult.Conflict
        else свободно
            S->>S: создать Booking
            S-->>M: BookingResult.Success
        end
    end
    M-->>U: показать результат
```

## 6. Состояния

```mermaid
stateDiagram-v2
    [*] --> Active: Create (свободно)
    Active --> Cancelled: Cancel (TryCancel)
    Active --> Completed: время прошло (TimeProvider)
    Cancelled --> [*]
    Completed --> [*]
```

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| Хранение комнат | `List<Room>` в `InMemoryRoomRepository` | Мало комнат, поиск по имени линейный | O(n) |
| Хранение броней | `List<Booking>` в `BookingService` | Мало броней, проверка пересечений линейная | O(n) |
| Поиск комнаты по имени | `List<Room>.FirstOrDefault(r => r.Name == name)` | Просто, без лишних структур | O(n) |
| Проверка пересечений | `bookings.Any(b => b.RoomName == roomName && b.Status == Active && b.Range.Overlaps(range))` | Линейный проход по активным броням | O(n) |
| Лист ожидания | `Queue<WaitlistEntry>` в `Waitlist` | FIFO: первым пришёл — первым получил слот | O(1) |
| Выдача слота из очереди | `while (queue.Count > 0) { WaitlistEntry e = queue.Dequeue(); if (e.IsSuitable(room)) return e; }` | Пропуск неподходящих заявок в порядке очереди | O(n) |
| Подбор комнаты | `RoomSelector.Select + Room.Matches` | Линейный поиск по комнатам | O(n) |
| Развёртка серии | `yield return` | Не выдаёт бесконечную серию, экономит память | O(k) (k = количество запрашиваемых записей)|
| Исключения серии | `HashSet<DateOnly>` в `RecurrenceRule`; `if (excluded.Contains(date)){...}` | Быстро и просто| O(1) |
| Отчёт о загрузке | Подсчёт по `List<Booking>` в `ReportService` за период | Простой проход | O(n) |

## 8. Паттерны и принципы

| Паттерн | Где | Зачем |
|---|---|---|
| **Repository** | `IRoomRepository` / `InMemoryRoomRepository` | Отделяет бизнес-логику от хранилища комнат; позволяет в тестах подставить репозиторий с заранее заданными комнатами |
| **Strategy** | `IRoomSelector` / `RoomSelector` | Правила подбора комнаты можно легко поменять, не меняя весь сервис |
| **State** | `Booking` + `BookingStatus` + `TryCancel()` | Бронь сама следит за статусом. Нельзя отменить уже отменённую бронь или изменить статус вне методов |
| **Facade** | `BookingService` | Из меню вызывается метод Create, а все операции (проверка правил, поиск комнаты, проверка пересечений, очередь, создание брони) выполняются внутри сервиса |
| **Port / Adapter** | `TimeProvider` (`FakeTimeProvider` в тестах) | Позволяет зафиксировать дату в тестах с бронью в прошлом и изменением статуса на Completed |

## 9. Ошибки и валидация

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| `TimeRange`: начало позже или равно концу | `ArgumentException` (в `TimeRange`) | «Ошибка: время начала должно быть раньше времени окончания!» |
| Комната: вместимость < 1 чел. или пустое название | `ArgumentException` (в `Room`) | «Ошибка: вместимость должна быть не меньше 1 человека / название не может быть пустым!» |
| Бронь пересекается с существующей | `BookingResult.Conflict` | «Комната занята в это время. Вы добавлены в лист ожидания» |
| Бронь вне рабочих часов | `BookingResult.OutsideWorkingHours` | «Бронирование доступно только с 9:00 до 18:00!» |
| Бронь длиннее 4 часов | `BookingResult.ExceedsMaxDuration` | «Максимальная длительность брони — 4 часа!» |
| Бронь в прошлом | `BookingResult.InPast` | «Нельзя забронировать время в прошлом!» |
| Нет подходящей комнаты под требования | `BookingResult.NoSuitableRoom` | «Нет комнаты, подходящей под ваши параметры :(» |
| Отмена уже отменённой брони | `bool` = `false` (метод `Cancel` / `TryCancel`) | «Бронь уже отменена» |
| Отмена несуществующей брони (неверный id) | `bool` = `false` | «Бронь с таким номером не найдена!» |

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Время | `TimeProvider` | `FakeTimeProvider` |
| Генерация id | Счётчик с префиксом (`R-1`, `R-2` / `E-1`, `E-2`) или явный id из теста | Явные id в тестовых данных (`R-1`, `E-1`); |
| Хранение комнат | `IRoomRepository` | `InMemoryRoomRepository` |
| Лист ожидания | `IWaitlist` | `Waitlist` в памяти |
| Выбор комнаты | `IRoomSelector` | `RoomSelector` в памяти |

**Что и как тестирую:** модульные тесты — правила и расчёты в `BookingRules`, `TimeRange.Overlaps`, `Room.Matches`, `RecurrenceRule`; сценарные тесты — Test Stories на уровне сервисов (`tests/Booking.Tests/Scenarios/`).

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | Хранение комнат в памяти (`InMemoryRoomRepository` со `List<Room>`) | JSON-файл, SQLite, CSV | Нет внешних зависимостей + тесты изолированы и быстрые |
| 2 | Хранение броней в `List<Booking>` внутри `BookingService` | Отдельный репозиторий броней (`IBookingRepository`) | Броней мало, отдельный репозиторий и класс тут необязательны |
| 3 | Результат бронирования — enum `BookingResult` вместо исключений | `BookingConflictException`, `BookingRuleViolationException` | Это нормальный исход, а не авария — `try/catch` не нужен |
| 4 | Валидация `TimeRange` и `Room` в конструкторе (`ArgumentException`) | Валидация в сервисе перед созданием | Некорректный `TimeRange` или комната без названия просто не могут существовать, поэтому они отсекаются сразу |
| 5 | Лист ожидания — `Queue<WaitlistEntry>`, пропуск неподходящих при выдаче слота | Приоритетная очередь | Приоритеты усложнили бы структуру. Обычная очередь отлично справляется с задачей |
| 6 | Исключения серии — `HashSet<DateOnly>` | `List<DateOnly>` | При проверке «дата исключена?» `HashSet` даёт сложность O(1) вместо O(n), которая была бы в обычном списке |
| 7 | Развёртка серии (`yield return`) | Материализация в `List` заранее | Серия «каждую среду до 2099» не должна записываться в память полностью - система зависнет. Берутся только нужные встречи |
| 8 | Время через `TimeProvider` | `DateTime.Now` / `DateTimeOffset.UtcNow` | Тесты с бронью в прошлом и статусом `Completed` требуют фиксированной даты |
| 9 | Подбор комнаты — `IRoomSelector` + `Room.Matches` | Сортировка по вместимости | Берётся первая подходящая комната, поэтому сортировка не нужна |
| 10 | Отмена брони — `bool` (`Cancel` / `TryCancel`) | `InvalidOperationException` при повторной отмене | Повторная отмена и несуществующий id — ожидаемые ситуации, для них не требуется исключений |
| 11 | Оборудование — Флаги `enum Equipment` | `HashSet<string>` / `List<string>` | Комната имеет фиксированный набор характеристик; флаги дают компактную проверку |

## 12. Кто за что отвечает

| Модуль или класс | Ответственный |
|---|---|
| **Domain** — `TimeRange`, `Room`, `Booking`, `WaitlistEntry`, `RoomRequirements`, `Equipment`, `BookingStatus`, `WaitlistEntryStatus`, `UtilizationReport`, `BookingResult` | @vladyiv |
| **Rules** — `BookingRules` | @vladyiv |
| **Services** — `BookingService`, `Waitlist`, `RoomSelector`, `ReportService` | @vladyiv |
| **Storage** — `IRoomRepository`, `InMemoryRoomRepository` | @vladyiv |
| **Recurrence** — `RecurrenceRule` | @vladyiv |
| **Booking.App** — `Program.cs` | @vladyiv |
| **Booking.Tests** — модульные тесты (`TimeRange`, `Room`, `BookingRules`, `RecurrenceRule`, `Room.Matches`) | @vladyiv |
| **Booking.Tests / Scenarios** — сценарные тесты `TS-01…TS-16` | @vladyiv |
| **Инфраструктура** — `chore/skeleton`, `STORIES.md`, `ARCHITECTURE.md`, `README.md` | @vladyiv |
