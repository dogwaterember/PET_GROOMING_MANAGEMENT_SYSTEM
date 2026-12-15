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
            this.lblReservationDate = new Label();
            this.lblReservationFor = new Label();
            this.dtpReservationDate = new DateTimePicker();
            this.cboReservationFor = new ComboBox();
            AcceptButton = new Button();
            CancelButton = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(31, 43);
            lblName.Name = "lblName";
            lblName.Size = new Size(63, 25);
            lblName.TabIndex = 4;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(131, 40);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.Size = new Size(395, 31);
            txtName.TabIndex = 5;
            // 
            // txtPetName
            // 
            txtPetName.Location = new Point(131, 80);
            txtPetName.MaxLength = 150;
            txtPetName.Name = "txtPetName";
            txtPetName.Size = new Size(395, 31);
            txtPetName.TabIndex = 7;
            // 
            // lblPetName
            // 
            lblPetName.AutoSize = true;
            lblPetName.Location = new Point(31, 83);
            lblPetName.Name = "lblPetName";
            lblPetName.Size = new Size(92, 25);
            lblPetName.TabIndex = 6;
            lblPetName.Text = "Pet Name:";
            // 
            // lblReservationDate
            // 
            this.lblReservationDate.AutoSize = true;
            this.lblReservationDate.Location = new Point(31, 123);
            this.lblReservationDate.Name = "lblReservationDate";
            this.lblReservationDate.Size = new Size(149, 25);
            this.lblReservationDate.TabIndex = 8;
            this.lblReservationDate.Text = "Reservation Date:";
            // 
            // lblReservationFor
            // 
            this.lblReservationFor.AutoSize = true;
            this.lblReservationFor.Location = new Point(31, 166);
            this.lblReservationFor.Name = "lblReservationFor";
            this.lblReservationFor.Size = new Size(138, 25);
            this.lblReservationFor.TabIndex = 10;
            this.lblReservationFor.Text = "Reservation For:";
            // 
            // dtpReservationDate
            // 
            this.dtpReservationDate.Location = new Point(186, 120);
            this.dtpReservationDate.Name = "dtpReservationDate";
            this.dtpReservationDate.Size = new Size(340, 31);
            this.dtpReservationDate.TabIndex = 12;
            // 
            // cboReservationFor
            // 
            this.cboReservationFor.FormattingEnabled = true;
            this.cboReservationFor.Location = new Point(186, 160);
            this.cboReservationFor.Name = "cboReservationFor";
            this.cboReservationFor.Size = new Size(340, 33);
            this.cboReservationFor.TabIndex = 13;
            // 
            // AcceptButton
            // 
            AcceptButton.Location = new Point(130, 230);
            AcceptButton.Name = "AcceptButton";
            AcceptButton.Size = new Size(112, 34);
            AcceptButton.TabIndex = 14;
            AcceptButton.Text = "button1";
            AcceptButton.UseVisualStyleBackColor = true;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(340, 230);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(112, 34);
            CancelButton.TabIndex = 15;
            CancelButton.Text = "button2";
            CancelButton.UseVisualStyleBackColor = true;
            // 
            // ReservationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 294);
            Controls.Add(CancelButton);
            Controls.Add(AcceptButton);
            Controls.Add(this.cboReservationFor);
            Controls.Add(this.dtpReservationDate);
            Controls.Add(this.lblReservationFor);
            Controls.Add(this.lblReservationDate);
            Controls.Add(txtPetName);
            Controls.Add(lblPetName);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
        private Label label1;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Button button1;
        private Button CancelButton;
    }
}