using PGMS_Logic;

namespace PGMS_Form
{
    public partial class SalesForm : Form
    {
        private readonly SalesLogic _logic = new SalesLogic();

        public SalesForm()
        {
            InitializeComponent();
            SetupGrids();
            SetupPeriods();
        }

        // ---------- Setup ----------

        private void SetupGrids()
        {
            dgvOrders.Columns.Add(MakeColumn("OrderID", "Order", 50));
            dgvOrders.Columns.Add(MakeColumn("OrderDate", "Date", 130, "dd/MM/yyyy HH:mm"));
            dgvOrders.Columns.Add(MakeColumn("Username", "Customer", 100));
            dgvOrders.Columns.Add(MakeColumn("ItemCount", "Items", 55));
            dgvOrders.Columns.Add(MakeColumn("TotalAmount", "Total (₱)", 90, "N2"));

            dgvProductSales.Columns.Add(MakeColumn("ProductName", "Product", 160));
            dgvProductSales.Columns.Add(MakeColumn("UnitsSold", "Units", 70));
            dgvProductSales.Columns.Add(MakeColumn("Revenue", "Revenue (₱)", 100, "N2"));
        }

        private static DataGridViewTextBoxColumn MakeColumn(
            string property, string header, int width, string? format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                Width = width
            };

            if (format != null)
                column.DefaultCellStyle.Format = format;

            return column;
        }

        private void SetupPeriods()
        {
            cboPeriod.Items.AddRange(_logic.GetPeriodOptions().ToArray());

            // Selecting an item fires cboPeriod_SelectedIndexChanged, which loads the report.
            cboPeriod.SelectedItem = SalesLogic.PeriodThisMonth;
        }

        // ---------- Showing ----------

        private void ShowReport()
        {
            var result = _logic.GetReport(dtpFrom.Value, dtpTo.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Cannot show report",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SalesReport report = result.Report;

            dgvOrders.DataSource = report.Orders;
            dgvProductSales.DataSource = report.ProductSales;

            lblSummary.Text =
                $"Orders: {report.OrderCount}     " +
                $"Revenue: ₱{report.TotalRevenue:N2}     " +
                $"Units sold: {report.TotalUnits}     " +
                $"Average order: ₱{report.AverageOrder:N2}";

            lblBestSeller.Text = report.BestSeller == null
                ? "Best seller: no sales in this period."
                : $"Best seller: {report.BestSeller}";
        }

        // ---------- Event handlers ----------

        private void cboPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            string period = cboPeriod.SelectedItem as string ?? SalesLogic.PeriodToday;
            bool isCustom = period == SalesLogic.PeriodCustom;

            // Date pickers are only editable for a custom range.
            dtpFrom.Enabled = isCustom;
            dtpTo.Enabled = isCustom;

            if (isCustom)
                return; // wait for the admin to pick dates and press Show Report

            // Quick periods: Logic works out the dates, then the report refreshes itself.
            var dates = _logic.GetPeriodDates(period);
            dtpFrom.Value = dates.From;
            dtpTo.Value = dates.To;
            ShowReport();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowReport();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}