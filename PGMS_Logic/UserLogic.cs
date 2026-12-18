using PGMS_Data;

namespace PGMS_Logic
{
    // What the Forms get after a successful login. No hash or salt in here.
    public record LoggedInUser(int UserID, string Username, string Role);

    public class UserLogic
    {
        public const string RoleUser = "User";
        public const string RoleAdmin = "Admin";

        // Demo-only defaults. A real system would force a change on first login.
        private const string DefaultAdminUsername = "admin";
        private const string DefaultAdminPassword = "Admin#12345";

        private readonly UserDataService _dataService = new UserDataService();

        // ---------- Register ----------

        // The register form calls this first, then Register() re-checks it.
        public (bool IsValid, string Message) ValidateRegistration(
            string username, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username))
                return (false, "Please enter a username.");

            username = username.Trim();

            if (username.Length < 3 || username.Length > 50)
                return (false, "Username must be 3 to 50 characters long.");

            if (!username.All(c => char.IsLetterOrDigit(c) || c == '_'))
                return (false, "Username can only contain letters, numbers and underscores.");

            if (username.Equals(DefaultAdminUsername, StringComparison.OrdinalIgnoreCase))
                return (false, "That username is reserved. Please choose another.");

            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return (false, "Password must be at least 8 characters long.");

            if (password.Length > 100)
                return (false, "Password must be 100 characters or fewer.");

            if (password != confirmPassword)
                return (false, "Passwords do not match.");

            return (true, string.Empty);
        }

        public (bool Success, string Message) Register(
            string username, string password, string confirmPassword)
        {
            var check = ValidateRegistration(username, password, confirmPassword);
            if (!check.IsValid)
                return (false, check.Message);

            try
            {
                string name = username.Trim();

                if (_dataService.DoesUsernameExist(name))
                    return (false, "That username is already taken.");

                var (hash, salt) = PasswordHasher.HashPassword(password);

                var user = new User
                {
                    Username = name,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    Role = RoleUser // always a normal user; the Form can't choose
                };

                return _dataService.AddUser(user)
                    ? (true, "Account created. You can now log in.")
                    : (false, "Something went wrong while creating your account.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }

        // ---------- Login ----------

        public (bool Success, string Message, LoggedInUser? Account) Login(
            string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return (false, "Please enter your username and password.", null);

            try
            {
                User? user = _dataService.RetrieveUserByUsername(username.Trim());

                // Same message for "no such user" and "wrong password" on purpose.
                if (user == null ||
                    !PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
                {
                    return (false, "Incorrect username or password.", null);
                }

                return (true, string.Empty,
                    new LoggedInUser(user.UserID, user.Username, user.Role));
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.", null);
            }
        }

        // ---------- Default admin ----------

        // Called once at startup (wired up in Section C). Does nothing if an admin exists.
        public (bool Success, string Message) EnsureDefaultAdmin()
        {
            try
            {
                if (_dataService.DoesAnyAdminExist())
                    return (true, string.Empty);

                var (hash, salt) = PasswordHasher.HashPassword(DefaultAdminPassword);

                var admin = new User
                {
                    Username = DefaultAdminUsername,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    Role = RoleAdmin
                };

                return _dataService.AddUser(admin)
                    ? (true, string.Empty)
                    : (false, "Could not create the default administrator account.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }
    }
}