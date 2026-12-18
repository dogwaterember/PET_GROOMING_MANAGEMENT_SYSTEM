using PGMS_Logic;

namespace PGMS_Form
{
    public partial class Login : Form
    {
        private readonly UserLogic _logic = new UserLogic();

        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var result = _logic.Login(txtUsername.Text, txtPassword.Text);

            if (!result.Success || result.Account == null)
            {
                MessageBox.Show(result.Message, "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Clear the boxes so they're empty when we come back after logout.
            txtUsername.Clear();
            txtPassword.Clear();

            Hide();
            if (result.Account.Role == UserLogic.RoleAdmin)
            {
                using (var dashboard = new AdminDashboard())
                {
                    dashboard.ShowDialog();
                }
            }
            else
            {
                using (var dashboard = new UserDashboard())
                {
                    dashboard.ShowDialog();
                }
            }
            Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new RegisterForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    // Save them a step: fill in the username they just created.
                    txtUsername.Text = form.RegisteredUsername;
                    txtPassword.Focus();
                }
            }
        }
    }
}