# EventManager API

Базовый REST API для управления мероприятиями на ASP.NET Core Web API.

## Стек

- C#
- .NET 8
- ASP.NET Core Web API
- Swagger
- In-memory storage через `List<Event>`

## Как запустить

```bash
dotnet restore
dotnet build
dotnet run
```

После запуска Swagger доступен по адресу:

```text
http://localhost:5000/swagger
```

или, если запускаете HTTPS-профиль:

```text
https://localhost:7000/swagger
```

## Endpoints

### GET /events

Получить список всех мероприятий.

### GET /events/{id}

Получить мероприятие по идентификатору.

Ответы:

- `200 OK`
- `404 Not Found`

### POST /events

Создать мероприятие.

Пример запроса:

```json
{
  "title": "Team meeting",
  "description": "Sprint planning",
  "startAt": "2026-06-10T10:00:00",
  "endAt": "2026-06-10T11:00:00"
}
```

Ответы:

- `201 Created`
- `400 Bad Request`

### PUT /events/{id}

Обновить мероприятие полностью.

Пример запроса:

```json
{
  "title": "Updated meeting",
  "description": "Updated description",
  "startAt": "2026-06-10T12:00:00",
  "endAt": "2026-06-10T13:00:00"
}
```

Ответы:

- `200 OK`
- `400 Bad Request`
- `404 Not Found`

### DELETE /events/{id}

Удалить мероприятие.

Ответы:

- `204 No Content`
- `404 Not Found`

## Валидация

Реализована валидация:

- `Title` обязателен;
- `StartAt` обязателен;
- `EndAt` обязателен;
- `EndAt` должен быть позже `StartAt`.

## Архитектура

Бизнес-логика вынесена в сервис:

- `IEventService`
- `EventService`

Сервис зарегистрирован в DI-контейнере как `Singleton`, так как данные хранятся в памяти приложения.
