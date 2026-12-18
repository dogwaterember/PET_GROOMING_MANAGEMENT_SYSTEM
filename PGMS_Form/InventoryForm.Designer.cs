using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace PGMS_Form
{
    partial class InventoryForm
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
            dgvProducts = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            lblRestock = new Label();
            nudRestock = new NumericUpDown();
            btnRestock = new Button();
            lblSummary = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRestock).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 12);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(796, 300);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 328);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 30);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Enabled = false;
            btnEdit.Location = new Point(130, 328);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 30);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(248, 328);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 30);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblRestock
            // 
            lblRestock.AutoSize = true;
            lblRestock.Location = new Point(440, 336);
            lblRestock.Name = "lblRestock";
            lblRestock.Size = new Size(102, 15);
            lblRestock.TabIndex = 4;
            lblRestock.Text = "Restock quantity:";
            // 
            // nudRestock
            // 
            nudRestock.Location = new Point(548, 333);
            nudRestock.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRestock.Name = "nudRestock";
            nudRestock.Size = new Size(70, 23);
            nudRestock.TabIndex = 5;
            nudRestock.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnRestock
            // 
            btnRestock.Enabled = false;
            btnRestock.Location = new Point(628, 328);
            btnRestock.Name = "btnRestock";
            btnRestock.Size = new Size(110, 30);
            btnRestock.TabIndex = 6;
            btnRestock.Text = "Restock";
            btnRestock.UseVisualStyleBackColor = true;
            btnRestock.Click += btnRestock_Click;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(12, 385);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(0, 15);
            lblSummary.TabIndex = 7;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(698, 428);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 30);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(820, 470);
            Controls.Add(btnClose);
            Controls.Add(lblSummary);
            Controls.Add(btnRestock);
            Controls.Add(nudRestock);
            Controls.Add(lblRestock);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvProducts);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InventoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Inventory";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRestock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblRestock;
        private NumericUpDown nudRestock;
        private Button btnRestock;
        private Label lblSummary;
        private Button btnClose;
    }
}