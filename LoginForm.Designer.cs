namespace General_Layout
{
    partial class LoginForm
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
            btnNext = new Button();
            lblSignInWith = new Label();
            textBox1 = new TextBox();
            lblEmail = new Label();
            btnCreateAccount = new Button();
            SuspendLayout();
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.SeaShell;
            btnNext.ForeColor = Color.DarkRed;
            btnNext.Location = new Point(209, 290);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(138, 34);
            btnNext.TabIndex = 0;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // lblSignInWith
            // 
            lblSignInWith.AutoSize = true;
            lblSignInWith.Font = new Font("Showcard Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignInWith.Location = new Point(12, 44);
            lblSignInWith.Name = "lblSignInWith";
            lblSignInWith.Size = new Size(343, 28);
            lblSignInWith.TabIndex = 1;
            lblSignInWith.Text = "Sign in with Google account";
            lblSignInWith.Click += lblSignInWith_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(22, 164);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(325, 37);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(22, 136);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(70, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "E-mail: ";
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.BackColor = Color.SeaShell;
            btnCreateAccount.ForeColor = Color.DarkRed;
            btnCreateAccount.Location = new Point(22, 290);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(154, 34);
            btnCreateAccount.TabIndex = 4;
            btnCreateAccount.Text = "Create account";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(377, 450);
            Controls.Add(btnCreateAccount);
            Controls.Add(lblEmail);
            Controls.Add(textBox1);
            Controls.Add(lblSignInWith);
            Controls.Add(btnNext);
            Name = "LoginForm";
            Text = "LoginForm";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNext;
        private Label lblSignInWith;
        private TextBox textBox1;
        private Label lblEmail;
        private Button btnCreateAccount;
    }
}