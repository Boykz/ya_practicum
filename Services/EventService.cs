using EventManager.Api.Dtos;
using EventManager.Api.Models;

namespace EventManager.Api.Services;

public class EventService : IEventService
{
    private readonly List<Event> _events = new();

    public IReadOnlyCollection<Event> GetAll()
    {
        return _events;
    }

    public Event? GetById(Guid id)
    {
        return _events.FirstOrDefault(eventItem => eventItem.Id == id);
    }

    public Event Create(CreateEventRequest request)
    {
        var eventItem = new Event
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description,
            StartAt = request.StartAt,
            EndAt = request.EndAt
        };

        _events.Add(eventItem);

        return eventItem;
    }

    public Event? Update(Guid id, UpdateEventRequest request)
    {
        var eventItem = GetById(id);

        if (eventItem is null)
        {
            return null;
        }

        eventItem.Title = request.Title.Trim();
        eventItem.Description = request.Description;
        eventItem.StartAt = request.StartAt;
        eventItem.EndAt = request.EndAt;

        return eventItem;
    }

    public bool Delete(Guid id)
    {
        var eventItem = GetById(id);

        if (eventItem is null)
        {
            return false;
        }

        _events.Remove(eventItem);

        return true;
    }
}
