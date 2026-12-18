namespace PGMS_Form
{
    partial class ShopForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblProducts = new Label();
            dgvProducts = new DataGridView();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            btnAdd = new Button();
            lblCart = new Label();
            dgvCart = new DataGridView();
            btnRemove = new Button();
            btnClear = new Button();
            lblTotal = new Label();
            btnCheckout = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // lblProducts
            // 
            lblProducts.AutoSize = true;
            lblProducts.Location = new Point(12, 12);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(55, 15);
            lblProducts.TabIndex = 0;
            lblProducts.Text = "Products";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 32);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(400, 300);
            dgvProducts.TabIndex = 1;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(12, 352);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(56, 15);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(80, 349);
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(70, 23);
            nudQuantity.TabIndex = 3;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Enabled = false;
            btnAdd.Location = new Point(170, 345);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 30);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add to Cart";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblCart
            // 
            lblCart.AutoSize = true;
            lblCart.Location = new Point(430, 12);
            lblCart.Name = "lblCart";
            lblCart.Size = new Size(54, 15);
            lblCart.TabIndex = 5;
            lblCart.Text = "Your cart";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AutoGenerateColumns = false;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(430, 32);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(378, 300);
            dgvCart.TabIndex = 6;
            dgvCart.SelectionChanged += dgvCart_SelectionChanged;
            // 
            // btnRemove
            // 
            btnRemove.Enabled = false;
            btnRemove.Location = new Point(430, 345);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(120, 30);
            btnRemove.TabIndex = 7;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnClear
            // 
            btnClear.Enabled = false;
            btnClear.Location = new Point(558, 345);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 30);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear Cart";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(430, 390);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 21);
            lblTotal.TabIndex = 9;
            // 
            // btnCheckout
            // 
            btnCheckout.Enabled = false;
            btnCheckout.Location = new Point(628, 420);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(180, 35);
            btnCheckout.TabIndex = 10;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = true;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(12, 420);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 35);
            btnClose.TabIndex = 11;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ShopForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(820, 470);
            Controls.Add(btnClose);
            Controls.Add(btnCheckout);
            Controls.Add(lblTotal);
            Controls.Add(btnClear);
            Controls.Add(btnRemove);
            Controls.Add(dgvCart);
            Controls.Add(lblCart);
            Controls.Add(btnAdd);
            Controls.Add(nudQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(dgvProducts);
            Controls.Add(lblProducts);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ShopForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Shop";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProducts;
        private DataGridView dgvProducts;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnAdd;
        private Label lblCart;
        private DataGridView dgvCart;
        private Button btnRemove;
        private Button btnClear;
        private Label lblTotal;
        private Button btnCheckout;
        private Button btnClose;
    }
}