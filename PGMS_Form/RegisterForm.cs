using PGMS_Logic;

namespace PGMS_Form
{
    public partial class RegisterForm : Form
    {
        private readonly UserLogic _logic = new UserLogic();

        // The Login form reads this to pre-fill the username after signing up.
        public string RegisteredUsername { get; private set; } = string.Empty;

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Register() validates again itself, so one call is enough here.
            var result = _logic.Register(txtUsername.Text, txtPassword.Text, txtConfirm.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Could not create account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Keep the username so they can fix it; always clear the passwords.
                txtPassword.Clear();
                txtConfirm.Clear();
                txtPassword.Focus();
                return;
            }

            RegisteredUsername = txtUsername.Text.Trim();

            MessageBox.Show(result.Message, "Account Created",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK; // closes the dialog
        }
    }
}