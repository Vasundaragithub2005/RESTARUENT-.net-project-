using RestaurantBookingSystem.Models;
using RestaurantBookingSystem.Repositories;

namespace RestaurantBookingSystem.Services
{
    public class AdminService
    {
        private readonly AdminRepository _adminRepository;

        public AdminService(AdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public Admin Login(string username, string password)
        {
            return _adminRepository.Login(username, password);
        }

        public List<Admin> GetAdmins()
        {
            return _adminRepository.GetAllAdmins();
        }

        public void AddAdmin(Admin admin)
        {
            _adminRepository.AddAdmin(admin);
        }
    }
}