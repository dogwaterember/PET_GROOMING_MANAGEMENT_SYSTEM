namespace PGMS_Form
{
    partial class AdminDashboard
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
            lblFilter = new Label();
            cboStatusFilter = new ComboBox();
            btnRefresh = new Button();
            dgvReservations = new DataGridView();
            btnConfirm = new Button();
            btnComplete = new Button();
            btnCancelReservation = new Button();
            lblCount = new Label();
            btnClose = new Button();
            btnInventory = new Button();
            btnSales = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            SuspendLayout();
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(12, 16);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(73, 15);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Status filter:";
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Location = new Point(95, 12);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(160, 23);
            cboStatusFilter.TabIndex = 1;
            cboStatusFilter.SelectedIndexChanged += cboStatusFilter_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(270, 11);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 25);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AllowUserToResizeRows = false;
            dgvReservations.AutoGenerateColumns = false;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservations.Location = new Point(12, 48);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(796, 330);
            dgvReservations.TabIndex = 3;
            dgvReservations.SelectionChanged += dgvReservations_SelectionChanged;
            // 
            // btnConfirm
            // 
            btnConfirm.Enabled = false;
            btnConfirm.Location = new Point(12, 392);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(110, 30);
            btnConfirm.TabIndex = 4;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnComplete
            // 
            btnComplete.Enabled = false;
            btnComplete.Location = new Point(130, 392);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(110, 30);
            btnComplete.TabIndex = 5;
            btnComplete.Text = "Complete";
            btnComplete.UseVisualStyleBackColor = true;
            btnComplete.Click += btnComplete_Click;
            // 
            // btnCancelReservation
            // 
            btnCancelReservation.Enabled = false;
            btnCancelReservation.Location = new Point(248, 392);
            btnCancelReservation.Name = "btnCancelReservation";
            btnCancelReservation.Size = new Size(110, 30);
            btnCancelReservation.TabIndex = 6;
            btnCancelReservation.Text = "Cancel";
            btnCancelReservation.UseVisualStyleBackColor = true;
            btnCancelReservation.Click += btnCancelReservation_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(380, 400);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(0, 15);
            lblCount.TabIndex = 7;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(698, 392);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 30);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnInventory
            // 
            btnInventory.Location = new Point(578, 11);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(110, 25);
            btnInventory.TabIndex = 9;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = true;
            btnInventory.Click += btnInventory_Click;
            // 
            // btnSales
            // 
            btnSales.Location = new Point(698, 11);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(110, 25);
            btnSales.TabIndex = 10;
            btnSales.Text = "Sales Report";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(820, 440);
            Controls.Add(btnClose);
            Controls.Add(btnSales);
            Controls.Add(btnInventory);
            Controls.Add(lblCount);
            Controls.Add(btnCancelReservation);
            Controls.Add(btnComplete);
            Controls.Add(btnConfirm);
            Controls.Add(dgvReservations);
            Controls.Add(btnRefresh);
            Controls.Add(cboStatusFilter);
            Controls.Add(lblFilter);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pet Grooming Management System - Admin";
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFilter;
        private ComboBox cboStatusFilter;
        private Button btnRefresh;
        private DataGridView dgvReservations;
        private Button btnConfirm;
        private Button btnComplete;
        private Button btnCancelReservation;
        private Button btnInventory;
        private Button btnSales;
        private Label lblCount;
        private Button btnClose;
    }
}