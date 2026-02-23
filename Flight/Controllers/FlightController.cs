using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FlightApp.Models;

// ✅ Alias to avoid conflict: namespace "Flight" vs model class "Flight"
using FlightEntity = FlightApp.Models.Flight;

namespace FlightApp.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext context;

        public FlightController(FlightContext ctx) => context = ctx;

        private void LoadCities(string? fromId = null, string? toId = null)
        {
            var cities = context.Cities.OrderBy(c => c.Name).ToList();
            ViewBag.FromList = new SelectList(cities, "CityId", "Name", fromId);
            ViewBag.ToList = new SelectList(cities, "CityId", "Name", toId);
        }

        // LIST (Grid)
        public IActionResult Index()
        {
            var flights = context.Flights
                .Include(f => f.FromCity)
                .Include(f => f.ToCity)
                .OrderBy(f => f.Date)
                .ToList();

            return View(flights);
        }

        // ADD (GET)
        [HttpGet]
        public IActionResult Add()
        {
            LoadCities();
            ViewBag.Mode = "Add";
            return View("AddEdit", new FlightEntity());
        }

        // ADD (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(FlightEntity flight)
        {
            // FlightNumber uniqueness (helpful)
            if (context.Flights.Any(f => f.FlightNumber == flight.FlightNumber))
            {
                ModelState.AddModelError(nameof(FlightEntity.FlightNumber), "Flight number already exists.");
            }

            if (!ModelState.IsValid)
            {
                LoadCities(flight.FromCityId, flight.ToCityId);
                ViewBag.Mode = "Add";
                return View("AddEdit", flight);
            }

            context.Flights.Add(flight);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // EDIT (GET)
        [HttpGet]
        public IActionResult Edit(int id, string? slug)
        {
            var flight = context.Flights.FirstOrDefault(f => f.FlightId == id);
            if (flight == null) return NotFound();

            LoadCities(flight.FromCityId, flight.ToCityId);
            ViewBag.Mode = "Edit";
            return View("AddEdit", flight);
        }

        // EDIT (POST) - FlightNumber must NOT change
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FlightEntity posted)
        {
            var flight = context.Flights.FirstOrDefault(f => f.FlightId == posted.FlightId);
            if (flight == null) return NotFound();

            // ✅ keep original FlightNumber (not editable)
            posted.FlightNumber = flight.FlightNumber;

            if (!ModelState.IsValid)
            {
                LoadCities(posted.FromCityId, posted.ToCityId);
                ViewBag.Mode = "Edit";
                return View("AddEdit", posted);
            }

            flight.FromCityId = posted.FromCityId;
            flight.ToCityId = posted.ToCityId;
            flight.Date = posted.Date;
            flight.Price = posted.Price;

            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE CONFIRM (GET)
        [HttpGet]
        public IActionResult Delete(int id, string? slug)
        {
            var flight = context.Flights
                .Include(f => f.FromCity)
                .Include(f => f.ToCity)
                .FirstOrDefault(f => f.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }

        // DELETE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int flightId)
        {
            var flight = context.Flights.FirstOrDefault(f => f.FlightId == flightId);
            if (flight == null) return NotFound();

            context.Flights.Remove(flight);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}