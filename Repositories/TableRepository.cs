using RestaurantBookingSystem.Data;
using RestaurantBookingSystem.Models;

namespace RestaurantBookingSystem.Repositories
{
    public class TableRepository
    {
        private readonly ApplicationDbContext _context;

        public TableRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<RestaurantTable> GetAllTables()
        {
            return _context.RestaurantTables.ToList();
        }

        public RestaurantTable GetTableById(int id)
        {
            return _context.RestaurantTables
                .FirstOrDefault(t => t.TableId == id);
        }

        public void AddTable(RestaurantTable table)
        {
            _context.RestaurantTables.Add(table);
            _context.SaveChanges();
        }

        public void UpdateTable(RestaurantTable table)
        {
            _context.RestaurantTables.Update(table);
            _context.SaveChanges();
        }

        public void DeleteTable(int id)
        {
            var table = _context.RestaurantTables.Find(id);

            if (table != null)
            {
                _context.RestaurantTables.Remove(table);
                _context.SaveChanges();
            }
        }
    }
}