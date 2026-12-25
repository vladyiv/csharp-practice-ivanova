# Booking — сервис бронирования переговорных
## Иванова Влада, группа 3П3. Учебный проект

## О проекте

Консольное приложение для бронирования переговорных комнат с проверкой правил, листом ожидания, подбором комнаты по требованиям и отчётом о загрузке за указаный период. Создано для людей, проводящих переговоры, сессии и встречи, для удобства бронирования помещения.

## Что умеет приложение

- **Бронирование** комнаты на временной интервал с проверкой:
  - валидности интервала,
  - пересечений с существующими активными бронями,
  - рабочих часов и максимальной длительности брони,
  - запрета брони в прошлом.
- **Отмена** брони владельцем; при отмене слот уходит **первой подходящей** заявке из листа ожидания.
- **Завершение** брони владельцем (`Completed`).
- **Лист ожидания**: очередь заявок с требованиями (вместимость/оборудование); при освобождении комнаты слот переходит первой подходящей заявке.
- **Подбор комнаты** по требованиям: вместимость, оборудование.
- **Отчёт о загрузке**: занятые/доступные/общие часы по комнате за период.

## Стек технологий 
- Язык: C# (.NET 11)
- Интерфейс: Консоль
- Тестирование: xUnit
- Инструменты: Git, Visual Studio

## Запуск
1. Клонировать репозиторий

```bash
git clone https://github.com/vladyiv/csharp-practice-ivanova
```
2. Перейти папку в терминале / Visual Studio

3. Запустить проект

В терминале
```bash
dotnet run --project src/Booking.App/Booking.App.csproj
```

В Visual Studio: по кнопке "Запуск" (ctrl + f5)

## Архитектура

`src/Booking.Core` — бизнес-логика:

`Domain/` — TimeRange, Room, Equipment, RoomRequirements, RoomBooking, BookingStatus, BookingResult, WaitlistEntry, UtilizationReport

`Services/` — IBookingService/BookingService, IWaitlist/Waitlist, IRoomSelector/RoomSelector, IReportService/ReportService

`Storage/` — IRoomRepository/InMemoryRoomRepository

`Rules/` — BookingRules

`src/Booking.App` — консольный интерфейс

`tests/Booking.Tests` — xUnit-тесты (модульные + сценарные).

Подробнее — в [ARCHITECTURE.md](docs/ARCHITECTURE.MD)

## Тесты

#### Запуск

Все тесты:

```bash
dotnet test
```

Тесты определённой истории:
```bash
dotnet test --filter "UserStory=[нужная US]"
```

#### Цель: покрытие не менее 70% кода. Результат:

<img width="611" height="844" alt="Снимок экрана 2026-12-25 в 07 39 23" src="https://github.com/user-attachments/assets/b9f4743c-7136-4a2b-a9e8-dd1f4ef633ce" />
<img width="712" height="780" alt="Снимок экрана 2026-12-25 в 07 39 33" src="https://github.com/user-attachments/assets/1760722d-54ed-44fa-8cd3-f1bc82dc2b03" />

---

## User Stories

### Демонстрация основных сценариев:

#### Валидация TimeRange (US-01, US-02)

<img width="703" height="604" alt="Снимок экрана 2026-12-25 в 09 07 26" src="https://github.com/user-attachments/assets/f18b748f-f4a7-45bf-a8ff-c058d19b1383" />
<img width="798" height="1256" alt="Снимок экрана 2026-12-25 в 09 09 10" src="https://github.com/user-attachments/assets/16c01089-309f-4b8b-8909-e6173263d055" />
<img width="759" height="1274" alt="Снимок экрана 2026-12-25 в 09 11 06" src="https://github.com/user-attachments/assets/1b737e0d-22d1-4003-b177-a0f178b20c4d" />

#### Рабочие часы и длительность (US-05)
<img width="717" height="286" alt="Снимок экрана 2026-12-25 в 09 12 20" src="https://github.com/user-attachments/assets/7ccf0e9a-2eb5-41e3-9401-327fb457643b" />
<img width="706" height="279" alt="Снимок экрана 2026-12-25 в 09 13 31" src="https://github.com/user-attachments/assets/2b344091-9804-4e08-abe0-dbadbe0c63b6" />

#### Прошлое (US-11)
<img width="750" height="294" alt="Снимок экрана 2026-12-25 в 09 15 27" src="https://github.com/user-attachments/assets/944f270a-a71b-4a07-84f9-4791561f073c" />

#### Конфликт → лист ожидания → отмена с передачей слота (US-06, US-07)
<img width="701" height="296" alt="Снимок экрана 2026-12-25 в 09 18 17" src="https://github.com/user-attachments/assets/9f407716-2e09-4e9c-8021-009d64e7e2d3" />
<img width="771" height="451" alt="Снимок экрана 2026-12-25 в 09 22 16" src="https://github.com/user-attachments/assets/96e3b0ae-bba7-4551-a8e7-64963642493c" />
<img width="689" height="905" alt="Снимок экрана 2026-12-25 в 09 22 59" src="https://github.com/user-attachments/assets/e27a7bad-47a6-4786-8427-c4b77e75387e" />

#### Подбор комнаты по требованиям (US-08)
<img width="645" height="628" alt="Снимок экрана 2026-12-25 в 09 25 12" src="https://github.com/user-attachments/assets/b340b352-073a-44ca-961e-746271906659" />
<img width="782" height="626" alt="Снимок экрана 2026-12-25 в 09 26 48" src="https://github.com/user-attachments/assets/41b93801-2aa3-4b6a-be69-6ff307d9e089" />

#### Отчёт о загрузке (US-10)
<img width="957" height="1012" alt="Снимок экрана 2026-12-25 в 09 32 13" src="https://github.com/user-attachments/assets/e2189dbe-855f-4115-a8f9-e0f5106400c6" />

#### Завершение брони (US-04.2, ручное)
<img width="924" height="1243" alt="Снимок экрана 2026-12-25 в 09 33 18" src="https://github.com/user-attachments/assets/80aa34d3-33c0-40f3-bdeb-c3229c9d77f9" />

Подробнее — в [STORIES.md](docs/STORIES.MD)

## Команда и роли
| Участник | Зона ответственности |
|---|---|
| @vladyiv | Планирование |
| @vladyiv | Документация |
| @vladyiv | Код |
| @vladyiv | Презентация |

---

## Как я использовала ИИ
ИИ был со мной на протяжении всей работы и помогал выполнять монотонную работу по типу построения диаграмм и таблиц. Также он помогал со структурой, подсказывал, как можно сократить количество веток и интерфейсов, исправить ошибки и предупреждения. Куски кода, написанные ИИ, я изучала и могу объяснить.
