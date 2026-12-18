using MySqlConnector;

namespace PGMS_Data
{
    public class ReservationDataService
    {
        // Feeds the service dropdown.
        public List<ServiceType> RetrieveAllServiceTypes()
        {
            var results = new List<ServiceType>();

            const string sql = @"SELECT ServiceTypeID, ServiceName
                                 FROM ServiceTypes
                                 ORDER BY ServiceTypeID;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new ServiceType
                {
                    ServiceTypeID = reader.GetInt32(0),
                    ServiceName = reader.GetString(1)
                });
            }

            return results;
        }

        public bool AddReservation(Reservation reservation)
        {
            if (reservation == null)
                return false;

            const string sql = @"INSERT INTO Reservations
                                    (ReserveName, PetName, ServiceTypeID, ReservationDate)
                                 VALUES
                                    (@ReserveName, @PetName, @ServiceTypeID, @ReservationDate);";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.Add("@ReserveName", MySqlDbType.VarChar, 150).Value = reservation.ReserveName.Trim();
                cmd.Parameters.Add("@PetName", MySqlDbType.VarChar, 150).Value = reservation.PetName.Trim();
                cmd.Parameters.Add("@ServiceTypeID", MySqlDbType.Int32).Value = reservation.ServiceTypeID;
                cmd.Parameters.Add("@ReservationDate", MySqlDbType.Date).Value = reservation.ReservationDate.Date;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                // Tell the caller "it failed" and let the Logic layer pick the message.
                return false;
            }
        }

        // JOIN so each reservation carries its service name, ready for the Admin view.
        public List<Reservation> RetrieveAllReservations()
        {
            var results = new List<Reservation>();

            const string sql = @"SELECT r.ReservationID, r.ReserveName, r.PetName,
                                        r.ServiceTypeID, s.ServiceName, r.ReservationDate, r.Status
                                 FROM Reservations r
                                 INNER JOIN ServiceTypes s ON s.ServiceTypeID = r.ServiceTypeID
                                 ORDER BY r.ReservationDate, r.ReservationID;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new Reservation
                {
                    ReservationID = reader.GetInt32(0),
                    ReserveName = reader.GetString(1),
                    PetName = reader.GetString(2),
                    ServiceTypeID = reader.GetInt32(3),
                    ServiceName = reader.GetString(4),
                    ReservationDate = reader.GetDateTime(5),
                    Status = reader.GetString(6)
                });
            }

            return results;
        }

        public bool DoesReservationExist(int reservationId)
        {
            const string sql = "SELECT COUNT(1) FROM Reservations WHERE ReservationID = @Id;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = reservationId;
            conn.Open();

            // MySQL's COUNT returns a 64-bit number, so convert instead of casting.
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // Returns the current status, or null if the reservation doesn't exist.
        // The Logic layer uses this to check that a status change is allowed.
        public string? RetrieveStatus(int reservationId)
        {
            const string sql = "SELECT Status FROM Reservations WHERE ReservationID = @Id;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = reservationId;
            conn.Open();

            return cmd.ExecuteScalar() as string;
        }

        // Writes the new status. Returns true if exactly one row changed.
        public bool UpdateStatus(int reservationId, string newStatus)
        {
            const string sql = @"UPDATE Reservations
                                 SET Status = @Status
                                 WHERE ReservationID = @Id;";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.Add("@Status", MySqlDbType.VarChar, 20).Value = newStatus;
                cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = reservationId;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                return false;
            }
        }
    }
}