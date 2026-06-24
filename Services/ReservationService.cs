using RestaurantBookingSystem.Models;
using RestaurantBookingSystem.Repositories;

namespace RestaurantBookingSystem.Services
{
    public class ReservationService
    {
        private readonly ReservationRepository _reservationRepository;

        public ReservationService(
            ReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        public List<Reservation> GetReservations()
        {
            return _reservationRepository.GetAllReservations();
        }

        public Reservation GetReservation(int id)
        {
            return _reservationRepository.GetReservationById(id);
        }

        public void BookTable(Reservation reservation)
        {
            reservation.Status = "Pending";

            _reservationRepository.AddReservation(reservation);
        }

        public void UpdateReservation(Reservation reservation)
        {
            _reservationRepository.UpdateReservation(reservation);
        }

        public void CancelReservation(int id)
        {
            _reservationRepository.DeleteReservation(id);
        }
    }
}