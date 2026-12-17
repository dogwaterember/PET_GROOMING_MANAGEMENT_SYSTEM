using PGMS_Logic;

namespace PGMS_Form
{
    public partial class AdminKeyForm : Form
    {
        private readonly AuthenticationLogic _auth = new AuthenticationLogic();

        public AdminKeyForm()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // PGMS_Logic function used as return condition
            if (_auth.IsAdminKeyCorrect(txtKey.Text))
            {
                DialogResult = DialogResult.OK; // closes the dialog
                return;
            }

            MessageBox.Show("Incorrect administrator key.", "Access denied",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

            txtKey.Clear();
            txtKey.Focus();
        }
    }
}