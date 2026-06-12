using Microsoft.AspNetCore.Mvc;
using EventPlanning.DAL.Interfaces;
using EventPlanning.DAL.Models;
using EventPlanning.Web.Models;

namespace EventPlanning.Web.Controllers
{
    public class EventController : Controller
    {
        private readonly IRepository _repository;

        public EventController(IRepository repository)
        {
            _repository = repository;
        }

        // GET: Display all events with search
        public IActionResult GetEventList(string searchTerm)
        {
            try
            {
                var events = _repository.ViewAllEvents();

                // Search functionality
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    events = events.Where(e =>
                        e.Name.Contains(searchTerm,
                        StringComparison.OrdinalIgnoreCase) ||
                        e.Location.Contains(searchTerm,
                        StringComparison.OrdinalIgnoreCase) ||
                        e.Type.Contains(searchTerm,
                        StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    ViewBag.SearchTerm = searchTerm;
                }

                var modelList = events.Select(e => new EventModel
                {
                    EventId = e.EventId,
                    Name = e.Name,
                    Date = e.Date,
                    Location = e.Location,
                    Type = e.Type,
                    Budget = e.Budget
                }).ToList();

                return View(modelList);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading events: {ex.Message}";
                return View(new List<EventModel>());
            }
        }

        // GET: Show create form
        public IActionResult CreateEvent()
        {
            return View();
        }

        // POST: Save new event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEvent(EventModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var newEvent = new Event
                    {
                        Name = model.Name,
                        Date = model.Date,
                        Location = model.Location,
                        Type = model.Type,
                        Budget = model.Budget
                    };

                    bool result = _repository.CreateEvent(newEvent);

                    if (result)
                    {
                        TempData["Success"] = "Event created successfully!";
                        return RedirectToAction("GetEventList");
                    }

                    ViewBag.Error = "Failed to create event.";
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                return View(model);
            }
        }

        // GET: Show edit form
        public IActionResult EditEvent(int id)
        {
            try
            {
                var ev = _repository.ViewEventById(id);
                if (ev == null)
                    return RedirectToAction("GetEventList");

                var model = new EventModel
                {
                    EventId = ev.EventId,
                    Name = ev.Name,
                    Date = ev.Date,
                    Location = ev.Location,
                    Type = ev.Type,
                    Budget = ev.Budget
                };

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                return RedirectToAction("GetEventList");
            }
        }

        // POST: Update event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EventModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var updatedEvent = new Event
                    {
                        EventId = model.EventId,
                        Name = model.Name,
                        Date = model.Date,
                        Location = model.Location,
                        Type = model.Type,
                        Budget = model.Budget
                    };

                    bool result = _repository.UpdateEvent(updatedEvent);

                    if (result)
                    {
                        TempData["Success"] = "Event updated successfully!";
                        return RedirectToAction("GetEventList");
                    }

                    ViewBag.Error = "Failed to update event.";
                }
                return View("EditEvent", model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                return View("EditEvent", model);
            }
        }
    }
}