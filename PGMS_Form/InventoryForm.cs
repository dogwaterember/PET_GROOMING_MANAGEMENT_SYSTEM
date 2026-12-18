using PGMS_Data;
using PGMS_Logic;

namespace PGMS_Form
{
    public partial class InventoryForm : Form
    {
        private readonly InventoryLogic _logic = new InventoryLogic();

        public InventoryForm()
        {
            InitializeComponent();
            nudRestock.Maximum = InventoryLogic.MaxRestock; // Logic still enforces it

            SetupGrid();
            LoadProducts();
        }

        // ---------- Setup ----------

        private void SetupGrid()
        {
            dgvProducts.Columns.Add(MakeColumn("ProductID", "ID", 50));
            dgvProducts.Columns.Add(MakeColumn("ProductName", "Product", 300, null));
            dgvProducts.Columns.Add(MakeColumn("Price", "Price (₱)", 120, "N2"));
            dgvProducts.Columns.Add(MakeColumn("Stock", "In stock", 100));

            // Unbound column: its text is filled in by CellFormatting below.
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                Width = 120
            });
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

        // ---------- Loading and showing ----------

        // keepSelectedId lets the same row stay selected after a refresh.
        private void LoadProducts(int? keepSelectedId = null)
        {
            var load = _logic.GetAllProducts();
            if (!load.Success)
            {
                MessageBox.Show(load.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvProducts.DataSource = load.Products;

            int lowCount = _logic.CountLowStock(load.Products);
            lblSummary.Text = $"{load.Products.Count} products. " +
                              $"{lowCount} low on stock (at or below {InventoryLogic.LowStockThreshold}).";

            if (keepSelectedId != null)
            {
                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    if (row.DataBoundItem is Product p && p.ProductID == keepSelectedId)
                    {
                        row.Selected = true;
                        dgvProducts.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            UpdateButtons();
        }

        private Product? GetSelectedProduct()
        {
            return dgvProducts.CurrentRow?.DataBoundItem as Product;
        }

        private void UpdateButtons()
        {
            bool hasSelection = GetSelectedProduct() != null;

            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnRestock.Enabled = hasSelection;
        }

        // ---------- Event handlers ----------

        // Colours low-stock rows and fills the Status column. The rule itself
        // comes from the Logic layer; the Form only decides how it looks.
        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not Product product)
                return;

            bool low = _logic.IsLowStock(product);

            if (dgvProducts.Columns[e.ColumnIndex].Name == "colStatus")
                e.Value = low ? "Low stock" : "OK";

            if (low)
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.DarkRed;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Product? product = GetSelectedProduct();
            if (product == null)
                return;

            using (var form = new ProductEditForm(product))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadProducts(product.ProductID);
            }
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            Product? product = GetSelectedProduct();
            if (product == null)
                return;

            var result = _logic.Restock(product, (int)nudRestock.Value);

            MessageBox.Show(result.Message,
                result.Success ? "Restocked" : "Could not restock",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
                nudRestock.Value = 1;

            LoadProducts(product.ProductID);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Product? product = GetSelectedProduct();
            if (product == null)
                return;

            DialogResult confirm = MessageBox.Show(
                $"Delete \"{product.ProductName}\"?\n\nThis cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            var result = _logic.DeleteProduct(product);

            MessageBox.Show(result.Message,
                result.Success ? "Product Deleted" : "Could not delete",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            LoadProducts();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}