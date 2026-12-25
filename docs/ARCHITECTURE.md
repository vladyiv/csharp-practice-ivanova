# Архитектура: Сервис бронирования переговорных

## 1. Обзор

Приложение «Сервис бронирования переговорных» позволяет арендовывать комнаты с необходимой вместительностью и оборудованием на определённое время через консольное меню. Предусмотрены разные сценарии: успешная бронь, отмена брони, конфликт с существующей бронью, отправление заявки в очередь или нарушение правил бронирования. Приложение работает с разовыми операциями бронирования и отмены, серией броней, очередью и отчётами. Соблюдается правило зависимостей: `Core` ни от чего не зависит и не использует `Console`, UI и сеть. `App` и `Tests` зависят от `Core`, а не друг от друга.


## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `Booking.Core` | classlib | Бизнес-логика: модели, правила, сервисы, интерфейсы | — |
| `Booking.App` | console  | Ввод-вывод, меню, вызов сервисов Core | `Core` |
| `Booking.Tests` | xUnit | Модульные и сценарные тесты | `Core` |

`src/Booking.Core` — бизнес-логика:

`Domain/` — TimeRange, Room, Equipment, RoomRequirements, RoomBooking, BookingStatus, BookingResult, WaitlistEntry, UtilizationReport

`Services/` — IBookingService/BookingService, IWaitlist/Waitlist, IRoomSelector/RoomSelector, IReportService/ReportService

`Storage/` — IRoomRepository/InMemoryRoomRepository

`Rules/` — BookingRules

`src/Booking.App` — консольный интерфейс

