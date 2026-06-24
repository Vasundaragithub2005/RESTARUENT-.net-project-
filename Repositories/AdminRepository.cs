using System.Collections.Generic;
using System.Linq;
using RestaurantBookingSystem.Data;
using RestaurantBookingSystem.Models;

namespace RestaurantBookingSystem.Repositories
{
    public class AdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Admin Login
        public Admin Login(string username, string password)
        {
            return _context.Admins
                .FirstOrDefault(a =>
                    a.Username == username &&
                    a.Password == password);
        }

        // Get All Admins
        public List<Admin> GetAllAdmins()
        {
            return _context.Admins.ToList();
        }

        // Get Admin By Id
        public Admin GetAdminById(int id)
        {
            return _context.Admins
                .FirstOrDefault(a => a.AdminId == id);
        }

        // Add Admin
        public void AddAdmin(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
        }

        // Update Admin
        public void UpdateAdmin(Admin admin)
        {
            _context.Admins.Update(admin);
            _context.SaveChanges();
        }

        // Delete Admin
        public void DeleteAdmin(int id)
        {
            var admin = _context.Admins.Find(id);

            if (admin != null)
            {
                _context.Admins.Remove(admin);
                _context.SaveChanges();
            }
        }
    }
}