using EventBookingService.Dtos;

namespace EventBookingService.Services;

public interface IEventService
{
    IEnumerable<EventResponse> GetAll();
    EventResponse? GetById(Guid id);
    EventResponse Create(CreateEventRequest request);
    EventResponse? Update(Guid id, UpdateEventRequest request);
    bool Delete(Guid id);
}
