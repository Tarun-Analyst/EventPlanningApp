using Microsoft.EntityFrameworkCore;
using EventPlanning.DAL.DbContext;
using EventPlanning.DAL.Interfaces;
using EventPlanning.DAL.Models;

namespace EventPlanning.DAL.Repository
{
    public class EventRepository : IRepository
    {
        private readonly EventDbContext _db;

        public EventRepository(EventDbContext db)
        {
            _db = db;
        }

        public List<Event> ViewAllEvents()
        {
            try
            {
                return _db.Events.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching events: {ex.Message}");
                return new List<Event>();
            }
        }

        public Event ViewEventById(int id)
        {
            try
            {
                return _db.Events.FirstOrDefault(e => e.EventId == id)
                    ?? new Event();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching event: {ex.Message}");
                return new Event();
            }
        }

        public bool CreateEvent(Event events)
        {
            try
            {
                _db.Events.Add(events);
                _db.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                // This shows the REAL inner error
                Console.WriteLine($"INNER ERROR: {ex.InnerException?.Message}");
                Console.WriteLine($"FULL ERROR: {ex.ToString()}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GENERAL ERROR: {ex.ToString()}");
                return false;
            }
        }

        public bool UpdateEvent(Event events)
        {
            try
            {
                _db.Events.Update(events);
                _db.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"INNER ERROR: {ex.InnerException?.Message}");
                Console.WriteLine($"FULL ERROR: {ex.ToString()}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GENERAL ERROR: {ex.ToString()}");
                return false;
            }
        }
    }
}