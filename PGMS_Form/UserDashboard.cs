using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PGMS_Logic;

namespace PGMS_Form
{
    public partial class UserDashboard : Form
    {
        private readonly LoggedInUser _account;
        public UserDashboard(LoggedInUser account)
        {
            InitializeComponent();
            _account = account;
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            using (var form = new ReservationForm())
            {
                form.ShowDialog();
            }
        }

        private void btnShop_Click(object sender, EventArgs e)
        {
            using (var form = new ShopForm(_account))
            {
                form.ShowDialog(this);
            }    
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("PGMS v0.1", "About",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}