namespace PGMS_Form
{
    partial class SalesForm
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
            lblPeriod = new Label();
            cboPeriod = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnShow = new Button();
            lblSummary = new Label();
            lblBestSeller = new Label();
            lblOrdersTitle = new Label();
            dgvOrders = new DataGridView();
            lblProductsTitle = new Label();
            dgvProductSales = new DataGridView();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductSales).BeginInit();
            SuspendLayout();
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Location = new Point(12, 16);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(43, 15);
            lblPeriod.TabIndex = 0;
            lblPeriod.Text = "Period:";
            // 
            // cboPeriod
            // 
            cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriod.FormattingEnabled = true;
            cboPeriod.Location = new Point(70, 12);
            cboPeriod.Name = "cboPeriod";
            cboPeriod.Size = new Size(150, 23);
            cboPeriod.TabIndex = 1;
            cboPeriod.SelectedIndexChanged += cboPeriod_SelectedIndexChanged;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(240, 16);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(35, 15);
            lblFrom.TabIndex = 2;
            lblFrom.Text = "From:";
            // 
            // dtpFrom
            // 
            dtpFrom.Enabled = false;
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(282, 12);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(110, 23);
            dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(410, 16);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(23, 15);
            lblTo.TabIndex = 4;
            lblTo.Text = "To:";
            // 
            // dtpTo
            // 
            dtpTo.Enabled = false;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(440, 12);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(110, 23);
            dtpTo.TabIndex = 5;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(570, 10);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(110, 27);
            btnShow.TabIndex = 6;
            btnShow.Text = "Show Report";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSummary.Location = new Point(12, 52);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(0, 19);
            lblSummary.TabIndex = 7;
            // 
            // lblBestSeller
            // 
            lblBestSeller.AutoSize = true;
            lblBestSeller.Location = new Point(12, 78);
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Size = new Size(0, 15);
            lblBestSeller.TabIndex = 8;
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Location = new Point(12, 108);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(44, 15);
            lblOrdersTitle.TabIndex = 9;
            lblOrdersTitle.Text = "Orders";
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AllowUserToResizeRows = false;
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(12, 128);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(470, 360);
            dgvOrders.TabIndex = 10;
            // 
            // lblProductsTitle
            // 
            lblProductsTitle.AutoSize = true;
            lblProductsTitle.Location = new Point(500, 108);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(160, 15);
            lblProductsTitle.TabIndex = 11;
            lblProductsTitle.Text = "Best sellers (by revenue)";
            // 
            // dgvProductSales
            // 
            dgvProductSales.AllowUserToAddRows = false;
            dgvProductSales.AllowUserToDeleteRows = false;
            dgvProductSales.AllowUserToResizeRows = false;
            dgvProductSales.AutoGenerateColumns = false;
            dgvProductSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductSales.Location = new Point(500, 128);
            dgvProductSales.MultiSelect = false;
            dgvProductSales.Name = "dgvProductSales";
            dgvProductSales.ReadOnly = true;
            dgvProductSales.RowHeadersVisible = false;
            dgvProductSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductSales.Size = new Size(388, 360);
            dgvProductSales.TabIndex = 12;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(778, 505);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 30);
            btnClose.TabIndex = 13;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(900, 548);
            Controls.Add(btnClose);
            Controls.Add(dgvProductSales);
            Controls.Add(lblProductsTitle);
            Controls.Add(dgvOrders);
            Controls.Add(lblOrdersTitle);
            Controls.Add(lblBestSeller);
            Controls.Add(lblSummary);
            Controls.Add(btnShow);
            Controls.Add(dtpTo);
            Controls.Add(lblTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblFrom);
            Controls.Add(cboPeriod);
            Controls.Add(lblPeriod);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Report";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPeriod;
        private ComboBox cboPeriod;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnShow;
        private Label lblSummary;
        private Label lblBestSeller;
        private Label lblOrdersTitle;
        private DataGridView dgvOrders;
        private Label lblProductsTitle;
        private DataGridView dgvProductSales;
        private Button btnClose;
    }
}