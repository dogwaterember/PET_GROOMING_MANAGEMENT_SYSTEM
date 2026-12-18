using PGMS_Data;
using PGMS_Logic;

namespace PGMS_Form
{
    public partial class AdminDashboard : Form
    {
        private readonly ReservationLogic _logic = new ReservationLogic();

        // The full list from the database; the grid shows a filtered copy of it.
        private List<Reservation> _reservations = new List<Reservation>();

        public AdminDashboard()
        {
            InitializeComponent();
            SetupGrid();
            SetupFilter();
            LoadReservations();
        }

        // ---------- Setup ----------

        private void SetupGrid()
        {
            dgvReservations.Columns.Add(MakeColumn("ReservationID", "ID", 50));
            dgvReservations.Columns.Add(MakeColumn("ReserveName", "Fur Parent", 170));
            dgvReservations.Columns.Add(MakeColumn("PetName", "Pet", 140));
            dgvReservations.Columns.Add(MakeColumn("ServiceName", "Service", 170));

            var dateColumn = MakeColumn("ReservationDate", "Date", 100);
            dateColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvReservations.Columns.Add(dateColumn);

            dgvReservations.Columns.Add(MakeColumn("Status", "Status", 100));
        }

        private static DataGridViewTextBoxColumn MakeColumn(string property, string header, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                Width = width
            };
        }

        private void SetupFilter()
        {
            cboStatusFilter.Items.AddRange(_logic.GetStatusFilterOptions().ToArray());
            cboStatusFilter.SelectedIndex = 0; // "All"
        }

        // ---------- Loading and showing ----------

        // keepSelectedId lets the same row stay selected after a refresh.
        private void LoadReservations(int? keepSelectedId = null)
        {
            var load = _logic.GetAllReservations();
            if (!load.Success)
            {
                MessageBox.Show(load.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _reservations = load.Reservations;
            ShowReservations(keepSelectedId);
        }

        private void ShowReservations(int? keepSelectedId = null)
        {
            string filter = cboStatusFilter.SelectedItem as string ?? ReservationLogic.FilterAll;
            List<Reservation> shown = _logic.FilterByStatus(_reservations, filter);

            dgvReservations.DataSource = shown;
            lblCount.Text = $"Showing {shown.Count} of {_reservations.Count} reservations";

            // Put the selection back on the same reservation, if it's still in view.
            if (keepSelectedId != null)
            {
                foreach (DataGridViewRow row in dgvReservations.Rows)
                {
                    if (row.DataBoundItem is Reservation r && r.ReservationID == keepSelectedId)
                    {
                        row.Selected = true;
                        dgvReservations.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            UpdateButtons();
        }

        private Reservation? GetSelectedReservation()
        {
            return dgvReservations.CurrentRow?.DataBoundItem as Reservation;
        }

        // Enables a button only if the Logic layer says that change is allowed.
        private void UpdateButtons()
        {
            Reservation? selected = GetSelectedReservation();

            if (selected == null)
            {
                btnConfirm.Enabled = false;
                btnComplete.Enabled = false;
                btnCancelReservation.Enabled = false;
                return;
            }

            var allowed = _logic.GetAllowedNextStatuses(selected.Status);
            btnConfirm.Enabled = allowed.Contains(ReservationLogic.StatusConfirmed);
            btnComplete.Enabled = allowed.Contains(ReservationLogic.StatusCompleted);
            btnCancelReservation.Enabled = allowed.Contains(ReservationLogic.StatusCancelled);
        }

        // ---------- Changing status ----------

        private void ApplyStatus(string newStatus)
        {
            Reservation? selected = GetSelectedReservation();
            if (selected == null)
                return;

            // Cancelling is final, so ask first.
            if (newStatus == ReservationLogic.StatusCancelled)
            {
                DialogResult confirm = MessageBox.Show(
                    $"Cancel the reservation for {selected.PetName} on {selected.ReservationDate:dd/MM/yyyy}?\n\nThis cannot be undone.",
                    "Confirm Cancellation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;
            }

            var result = _logic.ChangeStatus(selected.ReservationID, newStatus);

            MessageBox.Show(result.Message,
                result.Success ? "Reservation Updated" : "Could not update",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            // Reload either way: if it failed, the grid may have been out of date.
            LoadReservations(selected.ReservationID);
        }

        // ---------- Event handlers ----------

        private void btnInventory_Click(object sender, EventArgs e)
        {
            using (var form = new InventoryForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            using (var form = new SalesForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            ApplyStatus(ReservationLogic.StatusConfirmed);
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            ApplyStatus(ReservationLogic.StatusCompleted);
        }

        private void btnCancelReservation_Click(object sender, EventArgs e)
        {
            ApplyStatus(ReservationLogic.StatusCancelled);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReservations(GetSelectedReservation()?.ReservationID);
        }

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowReservations(GetSelectedReservation()?.ReservationID);
        }

        private void dgvReservations_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}