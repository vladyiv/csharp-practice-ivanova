# Архитектура: Сервис бронирования переговорных

## 1. Обзор

Приложение «Сервис бронирования переговорных» позволяет арендовывать комнаты с необходимой вместительностью и оборудованием на определённое время. Предусмотрены разные сценарии: успешная бронь, отмена брони, конфликт с существующей бронью, отправление заявки в очередь или нарушение правил бронирования. Приложение работает с разовыми операциями бронирования и отмены, серией броней, очередью и отчётами.

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `Booling.Core` | classlib | Бизнес-логика: модели, правила, сервисы, интерфейсы | — |
| `Booking.App` | console  | Ввод-вывод, меню, вызов сервисов Core | `Core` |
| `Booking.Tests` | xUnit | Модульные и сценарные тесты | `Core` |

**Правило зависимостей:** `Core` ни от чего не зависит и не использует `Console`, UI и сеть. `App` и `Tests` зависят от `Core`, а не друг от друга.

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
        Domain["Domain: TimeRange, Room, Booking, WaitlistEntry"]
        Ports["Интерфейсы: IRoomRepository"]
        Storage["Storage: InMemoryRoomRepository"]
    end

    Tests["Booking.Tests"] --> Service
    Menu --> Service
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

    class BookingStatus {
        <<enum>>
        +Active
        +Cancelled
        +Completed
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

    class Room {
        +string Name
        +int Capacity
        +Equipment Equipment
        +Matches(int capacity, Equipment eq) bool
    }

    class Booking {
        +int Id
        +string RoomName
        +TimeRange Range
        +string User
        +BookingStatus Status
        +TryCancel() bool
    }

    class WaitlistEntry {
        <<record>>
        +string RoomName
        +TimeRange Range
        +int Capacity
        +Equipment Equipment
        +string User
    }

    class IRoomRepository {
        <<interface>>
        +Add(Room room)
        +Get(string name) Room?
        +All() IReadOnlyList~Room~
    }

    class InMemoryRoomRepository {
        +Add(Room room)
        +Get(string name) Room?
        +All() IReadOnlyList~Room~
    }

    class BookingService {
        -IRoomRepository rooms
        -List~Booking~ bookings
        -Queue~WaitlistEntry~ waitlist
        -TimeProvider clock
        +Create(string roomName, TimeRange range, string user) BookingResult
        +Cancel(int bookingId) bool
        +GetUtilization(string roomName, DateOnly from, DateOnly to) (int occupied, int available)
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

    class ConsoleMenu {
        +Run()
    }

    IRoomRepository <|.. InMemoryRoomRepository
    ConsoleMenu --> BookingService : вызывает
    BookingService --> IRoomRepository : хранит комнаты
    BookingService --> Booking : создаёт
    BookingService --> WaitlistEntry : очередь
    BookingService --> BookingRules : проверяет
    BookingService --> BookingResult : возвращает
    BookingService --> TimeProvider : время
    RecurrenceRule --> TimeRange : разворачивает
```

## 5. Ключевой сценарий

<!-- Диаграмма последовательности для самой важной истории. Покажите и «счастливый путь», и ошибку. -->

```mermaid
sequenceDiagram
    actor U as Клиент
    participant M as ConsoleMenu
    participant S as BookingService
    participant Repo as IRoomRepository
    participant WL as Waitlist (Queue)
    U->>M: «Забронировать комнату»
    M->>S: Create(roomName, range, user)
    S->>Repo: Get(roomName)
    Repo-->>S: Room
    S->>S: BookingRules.WithinWorkingHours(range)
    S->>S: BookingRules.WithinMaxDuration(range, 4h)
    S->>S: BookingRules.NotInPast(range, clock)
    alt правила нарушены
        S-->>M: BookingResult.OutsideWorkingHours / ExceedsMaxDuration / InPast
        M-->>U: «Нарушены правила брони»
    else правила ок
        S->>S: проверка пересечений с bookings (Overlaps)
        alt конфликт
            S->>WL: Enqueue(WaitlistEntry)
            S-->>M: BookingResult.Conflict
            M-->>U: «Комната занята, вы в очереди»
        else свободно
            S->>S: создаёт Booking (Status = Active)
            S-->>M: BookingResult.Success
            M-->>U: «Бронь создана»
        end
    end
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
| Лист ожидания | `Queue<WaitlistEntry>` | FIFO: первым пришёл — первым получил слот | O(1) |
| Выдача слота из очереди | `while (queue.Count > 0) { WaitlistEntry e = queue.Dequeue(); if (e.IsSuitable(room)) return e; }` | Пропуск неподходящих заявок в порядке очереди | O(n) |
| Подбор комнаты | `rooms.FirstOrDefault(r => r.Matches(capacity, eq))` | Линейный поиск по комнатам | O(n) |
| Развёртка серии | `yield return` | Не выдаёт бесконечную серию, экономит память | O(n)|
| Исключения серии | `HashSet<DateOnly>`; `if (excluded.Contains(date)){...}` | Быстро и просто| O(1) |
| Отчёт о загрузке | Подсчёт по `List<Booking>` за период | Простой проход | O(n) |

## 8. Паттерны и принципы

| Паттерн | Где | Зачем |
|---|---|---|
| Repository | `ILoanRepository` | Подменить хранилище в тестах реализацией в памяти |
| Strategy | <`IFinePolicy`> | <Разные правила расчёта штрафа без `if` по типу> |
| Observer (`event`) | <`LoanService.LoanIssued`> | <UI узнаёт о событиях, а Core не зависит от UI> |
| | | |

## 9. Ошибки и валидация

<!-- Какие собственные исключения есть, где проверяются входные данные, как App показывает ошибки. -->

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| <Превышен лимит> | `<LoanLimitExceededException>` | <«Лимит — 3 книги»> |
| | | |

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Время | `TimeProvider` | `FakeTimeProvider` |
| Случайность | <`Random` с seed через конструктор> | <фиксированный seed> |
| Файлы | <`ILoanRepository`> | <`InMemoryLoanRepository`> |

**Что и как тестируем:** модульные тесты — правила и расчёты в <...>; сценарные тесты — Test Stories на уровне сервисов (`tests/<Project>.Tests/Scenarios/`).

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | <Храним состояние в JSON> | <SQLite, CSV> | <Без внешних зависимостей, легко читать глазами> |
| 2 | | | |
