namespace Sapon.Ms.Winforms.UserManager
{
    partial class AddUserForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textUserName = new TextBox();
            txtFullName = new TextBox();
            textPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnSave = new Button();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // textUserName
            // 
            textUserName.BackColor = Color.WhiteSmoke;
            textUserName.Location = new Point(182, 126);
            textUserName.Multiline = true;
            textUserName.Name = "textUserName";
            textUserName.Size = new Size(188, 23);
            textUserName.TabIndex = 0;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(182, 155);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(188, 23);
            txtFullName.TabIndex = 1;
            // 
            // textPassword
            // 
            textPassword.Location = new Point(182, 184);
            textPassword.Name = "textPassword";
            textPassword.PasswordChar = '*';
            textPassword.Size = new Size(188, 23);
            textPassword.TabIndex = 2;
            // 
            // label1
            // 
            label1.Location = new Point(109, 134);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 3;
            label1.Text = "UserName:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 163);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 4;
            label2.Text = "FullName:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(114, 187);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 5;
            label3.Text = "Password:";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.GradientInactiveCaption;
            btnSave.Location = new Point(182, 213);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(188, 24);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save!";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label4
            // 
            label4.Location = new Point(114, 218);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 7;
            label4.Text = "Click here:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(138, 61);
            label5.Name = "label5";
            label5.Size = new Size(247, 45);
            label5.TabIndex = 8;
            label5.Text = "Add User Form";
            // 
            // AddUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 315);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnSave);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textPassword);
            Controls.Add(txtFullName);
            Controls.Add(textUserName);
            Name = "AddUserForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textUserName;
        private TextBox txtFullName;
        private TextBox textPassword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnSave;
        private Label label4;
        private Label label5;
    }
}
