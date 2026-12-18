using MySqlConnector;

namespace PGMS_Data
{
    public class UserSqlDataService
    {
        // Returns null when no such user exists. Used by login.
        public User? RetrieveUserByUsername(string username)
        {
            const string sql = @"SELECT UserID, Username, PasswordHash, PasswordSalt, Role
                                 FROM Users
                                 WHERE Username = @Username;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@Username", MySqlDbType.VarChar, 50).Value = username;
            conn.Open();

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new User
            {
                UserID = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = (byte[])reader[2],
                PasswordSalt = (byte[])reader[3],
                Role = reader.GetString(4)
            };
        }

        // Used by register so we can show a friendly "already taken" message.
        public bool DoesUsernameExist(string username)
        {
            const string sql = "SELECT COUNT(1) FROM Users WHERE Username = @Username;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@Username", MySqlDbType.VarChar, 50).Value = username;
            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // Used on startup to decide whether the default admin needs creating.
        public bool DoesAnyAdminExist()
        {
            const string sql = "SELECT COUNT(1) FROM Users WHERE Role = 'Admin';";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool AddUser(User user)
        {
            if (user == null)
                return false;

            const string sql = @"INSERT INTO Users (Username, PasswordHash, PasswordSalt, Role)
                                 VALUES (@Username, @PasswordHash, @PasswordSalt, @Role);";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.Add("@Username", MySqlDbType.VarChar, 50).Value = user.Username;
                cmd.Parameters.Add("@PasswordHash", MySqlDbType.VarBinary, 32).Value = user.PasswordHash;
                cmd.Parameters.Add("@PasswordSalt", MySqlDbType.VarBinary, 16).Value = user.PasswordSalt;
                cmd.Parameters.Add("@Role", MySqlDbType.VarChar, 10).Value = user.Role;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                // Includes the UNIQUE violation; Logic decides what message to show.
                return false;
            }
        }
    }
}