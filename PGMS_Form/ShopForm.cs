using PGMS_Data;
using PGMS_Logic;

namespace PGMS_Form
{
    public partial class ShopForm : Form
    {
        private readonly ShopLogic _logic = new ShopLogic();
        private readonly LoggedInUser _account;

        public ShopForm(LoggedInUser account)
        {
            InitializeComponent();
            _account = account;

            Text = $"Shop ({_account.Username})";
            nudQuantity.Maximum = ShopLogic.MaxPerLine; // the Logic layer still enforces it

            SetupGrids();

            var load = _logic.LoadProducts();
            if (!load.Success)
            {
                MessageBox.Show(load.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ShowProducts();
            ShowCart();
        }

        // ---------- Setup ----------

        private void SetupGrids()
        {
            dgvProducts.Columns.Add(MakeColumn("ProductName", "Product", 200));
            dgvProducts.Columns.Add(MakeColumn("Price", "Price (₱)", 90, "N2"));
            dgvProducts.Columns.Add(MakeColumn("Stock", "In stock", 80));

            dgvCart.Columns.Add(MakeColumn("ProductName", "Product", 150));
            dgvCart.Columns.Add(MakeColumn("UnitPrice", "Price (₱)", 70, "N2"));
            dgvCart.Columns.Add(MakeColumn("Quantity", "Qty", 50));
            dgvCart.Columns.Add(MakeColumn("LineTotal", "Total (₱)", 90, "N2"));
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

        // ---------- Showing ----------

        private void ShowProducts()
        {
            dgvProducts.DataSource = _logic.GetProducts().ToList();
            UpdateButtons();
        }

        private void ShowCart()
        {
            dgvCart.DataSource = _logic.GetCart().ToList();
            lblTotal.Text = $"Total: ₱{_logic.GetTotal():N2}";
            UpdateButtons();
        }

        private Product? GetSelectedProduct()
        {
            return dgvProducts.CurrentRow?.DataBoundItem as Product;
        }

        private CartLine? GetSelectedCartLine()
        {
            return dgvCart.CurrentRow?.DataBoundItem as CartLine;
        }

        private void UpdateButtons()
        {
            bool cartHasItems = _logic.GetCart().Count > 0;

            btnAdd.Enabled = GetSelectedProduct() != null;
            btnRemove.Enabled = GetSelectedCartLine() != null;
            btnClear.Enabled = cartHasItems;
            btnCheckout.Enabled = cartHasItems;
        }

        // ---------- Event handlers ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Product? product = GetSelectedProduct();
            if (product == null)
                return;

            var result = _logic.AddToCart(product.ProductID, (int)nudQuantity.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Cannot add to cart",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            nudQuantity.Value = 1;
            ShowCart();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            CartLine? line = GetSelectedCartLine();
            if (line == null)
                return;

            _logic.RemoveFromCart(line.ProductID);
            ShowCart();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _logic.ClearCart();
            ShowCart();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                $"Place this order?\n\nTotal: ₱{_logic.GetTotal():N2}",
                "Confirm Order",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            var result = _logic.Checkout(_account.UserID);

            MessageBox.Show(result.Message,
                result.Success ? "Order Placed" : "Could not place order",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            // Refresh both lists either way: stock, prices and the cart may have changed.
            ShowProducts();
            ShowCart();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void dgvCart_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}