`tests/Booking.Tests` — xUnit-тесты (модульные + сценарные).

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
        +VideoConference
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
        +Active        +Cancelled
        +Completed
    }

    class RoomBooking {
        +string Id
        +string RoomName
        +TimeRange Range
        +string User
        +BookingStatus Status
        +TryCancel() bool
        +TryComplete() bool
    }

    class WaitlistEntry {
        +string Id
        +string RoomName
        +TimeRange Range
        +int RequiredCapacity
        +Equipment RequiredEquipment
        +string User
        +IsSuitable(Room room) bool
    }

    class UtilizationReport {
        <<record>>
        +int OccupiedHours
        +int AvailableHours
        +int TotalHours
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

    class IBookingService {
        <<interface>>
        +Create(string roomName, TimeRange range, string user) BookingResult
        +CreateByRequirements(RoomRequirements req, TimeRange range, string user) BookingResult
        +Cancel(string bookingId, string username) bool
        +Complete(string bookingId, string username) bool
        +AllBookings() IReadOnlyList~RoomBooking~
    }

    class IRoomRepository {
        <<interface>>
        +Add(Room room)
        +Get(string name) Room?
        +All() IReadOnlyList~Room~
    }

    class IWaitlist {
        <<interface>>
        +Enqueue(string roomName, TimeRange range, int requiredCapacity, Equipment requiredEquipment, string user) WaitlistEntry
        +TryAssignSlot(Room room, TimeRange range) WaitlistEntry?
        +All() IReadOnlyList~WaitlistEntry~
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
        -List~RoomBooking~ bookings
        -int nextBookingId
        +Create(...) BookingResult
        +CreateByRequirements(...) BookingResult
        +Cancel(string bookingId, string username) bool
        +Complete(string bookingId, string username) bool
        +AllBookings() IReadOnlyList~RoomBooking~
    }

    class Waitlist {
        -List~WaitlistEntry~ entries
        -int nextEntryId
        +Enqueue(...) WaitlistEntry
        +TryAssignSlot(...) WaitlistEntry?
        +All() IReadOnlyList~WaitlistEntry~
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
        +Add(Room room)
        +Get(string name) Room?
        +All() IReadOnlyList~Room~
    }

    class BookingRules {
        <<static>>
        +WithinWorkingHours(TimeRange r) bool
        +WithinMaxDuration(TimeRange r) bool
        +NotInPast(TimeRange r, DateTimeOffset now) bool
    }

    class ConsoleMenu {
        -IBookingService bookings
        -IWaitlist waitlist
        -IRoomRepository rooms
        -IReportService reports
        +Run()
    }

    IBookingService <|.. BookingService
    IRoomRepository <|.. InMemoryRoomRepository
    IWaitlist <|.. Waitlist
    IRoomSelector <|.. RoomSelector
    IReportService <|.. ReportService

    ConsoleMenu --> IBookingService
    ConsoleMenu --> IWaitlist
    ConsoleMenu --> IRoomRepository
    ConsoleMenu --> IReportService

    BookingService --> IRoomRepository
    BookingService --> IWaitlist
    BookingService --> IRoomSelector
    BookingService --> BookingRules
    BookingService --> BookingResult
    BookingService --> TimeProvider
    BookingService --> RoomBooking

    Waitlist --> WaitlistEntry
    RoomSelector --> RoomRequirements
    RoomSelector --> IRoomRepository
    ReportService --> UtilizationReport
    ReportService --> IBookingService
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
    Active --> Completed: Complete (TryComplete)
    Cancelled --> [*]
    Completed --> [*]
```

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| Хранение комнат | `List<Room>` в `InMemoryRoomRepository` | Мало комнат, поиск по имени линейный | O(n) |
| Хранение броней | `List<RoomBooking>` в `BookingService` | Мало броней, проверка пересечений линейная | O(n) |
| Поиск комнаты по имени | `List<Room>.FirstOrDefault(r => r.Name == name)` | Просто, без лишних структур | O(n) |
| Проверка пересечений | `foreach` по `_bookings`: `RoomName`, `Status == Active`, `Range.Overlaps` | Линейный проход по активным броням | O(n) |
| Лист ожидания | `List<WaitlistEntry>` в `Waitlist` | Нужен пропуск неподходящих + удаление конкретной заявки (FIFO по порядку) | O(n) |
| Выдача слота | `foreach` по `_entries`: `IsSuitable(room)` + `Range == range` → `Remove` | Пропуск неподходящих, выдача первой подходящей | O(n) |
| Подбор комнаты | `RoomSelector.Select` + `Room.Matches` | Линейный поиск по комнатам | O(n) |
| Отмена / завершение | `TryCancel` / `TryComplete` + поиск по `Id` | Проверка владельца, переход статуса | O(n) |
| Генерация id | `_nextBookingId++` (`B-N`), `_nextEntryId++` (`E-N`) | Счётчик экземпляра, детерминированно в тестах | O(1) |
| Отчёт о загрузке | Подсчёт по `AllBookings()` в `ReportService` | Простой проход | O(n) |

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
| Время | `TimeProvider` | `FakeTimeProvider` (фиксированная дата, например 2026-12-01) |
| Генерация id | Счётчик с префиксом (`B-1`, `B-2` / `E-1`, `E-2`) | Явные id в тестовых данных; счётчик сбрасывается на новом экземпляре сервиса/очереди |
| Хранение комнат | `IRoomRepository` | `InMemoryRoomRepository` с заранее заданными комнатами |
| Лист ожидания | `IWaitlist` | `Waitlist` в памяти (внешних зависимостей нет) |
| Подбор комнаты | `IRoomSelector` | `RoomSelector` над тестовым репозиторием |
| Отчёт | `IReportService` | `ReportService` над `BookingService` в памяти |

**Что и как тестирую:** модульные тесты — правила и расчёты в `TimeRange` (валидация, `Overlaps`), `Room.Matches`, `BookingRules`, `WaitlistEntry.IsSuitable`, `RoomSelector.Select`, `RoomBooking.TryCancel`/`TryComplete`; сценарные тесты — Test Stories на уровне сервисов (`tests/Booking.Tests/Scenarios/`): `BookingTests`, `CancellationTests`, `WaitlistTests`, `RoomSelectionTests`, `ReportTests`.

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | Хранение комнат в памяти (`InMemoryRoomRepository` со `List<Room>`) | JSON-файл, SQLite, CSV | Нет внешних зависимостей + тесты изолированы и быстрые |
| 2 | Хранение броней в `List<RoomBooking>` внутри `BookingService` | Отдельный репозиторий броней (`IBookingRepository`) | Броней мало, отдельный репозиторий и класс тут необязательны |
| 3 | Результат бронирования — enum `BookingResult` вместо исключений | `BookingConflictException`, `BookingRuleViolationException` | Это нормальный исход, а не авария — `try/catch` не нужен |
| 4 | Валидация `TimeRange` и `Room` в конструкторе (`ArgumentException`) | Валидация в сервисе перед созданием | Некорректный `TimeRange` или комната без названия просто не могут существовать, поэтому они отсекаются сразу |
| 5 | Лист ожидания — `List<WaitlistEntry>` (FIFO по порядку), пропуск неподходящих при выдаче слота | `Queue<WaitlistEntry>`, приоритетная очередь | `Queue` не позволяет пропустить неподходящую заявку, не потеряв её, и удалить конкретную. `List` + `IsSuitable` справляется; приоритеты — усложнение |
| 6 | Идемпотентность отмены/завершения — `bool` (`Cancel` / `TryCancel`, `Complete` / `TryComplete`) | Исключения при повторной отмене | Повторная отмена и несуществующий id — ожидаемые ситуации, для них не требуется исключений |
| 7 | Время через `TimeProvider` | `DateTime.Now` / `DateTimeOffset.UtcNow` | Тесты с бронью в прошлом (`InPast`) требуют фиксированной даты |
| 8 | Подбор комнаты — `IRoomSelector` + `Room.Matches` | Сортировка по вместимости | Берётся первая подходящая комната (US-08), сортировка не нужна |
| 9 | Оборудование — флаги `enum Equipment` | `HashSet<string>` / `List<string>` | Комната имеет фиксированный набор характеристик; флаги дают компактную проверку `(Equipment & required) == required` |
| 10 | Статус `Completed` — ручное завершение владельцем (`Complete` / `TryComplete`) | Автоматический переход по времени (`CompleteExpired` + `TimeProvider`) | Для демо достаточно ручного; автоматика требует фонового/периодического обновления статусов — усложнение |
| 11 | Серии (`US-09`) и перенос выходных (`US-12`) не реализованы | `RecurrenceRule` (`yield return`, `HashSet<DateOnly>`, `RolloverIfWeekend`) | Сокращение объёма: ядро (бронь, конфликты, очередь, подбор, отчёт) важнее; серии — в бэклоге |
| 12 | Хранение заявок в `List<WaitlistEntry>` + счётчик `_nextEntryId` | `Queue<WaitlistEntry>` | Нужен `All()` для показа и удаление конкретной заявки при выдаче |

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
