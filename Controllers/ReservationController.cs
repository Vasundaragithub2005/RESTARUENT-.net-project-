using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using RestaurantBookingSystem.Models;
using RestaurantBookingSystem.Services;

namespace RestaurantBookingSystem.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationService _reservationService;
        private readonly TableService _tableService;

        public ReservationController(
            ReservationService reservationService,
            TableService tableService)
        {
            _reservationService = reservationService;
            _tableService = tableService;
        }

        [HttpGet]
        public IActionResult BookTable()
        {
            ViewBag.Tables = _tableService.GetTables();

            return View();
        }

        [HttpPost]
        public IActionResult BookTable(Reservation reservation)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Customer");
            }

            reservation.CustomerId = customerId.Value;

            _reservationService.BookTable(reservation);

            return RedirectToAction(
                "MyReservations");
        }

        public IActionResult MyReservations()
        {
            var reservations =
                _reservationService.GetReservations();

            return View(reservations);
        }

        public IActionResult CancelReservation(int id)
        {
            _reservationService.CancelReservation(id);

            return RedirectToAction(
                "MyReservations");
        }
    }
}