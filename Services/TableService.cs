using RestaurantBookingSystem.Models;
using RestaurantBookingSystem.Repositories;

namespace RestaurantBookingSystem.Services
{
    public class TableService
    {
        private readonly TableRepository _tableRepository;

        public TableService(TableRepository tableRepository)
        {
            _tableRepository = tableRepository;
        }

        public List<RestaurantTable> GetTables()
        {
            return _tableRepository.GetAllTables();
        }

        public RestaurantTable GetTable(int id)
        {
            return _tableRepository.GetTableById(id);
        }

        public void AddTable(RestaurantTable table)
        {
            _tableRepository.AddTable(table);
        }

        public void UpdateTable(RestaurantTable table)
        {
            _tableRepository.UpdateTable(table);
        }

        public void DeleteTable(int id)
        {
            _tableRepository.DeleteTable(id);
        }
    }
}