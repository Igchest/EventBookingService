# EventBookingService — Сервис бронирования мероприятий (Спринт 1)

REST API для управления мероприятиями (создание, просмотр, обновление и удаление). На текущем этапе данные хранятся в оперативной памяти приложения (in-memory), а архитектура подготовлена к дальнейшему расширению и подключению базы данных в следующих спринтах.

## Стек и технологии
* .NET / C# (ASP.NET Core Minimal API)
* Валидация через DataAnnotations и IValidatableObject.
* Problem Details (RFC 9457 / 7807) — единый стандартизированный формат ответов об ошибках (`400 Bad Request`, `404 Not Found`)
* Swagger / OpenAPI (Swashbuckle) — интерактивная документация API

## Структура проекта
```
EventBookingService/
├── Models/          # Доменные сущности (Event)
├── Dtos/            # Контракты запросов и ответов (EventRequest, EventResponse)
├── Services/        # Бизнес-логика и потокобезопасное хранилище в памяти (ConcurrentDictionary)
├── Endpoints/       # Маршруты Minimal API (MapEventEndpoints)
└── Program.cs       # Конфигурация DI, валидации, ProblemDetails и Swagger
```
## Инструкция по запуску

### 1. Требования
* Установленный [.NET SDK](https://microsoft.com ".NET SDK download") (версии 8.0 / 9.0 / 10.0 или выше)

### 2. Клонирование и сборка проекта
Откройте терминал (PowerShell, CMD или Bash) и выполните:

1. Клонируйте репозиторий
```bash
git clone <url-этого-репозитория>
```

2. Перейдите в папку с проектом (где находится файл .csproj)
```
cd EventBookingService/EventBookingService
```
3. Восстановите NuGet-пакеты и соберите приложение
```
dotnet restore
dotnet build
```

### 3. Настройка локального HTTPS-сертификата (при первом запуске)
Чтобы браузер и Swagger UI не блокировали запросы по защищённому соединению на `localhost`, добавьте сертификат разработчика в доверенные:
```
dotnet dev-certs https --trust
```

### 4. Запуск сервера
Запустите приложение из папки проекта:
```
dotnet run
```

### 5. Проверка работы через Swagger UI
После запуска сервера откройте в браузере интерактивную документацию Swagger UI:
* **HTTPS:** `https://localhost:7188/swagger` (или укажите HTTPS-порт, который отобразится в консоли при запуске `dotnet run`)

## Доступные эндпоинты API

| HTTP-метод | Маршрут | Описание | Коды ответов |
| :--- | :--- | :--- | :--- |
| `GET` | `/events` | Получить список всех мероприятий (отсортирован по дате начала) | `200 OK` |
| `GET` | `/events/{id}` | Получить мероприятие по его `Guid` | `200 OK`, `404 Not Found` |
| `POST` | `/events` | Создать новое мероприятие (возвращает ссылку в заголовке `Location`) | `201 Created`, `400 Bad Request` |
| `PUT` | `/events/{id}` | Полностью обновить существующее мероприятие | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/events/{id}` | Удалить мероприятие | `204 No Content`, `404 Not Found` |

### Пример тела запроса (`POST /events` и `PUT /events/{id}`)
```json
{
  "title": "C# Backend Meetup",
  "description": "Встреча .NET-разработчиков",
  "startAt": "2026-12-30T15:00:00Z",
  "endAt": "2026-12-30T19:00:00Z"
}
```