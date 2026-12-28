using System.Collections.Concurrent;
using EventBookingService.Dtos;
using EventBookingService.Models;

namespace EventBookingService.Services;

public class EventService : IEventService
{
    private readonly ConcurrentDictionary<Guid, Event> _events = new();

    EventResponse IEventService.Create(CreateEventRequest request)
    {
        var newEvent = new Event
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            StartAt = request.StartAt!.Value,
            EndAt = request.EndAt!.Value
        };

        _events[newEvent.Id] = newEvent;

        return MapToResponse(newEvent);
    }

    bool IEventService.Delete(Guid id)
    {
        return _events.TryRemove(id, out _);
    }

    IEnumerable<EventResponse> IEventService.GetAll()
    {
        return _events.Values
            .OrderBy(e => e.StartAt)
            .Select(MapToResponse);
    }

    EventResponse? IEventService.GetById(Guid id)
    {
        return _events.TryGetValue(id, out var ev)
            ? MapToResponse(ev) 
            : null;
    }

    EventResponse? IEventService.Update(Guid id, UpdateEventRequest request)
    {
        if (!_events.TryGetValue(id, out var existingEvent))
        {
            return null;
        }

        var updatedEvent = new Event
        {
            Id = id,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            StartAt = request.StartAt!.Value,
            EndAt = request.EndAt!.Value
        };

        _events.TryUpdate(id, updatedEvent, existingEvent);

        return MapToResponse(updatedEvent);

    }
    private static EventResponse MapToResponse(Event ev)
    {
        return new EventResponse(
            ev.Id,
            ev.Title,
            ev.Description,
            ev.StartAt,
            ev.EndAt);
    }
}

