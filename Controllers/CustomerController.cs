using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using RestaurantBookingSystem.Models;
using RestaurantBookingSystem.Services;

namespace RestaurantBookingSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _customerService.Register(customer);
                return RedirectToAction("Login");
            }

            return View(customer);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var customer = _customerService.Login(email, password);

            if (customer != null)
            {
                HttpContext.Session.SetInt32(
                    "CustomerId",
                    customer.CustomerId);

                HttpContext.Session.SetString(
                    "CustomerName",
                    customer.Name);

                return RedirectToAction(
                    "Index",
                    "Home");
            }

            ViewBag.Message = "Invalid Email or Password";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Login");
        }
    }
}