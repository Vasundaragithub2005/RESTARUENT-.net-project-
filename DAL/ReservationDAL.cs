using System.Data;
using MySql.Data.MySqlClient;
using RestaurantBookingSystem.Models;

namespace RestaurantBookingSystem.DAL
{
    public class ReservationDAL
    {
        private readonly string connectionString =
            "server=localhost;database=RestaurantBookingDB;user=root;password=yourpassword;";

        // Insert Reservation
        public void InsertReservation(Reservation reservation)
        {
            using (MySqlConnection con =
                new MySqlConnection(connectionString))
            {
                string query = @"INSERT INTO Reservations
                                (CustomerId,
                                 TableId,
                                 ReservationDate,
                                 ReservationTime,
                                 NumberOfGuests,
                                 Status)
                                 VALUES
                                (@CustomerId,
                                 @TableId,
                                 @ReservationDate,
                                 @ReservationTime,
                                 @NumberOfGuests,
                                 @Status)";

                MySqlCommand cmd =
                    new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    reservation.CustomerId);

                cmd.Parameters.AddWithValue(
                    "@TableId",
                    reservation.TableId);

                cmd.Parameters.AddWithValue(
                    "@ReservationDate",
                    reservation.ReservationDate);

                cmd.Parameters.AddWithValue(
                    "@ReservationTime",
                    reservation.ReservationTime);

                cmd.Parameters.AddWithValue(
                    "@NumberOfGuests",
                    reservation.NumberOfGuests);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    reservation.Status);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Get All Reservations
        public DataTable GetReservations()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection con =
                new MySqlConnection(connectionString))
            {
                string query =
                    "SELECT * FROM Reservations";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(query, con);

                da.Fill(dt);
            }

            return dt;
        }

        // Get Reservation By Id
        public DataTable GetReservationById(int id)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection con =
                new MySqlConnection(connectionString))
            {
                string query =
                    "SELECT * FROM Reservations WHERE ReservationId=@Id";

                MySqlCommand cmd =
                    new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }

        // Update Reservation
        public void UpdateReservation(Reservation reservation)
        {
            using (MySqlConnection con =
                new MySqlConnection(connectionString))
            {
                string query =
                    @"UPDATE Reservations
                      SET Status=@Status
                      WHERE ReservationId=@ReservationId";

                MySqlCommand cmd =
                    new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    reservation.Status);

                cmd.Parameters.AddWithValue(
                    "@ReservationId",
                    reservation.ReservationId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Delete Reservation
        public void DeleteReservation(int id)
        {
            using (MySqlConnection con =
                new MySqlConnection(connectionString))
            {
                string query =
                    "DELETE FROM Reservations WHERE ReservationId=@Id";

                MySqlCommand cmd =
                    new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}