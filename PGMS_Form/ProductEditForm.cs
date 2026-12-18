using PGMS_Data;
using PGMS_Logic;

namespace PGMS_Form
{
    public partial class ProductEditForm : Form
    {
        private readonly InventoryLogic _logic = new InventoryLogic();

        // null = adding a new product; otherwise the product being edited.
        private readonly Product? _editing;

        // Add mode.
        public ProductEditForm()
        {
            InitializeComponent();
            Text = "Add Product";

            // The Logic layer still enforces every limit; these just guide typing.
            txtName.MaxLength = InventoryLogic.MaxNameLength;
            nudPrice.Maximum = InventoryLogic.MaxPrice;
            nudStock.Maximum = InventoryLogic.MaxStock;
        }

        // Edit mode: same form, pre-filled.
        public ProductEditForm(Product product) : this()
        {
            _editing = product;
            Text = "Edit Product";

            txtName.Text = product.ProductName;
            nudPrice.Value = Math.Clamp(product.Price, nudPrice.Minimum, nudPrice.Maximum);

            // Shown for reference only. Stock changes through Restock.
            nudStock.Value = Math.Min(product.Stock, (int)nudStock.Maximum);
            nudStock.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Makes sure a price typed by hand (not with the arrows) is counted,
            // even when Enter is pressed without leaving the box.
            ValidateChildren();

            var result = _editing == null
                ? _logic.AddProduct(txtName.Text, nudPrice.Value, (int)nudStock.Value)
                : _logic.UpdateProduct(_editing.ProductID, txtName.Text, nudPrice.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Could not save product",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // stay open so they can fix it
            }

            MessageBox.Show(result.Message, "Product Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK; // closes the dialog
        }
    }
}