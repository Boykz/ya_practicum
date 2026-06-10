using EventManager.Api.Dtos;
using EventManager.Api.Models;

namespace EventManager.Api.Services;

public interface IEventService
{
    IReadOnlyCollection<Event> GetAll();

    Event? GetById(Guid id);

    Event Create(CreateEventRequest request);

    Event? Update(Guid id, UpdateEventRequest request);

    bool Delete(Guid id);
}
