# EventBookingService — Сервис бронирования мероприятий (Спринт 1)

REST API для управления мероприятиями (создание, просмотр, обновление и удаление). На текущем этапе данные хранятся в оперативной памяти приложения (in-memory), а архитектура подготовлена к дальнейшему расширению и подключению базы данных в следующих спринтах.

## Стек и технологии
* **.NET / C#** (ASP.NET Core Minimal API)
* **FluentValidation** — валидация входящих моделей (проверка обязательных полей и корректности интервала дат `EndAt > StartAt`)
* **Problem Details (RFC 9457 / 7807)** — единый стандартизированный формат ответов об ошибках (`400 Bad Request`, `404 Not Found`)
* **Swagger / OpenAPI (Swashbuckle)** — интерактивная документация API

## Структура проекта
```text
EventBookingService/
├── Models/          # Доменные сущности (Event)
├── Dtos/            # Контракты запросов и ответов (CreateEventRequest, UpdateEventRequest, EventResponse)
├── Validators/      # Правила валидации DTO на базе FluentValidation
├── Services/        # Бизнес-логика и потокобезопасное хранилище в памяти (ConcurrentDictionary)
├── Endpoints/       # Маршруты Minimal API (MapEventEndpoints)
└── Program.cs       # Конфигурация DI, валидации, ProblemDetails и Swagger
```

## Инструкция по запуску

### 1. Требования
* Установленный [.NET SDK](https://microsoft.com ".NET SDK download") (версии 8.0 / 9.0 / 10.0 или выше)

### 2. Клонирование и сборка проекта
Откройте терминал (PowerShell, CMD или Bash) и выполните:

# 1. Клонируйте репозиторий
git clone <url-вашего-репозитория>

# 2. Перейдите в папку с проектом (где находится файл .csproj)
cd EventBookingService

# 3. Восстановите NuGet-пакеты и соберите приложение
dotnet restore
dotnet build

### 3. Настройка локального HTTPS-сертификата (при первом запуске)
Чтобы браузер и Swagger UI не блокировали запросы по защищённому соединению на `localhost`, добавьте сертификат разработчика в доверенные:
dotnet dev-certs https --trust

### 4. Запуск сервера
Запустите приложение из папки проекта:
dotnet run
}
```
