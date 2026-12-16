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
            label3 = new Label();
            comboBox2 = new ComboBox();
            dtpReservationDate = new DateTimePicker();
            label1 = new Label();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(31, 40);
            lblName.Name = "lblName";
            lblName.Size = new Size(63, 25);
            lblName.TabIndex = 4;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(131, 37);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.Size = new Size(395, 31);
            txtName.TabIndex = 5;
            // 
            // txtPetName
            // 
            txtPetName.Location = new Point(131, 77);
            txtPetName.MaxLength = 150;
            txtPetName.Name = "txtPetName";
            txtPetName.Size = new Size(395, 31);
            txtPetName.TabIndex = 7;
            // 
            // lblPetName
            // 
            lblPetName.AutoSize = true;
            lblPetName.Location = new Point(31, 80);
            lblPetName.Name = "lblPetName";
            lblPetName.Size = new Size(92, 25);
            lblPetName.TabIndex = 6;
            lblPetName.Text = "Pet Name:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(340, 230);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 123);
            label3.Name = "label3";
            label3.Size = new Size(138, 25);
            label3.TabIndex = 16;
            label3.Text = "Reservation For:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(175, 120);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(351, 33);
            comboBox2.TabIndex = 17;
            // 
            // dtpReservationDate
            // 
            dtpReservationDate.Location = new Point(186, 163);
            dtpReservationDate.Name = "dtpReservationDate";
            dtpReservationDate.Size = new Size(340, 31);
            dtpReservationDate.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 165);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 19;
            label1.Text = "Reservation Date:";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(131, 230);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 34);
            btnSubmit.TabIndex = 20;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // ReservationForm
            // 
            AcceptButton = btnSubmit;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 294);
            Controls.Add(btnSubmit);
            Controls.Add(label1);
            Controls.Add(dtpReservationDate);
            Controls.Add(comboBox2);
            Controls.Add(label3);
            Controls.Add(btnCancel);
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
        private Button btnCancel;
        private Label label3;
        private ComboBox comboBox2;
        private DateTimePicker dtpReservationDate;
        private Button btnSubmit;
        private Label label4;
    }
}