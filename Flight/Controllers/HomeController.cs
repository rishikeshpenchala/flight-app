using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightApp.Models;

namespace FlightApp.Controllers
{
    public class HomeController : Controller
    {
        private FlightContext context { get; }

        public HomeController(FlightContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var flights = context.Flights
                .Include(f => f.FromCity)
                .Include(f => f.ToCity)
                .OrderBy(f => f.Date)
                .ToList();

            return View(flights);
        }
    }
}