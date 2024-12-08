namespace General_Layout
{
    partial class PasswordForm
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
            lblSignin = new Label();
            btnLogIn = new Button();
            label1 = new Label();
            btnCreateAccount = new Button();
            maskedTextBox1 = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblSignin
            // 
            lblSignin.AutoSize = true;
            lblSignin.Font = new Font("Showcard Gothic", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignin.Location = new Point(30, 38);
            lblSignin.Name = "lblSignin";
            lblSignin.Size = new Size(315, 35);
            lblSignin.TabIndex = 0;
            lblSignin.Text = "Sign in with Google";
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = Color.SeaShell;
            btnLogIn.ForeColor = Color.DarkRed;
            btnLogIn.Location = new Point(218, 302);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(124, 34);
            btnLogIn.TabIndex = 1;
            btnLogIn.Text = "Log in";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 167);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 3;
            label1.Text = "Password: ";
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.BackColor = Color.SeaShell;
            btnCreateAccount.ForeColor = Color.DarkRed;
            btnCreateAccount.Location = new Point(21, 302);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(148, 36);
            btnCreateAccount.TabIndex = 4;
            btnCreateAccount.Text = "Create account";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(30, 195);
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(312, 31);
            maskedTextBox1.TabIndex = 5;
            maskedTextBox1.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // PasswordForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(377, 450);
            Controls.Add(maskedTextBox1);
            Controls.Add(btnCreateAccount);
            Controls.Add(label1);
            Controls.Add(btnLogIn);
            Controls.Add(lblSignin);
            Name = "PasswordForm";
            Text = "PasswordForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSignin;
        private Button btnLogIn;
        private Label label1;
        private Button btnCreateAccount;
        private MaskedTextBox maskedTextBox1;
    }
}