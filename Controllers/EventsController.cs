using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using EventPlannerWebApplication.Models;
using EventPlannerWebApplication.Data;

namespace EventPlannerWebApplication.Controllers
{
    public class EventsController : Controller
    {
        private readonly SampleData _data;

        public EventsController()
        {
            _data = new SampleData();
        }

        public IActionResult AllEvents()
        {
            return View(_data.Events);
        }

        public IActionResult UpcomingEvents()
        {
            var upcomingEvents = _data.Events
                .Where(e => e.Date > DateTime.Today)
                .ToList();

            return View(upcomingEvents);
        }
    }
}
