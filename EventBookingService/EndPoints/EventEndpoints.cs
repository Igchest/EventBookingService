using System.ComponentModel.DataAnnotations;
using EventBookingService.Dtos;
using EventBookingService.Services;

namespace EventBookingService.Endpoints;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/events")
            .WithTags("Events");

        group.MapGet("/", (IEventService eventService) =>
        {
            var events = eventService.GetAll();
            return Results.Ok(events);
        });

        group.MapGet("/{id:guid}", (Guid id, IEventService eventService) =>
        {
            var ev = eventService.GetById(id);
            return ev is not null
                ? Results.Ok(ev)
                : Results.Problem(
                    title: "Мероприятие не найдено",
                    detail: $"Мероприятие с идентификатором '{id}' не существует.",
                    statusCode: StatusCodes.Status404NotFound);
        })
        .WithName("GetEventById");

        group.MapPost("/", (CreateEventRequest request, IEventService eventService) =>
        {
            var validationErrors = ValidateRequest(request);
            if (validationErrors is not null)
            {
                return Results.ValidationProblem(validationErrors);
            }

            var createdEvent = eventService.Create(request);

            return Results.CreatedAtRoute(
                routeName: "GetEventById",
                routeValues: new { id = createdEvent.Id },
                value: createdEvent);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateEventRequest request, IEventService eventService) =>
        {
            var validationErrors = ValidateRequest(request);
            if (validationErrors is not null)
            {
                return Results.ValidationProblem(validationErrors);
            }

            var updatedEvent = eventService.Update(id, request);
            return updatedEvent is not null
                ? Results.Ok(updatedEvent)
                : Results.Problem(
                    title: "Мероприятие не найдено",
                    detail: $"Мероприятие с идентификатором '{id}' не существует.",
                    statusCode: StatusCodes.Status404NotFound);
        });

        group.MapDelete("/{id:guid}", (Guid id, IEventService eventService) =>
        {
            var isDeleted = eventService.Delete(id);
            return isDeleted
                ? Results.NoContent()
                : Results.Problem(
                    title: "Мероприятие не найдено",
                    detail: $"Мероприятие с идентификатором '{id}' не существует.",
                    statusCode: StatusCodes.Status404NotFound);
        });
    }



    private static Dictionary<string, string[]>? ValidateRequest<T>(T request) where T : notnull
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);

        if (Validator.TryValidateObject(request, context, results, validateAllProperties: true))
        {
            return null;
        }
        //Проверяем, указано ли, в каком именно поле ошибка. Если список полей не пустой берём его иначе подставляем "".
        //Создаём временный анонимный объект со свойствами: Member, Error.Если ErrorMessage null заменяем на "Ошибка валидации"
        //Склеивает все вложенные списки в SelectMany. Далее группируем и собираем всё.
        return results
            .SelectMany(r => (r.MemberNames.Any() ? r.MemberNames : [string.Empty])
                .Select(member => new { Member = member, Error = r.ErrorMessage ?? "Ошибка валидации" }))
            .GroupBy(x => x.Member)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.Error).ToArray());
    }
}


