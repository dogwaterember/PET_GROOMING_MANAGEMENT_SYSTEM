namespace PGMS_Form
{
    partial class ReservationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            txtPetName = new TextBox();
            lblPetName = new Label();
            btnCancel = new Button();
            lblReservationFor = new Label();
            cboReservationFor = new ComboBox();
            dtpReservationDate = new DateTimePicker();
            lblReservationDate = new Label();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(22, 24);
            lblName.Margin = new Padding(2, 0, 2, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 15);
            lblName.TabIndex = 4;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(92, 22);
            txtName.Margin = new Padding(2, 2, 2, 2);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.Size = new Size(278, 23);
            txtName.TabIndex = 5;
            // 
            // txtPetName
            // 
            txtPetName.Location = new Point(92, 46);
            txtPetName.Margin = new Padding(2, 2, 2, 2);
            txtPetName.MaxLength = 150;
            txtPetName.Name = "txtPetName";
            txtPetName.Size = new Size(278, 23);
            txtPetName.TabIndex = 7;
            // 
            // lblPetName
            // 
            lblPetName.AutoSize = true;
            lblPetName.Location = new Point(22, 48);
            lblPetName.Margin = new Padding(2, 0, 2, 0);
            lblPetName.Name = "lblPetName";
            lblPetName.Size = new Size(62, 15);
            lblPetName.TabIndex = 6;
            lblPetName.Text = "Pet Name:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(238, 138);
            btnCancel.Margin = new Padding(2, 2, 2, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(78, 20);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblReservationFor
            // 
            lblReservationFor.AutoSize = true;
            lblReservationFor.Location = new Point(22, 74);
            lblReservationFor.Margin = new Padding(2, 0, 2, 0);
            lblReservationFor.Name = "lblReservationFor";
            lblReservationFor.Size = new Size(91, 15);
            lblReservationFor.TabIndex = 16;
            lblReservationFor.Text = "Reservation For:";
            // 
            // cboReservationFor
            // 
            cboReservationFor.FormattingEnabled = true;
            cboReservationFor.Location = new Point(122, 72);
            cboReservationFor.Margin = new Padding(2, 2, 2, 2);
            cboReservationFor.Name = "cboReservationFor";
            cboReservationFor.Size = new Size(247, 23);
            cboReservationFor.TabIndex = 17;
            // 
            // dtpReservationDate
            // 
            dtpReservationDate.Location = new Point(130, 98);
            dtpReservationDate.Margin = new Padding(2, 2, 2, 2);
            dtpReservationDate.Name = "dtpReservationDate";
            dtpReservationDate.Size = new Size(239, 23);
            dtpReservationDate.TabIndex = 18;
            // 
            // lblReservationDate
            // 
            lblReservationDate.AutoSize = true;
            lblReservationDate.Location = new Point(22, 99);
            lblReservationDate.Margin = new Padding(2, 0, 2, 0);
            lblReservationDate.Name = "lblReservationDate";
            lblReservationDate.Size = new Size(98, 15);
            lblReservationDate.TabIndex = 19;
            lblReservationDate.Text = "Reservation Date:";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(92, 138);
            btnSubmit.Margin = new Padding(2, 2, 2, 2);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(78, 20);
            btnSubmit.TabIndex = 20;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // ReservationForm
            // 
            AcceptButton = btnSubmit;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 176);
            Controls.Add(btnSubmit);
            Controls.Add(lblReservationDate);
            Controls.Add(dtpReservationDate);
            Controls.Add(cboReservationFor);
            Controls.Add(lblReservationFor);
            Controls.Add(btnCancel);
            Controls.Add(txtPetName);
            Controls.Add(lblPetName);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReservationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Grooming Reservation";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblName;
        private TextBox txtName;
        private TextBox txtPetName;
        private Label lblPetName;
        private Label lblReservationDate;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Button button1;
        private Button btnCancel;
        private Label lblReservationFor;
        private ComboBox cboReservationFor;
        private DateTimePicker dtpReservationDate;
        private Button btnSubmit;
        private Label label4;
    }
}