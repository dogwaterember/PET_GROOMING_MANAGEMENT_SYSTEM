using PGMS_Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PGMS_Form
{
    public partial class ReservationForm : Form
    {
        private readonly ReservationLogic _logic = new ReservationLogic();

        public ReservationForm()
        {
            InitializeComponent();

            // Past dates can't be picked at all. Validate() still checks as a backup.
            dtpReservationDate.MinDate = DateTime.Today;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string petName = txtPetName.Text;
            string parentName = txtName.Text;
            DateTime date = dtpReservationDate.Value;

            // 1. Check the input before asking "are you sure?"
            var check = _logic.Validate(petName, parentName, date);
            if (!check.IsValid)
            {
                MessageBox.Show(check.Message, "Please check your details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Confirmation (replaces "Enter 1 to confirm")
            string summary =
                $"Pet Name: {petName.Trim()}\n" +
                $"Fur Parent Name: {parentName.Trim()}\n" +
                $"Reservation Date: {date:dd/MM/yyyy}\n\n" +
                "Is this information correct?";

            DialogResult confirm = MessageBox.Show(summary, "Confirm Reservation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return; // stay on the form so they can edit

            // 3. Save
            var result = _logic.SubmitReservation(petName, parentName, date);

            if (result.Success)
            {
                MessageBox.Show(result.Message, "Reservation Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
