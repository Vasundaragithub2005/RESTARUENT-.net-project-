using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using RestaurantBookingSystem.Services;

namespace RestaurantBookingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminService _adminService;
        private readonly CustomerService _customerService;
        private readonly TableService _tableService;
        private readonly ReservationService _reservationService;

        public AdminController(
            AdminService adminService,
            CustomerService customerService,
            TableService tableService,
            ReservationService reservationService)
        {
            _adminService = adminService;
            _customerService = customerService;
            _tableService = tableService;
            _reservationService = reservationService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(
            string username,
            string password)
        {
            var admin =
                _adminService.Login(
                username,
                password);

            if (admin != null)
            {
                HttpContext.Session.SetString(
                    "Admin",
                    admin.Username);

                return RedirectToAction(
                    "Dashboard");
            }

            ViewBag.Message =
                "Invalid Username or Password";

            return View();
        }

        public IActionResult Dashboard()
        {
            ViewBag.CustomerCount =
                _customerService.GetCustomers().Count;

            ViewBag.TableCount =
                _tableService.GetTables().Count;

            ViewBag.ReservationCount =
                _reservationService.GetReservations().Count;

            return View();
        }

        public IActionResult ManageCustomers()
        {
            var customers =
                _customerService.GetCustomers();

            return View(customers);
        }

        public IActionResult ManageTables()
        {
            var tables =
                _tableService.GetTables();

            return View(tables);
        }

        public IActionResult ManageReservations()
        {
            var reservations =
                _reservationService.GetReservations();

            return View(reservations);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Login");
        }
    }
}