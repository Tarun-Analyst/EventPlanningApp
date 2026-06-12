using EventPlanning.DAL.Models;

namespace EventPlanning.DAL.Interfaces
{
    public interface IRepository
    {
        List<Event> ViewAllEvents();
        Event ViewEventById(int id);
        bool CreateEvent(Event events);
        bool UpdateEvent(Event events);
    }
}