namespace PGMS_Form
{
    partial class AdminKeyForm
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
            lblKey = new Label();
            txtKey = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(31, 30);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(296, 25);
            lblKey.TabIndex = 0;
            lblKey.Text = "Enter the administrator key:";
            // 
            // txtKey
            // 
            txtKey.Location = new Point(31, 68);
            txtKey.MaxLength = 50;
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(395, 31);
            txtKey.TabIndex = 1;
            txtKey.UseSystemPasswordChar = true;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(110, 125);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(112, 34);
            btnOk.TabIndex = 2;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(240, 125);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AdminKeyForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(460, 185);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(txtKey);
            Controls.Add(lblKey);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminKeyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Administrator Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKey;
        private TextBox txtKey;
        private Button btnOk;
        private Button btnCancel;
    }
}