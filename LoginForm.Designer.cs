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
            btnNext.BackColor = Color.Orchid;
            btnNext.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.ForeColor = Color.Snow;
            btnNext.Location = new Point(193, 265);
            btnNext.Margin = new Padding(2);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(109, 41);
            btnNext.TabIndex = 0;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // lblSignInWith
            // 
            lblSignInWith.AutoSize = true;
            lblSignInWith.BackColor = Color.Transparent;
            lblSignInWith.Font = new Font("Snap ITC", 14F);
            lblSignInWith.ForeColor = Color.Snow;
            lblSignInWith.Location = new Point(54, 65);
            lblSignInWith.Margin = new Padding(2, 0, 2, 0);
            lblSignInWith.Name = "lblSignInWith";
            lblSignInWith.Size = new Size(401, 31);
            lblSignInWith.TabIndex = 1;
            lblSignInWith.Text = "Sign in with Google account";
            lblSignInWith.Click += lblSignInWith_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(116, 192);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(261, 30);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Snap ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.Snow;
            lblEmail.Location = new Point(205, 166);
            lblEmail.Margin = new Padding(2, 0, 2, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(88, 24);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "E-mail: ";
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.BackColor = Color.Orchid;
            btnCreateAccount.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateAccount.ForeColor = Color.Snow;
            btnCreateAccount.Location = new Point(171, 319);
            btnCreateAccount.Margin = new Padding(2);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(153, 41);
            btnCreateAccount.TabIndex = 4;
            btnCreateAccount.Text = "Create account";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(504, 477);
            Controls.Add(btnCreateAccount);
            Controls.Add(lblEmail);
            Controls.Add(textBox1);
            Controls.Add(lblSignInWith);
            Controls.Add(btnNext);
            Margin = new Padding(2);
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