using RestaurantBookingSystem.Models;
using RestaurantBookingSystem.Repositories;

namespace RestaurantBookingSystem.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;

        public CustomerService(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public List<Customer> GetCustomers()
        {
            return _customerRepository.GetAllCustomers();
        }

        public Customer GetCustomer(int id)
        {
            return _customerRepository.GetCustomerById(id);
        }

        public void Register(Customer customer)
        {
            _customerRepository.AddCustomer(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            _customerRepository.UpdateCustomer(customer);
        }

        public void DeleteCustomer(int id)
        {
            _customerRepository.DeleteCustomer(id);
        }

        public Customer Login(string email, string password)
        {
            return _customerRepository.Login(email, password);
        }
    }
}