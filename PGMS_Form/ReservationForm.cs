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

            // validate function checks to ensure minimum date is the current day
            dtpReservationDate.MinDate = DateTime.Today;

            // Service list now comes from SQL via fetching through the logic layer 
            var load = _logic.LoadServiceTypes();
            if (!load.Success) // if services aren't loaded, show error
            {
                MessageBox.Show(load.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSubmit.Enabled = false; // then disable submit button
            }

            cboReservationFor.Items.AddRange(_logic.GetServiceTypeNames().ToArray());
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string petName = txtPetName.Text;
            string parentName = txtName.Text;
            string? serviceType = cboReservationFor.SelectedItem as string;
            DateTime date = dtpReservationDate.Value;

            // 1. Check the input before asking "are you sure?"
            var check = _logic.Validate(petName, parentName, serviceType, date);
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
                $"Service: {serviceType}\n" +
                $"Reservation Date: {date:dd/MM/yyyy}\n\n" +
                "Is this information correct?";

            DialogResult confirm = MessageBox.Show(summary, "Confirm Reservation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return; // stay on the form so they can edit

            // 3. Save
            var result = _logic.SubmitReservation(petName, parentName, serviceType, date);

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
