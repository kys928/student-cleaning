namespace General_Layout
{
    partial class UserAccountForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserAccountForm));
            btnLogOut = new Button();
            pictureBox1 = new PictureBox();
            lblName = new Label();
            lblLastName = new Label();
            lblMail = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.PowderBlue;
            btnLogOut.Location = new Point(206, 456);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(112, 34);
            btnLogOut.TabIndex = 0;
            btnLogOut.Text = "Log out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(188, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(159, 153);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(51, 227);
            lblName.Name = "lblName";
            lblName.Size = new Size(82, 30);
            lblName.TabIndex = 2;
            lblName.Text = "Name: ";
            lblName.Click += lblName_Click;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 11F);
            lblLastName.Location = new Point(51, 296);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(121, 30);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last name: ";
            lblLastName.Click += label2_Click;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Font = new Font("Segoe UI", 11F);
            lblMail.Location = new Point(51, 364);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(84, 30);
            lblMail.TabIndex = 4;
            lblMail.Text = "E-mail: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(447, 227);
            label1.Name = "label1";
            label1.Size = new Size(68, 30);
            label1.TabIndex = 5;
            label1.Text = "David";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(431, 296);
            label2.Name = "label2";
            label2.Size = new Size(84, 30);
            label2.TabIndex = 6;
            label2.Text = "Dulovič";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(251, 364);
            label3.Name = "label3";
            label3.Size = new Size(264, 30);
            label3.TabIndex = 7;
            label3.Text = "555679@student.fontys.nl";
            // 
            // UserAccountForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleVioletRed;
            ClientSize = new Size(554, 502);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblMail);
            Controls.Add(lblLastName);
            Controls.Add(lblName);
            Controls.Add(pictureBox1);
            Controls.Add(btnLogOut);
            Name = "UserAccountForm";
            Text = "UserAccountForm";
            Load += UserAccountForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogOut;
        private PictureBox pictureBox1;
        private Label lblName;
        private Label lblLastName;
        private Label lblMail;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}