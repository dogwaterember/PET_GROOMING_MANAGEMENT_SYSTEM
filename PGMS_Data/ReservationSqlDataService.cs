using System.Data;
using Microsoft.Data.SqlClient;

namespace PGMS_Data
{
    public class ReservationSqlDataService
    {
        // Feeds the service dropdown (replaces the hardcoded array).
        public List<ServiceType> RetrieveAllServiceTypes()
        {
            var results = new List<ServiceType>();

            const string sql = @"SELECT ServiceTypeID, ServiceName
                                 FROM dbo.ServiceTypes
                                 ORDER BY ServiceTypeID;";

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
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

            const string sql = @"INSERT INTO dbo.Reservations
                                    (ReserveName, PetName, ServiceTypeID, ReservationDate)
                                 VALUES
                                    (@ReserveName, @PetName, @ServiceTypeID, @ReservationDate);";

            try
            {
                using var conn = new SqlConnection(DbConfig.ConnectionString);
                using var cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@ReserveName", SqlDbType.NVarChar, 150).Value = reservation.ReserveName.Trim();
                cmd.Parameters.Add("@PetName", SqlDbType.NVarChar, 150).Value = reservation.PetName.Trim();
                cmd.Parameters.Add("@ServiceTypeID", SqlDbType.Int).Value = reservation.ServiceTypeID;
                cmd.Parameters.Add("@ReservationDate", SqlDbType.Date).Value = reservation.ReservationDate.Date;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
            catch (SqlException)
            {
                // Same idea as the old IOException catch: tell the caller "it failed"
                // and let the Logic layer decide what message to show.
                return false;
            }
        }

        // JOIN so each reservation carries its service name, ready for the Admin view.
        public List<Reservation> RetrieveAllReservations()
        {
            var results = new List<Reservation>();

            const string sql = @"SELECT r.ReservationID, r.ReserveName, r.PetName,
                                        r.ServiceTypeID, s.ServiceName, r.ReservationDate
                                 FROM dbo.Reservations r
                                 INNER JOIN dbo.ServiceTypes s ON s.ServiceTypeID = r.ServiceTypeID
                                 ORDER BY r.ReservationDate, r.ReservationID;";

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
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
                    ReservationDate = reader.GetDateTime(5)
                });
            }

            return results;
        }

        // Replaces DoesReservationNumberExists from the JSON service.
        public bool DoesReservationExist(int reservationId)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Reservations WHERE ReservationID = @Id;";

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reservationId;
            conn.Open();

            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}