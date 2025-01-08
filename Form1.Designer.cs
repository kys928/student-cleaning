
namespace General_Layout
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureVerification = new PictureBox();
            openFileDialog1 = new OpenFileDialog();
            pictureMoneyJar = new PictureBox();
            lblSWAST = new Label();
            pictureUser = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureVerification).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureMoneyJar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureUser).BeginInit();
            SuspendLayout();
            // 
            // pictureVerification
            // 
            pictureVerification.BackColor = Color.Transparent;
            pictureVerification.Cursor = Cursors.Hand;
            pictureVerification.Image = (Image)resources.GetObject("pictureVerification.Image");
            pictureVerification.Location = new Point(1141, 632);
            pictureVerification.Margin = new Padding(2);
            pictureVerification.Name = "pictureVerification";
            pictureVerification.Size = new Size(507, 451);
            pictureVerification.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureVerification.TabIndex = 6;
            pictureVerification.TabStop = false;
            pictureVerification.Click += pictureVerification_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureMoneyJar
            // 
            pictureMoneyJar.BackColor = Color.Transparent;
            pictureMoneyJar.Cursor = Cursors.Hand;
            pictureMoneyJar.Image = (Image)resources.GetObject("pictureMoneyJar.Image");
            pictureMoneyJar.Location = new Point(342, 658);
            pictureMoneyJar.Margin = new Padding(2);
            pictureMoneyJar.Name = "pictureMoneyJar";
            pictureMoneyJar.Size = new Size(361, 451);
            pictureMoneyJar.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureMoneyJar.TabIndex = 7;
            pictureMoneyJar.TabStop = false;
            pictureMoneyJar.Click += pictureMoneyJar_Click;
            // 
            // lblSWAST
            // 
            lblSWAST.AutoSize = true;
            lblSWAST.BackColor = Color.Transparent;
            lblSWAST.Font = new Font("Snap ITC", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSWAST.ForeColor = Color.Purple;
            lblSWAST.Location = new Point(106, 129);
            lblSWAST.Margin = new Padding(2, 0, 2, 0);
            lblSWAST.Name = "lblSWAST";
            lblSWAST.Size = new Size(388, 103);
            lblSWAST.TabIndex = 10;
            lblSWAST.Text = "SWAST";
            lblSWAST.Click += lblSWAST_Click;
            // 
            // pictureUser
            // 
            pictureUser.BackColor = Color.Transparent;
            pictureUser.Image = (Image)resources.GetObject("pictureUser.Image");
            pictureUser.Location = new Point(1725, 110);
            pictureUser.Margin = new Padding(2);
            pictureUser.Name = "pictureUser";
            pictureUser.Size = new Size(108, 108);
            pictureUser.TabIndex = 12;
            pictureUser.TabStop = false;
            pictureUser.Click += pictureUser_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Snap ITC", 30F);
            label1.ForeColor = Color.DarkOrchid;
            label1.Location = new Point(872, 285);
            label1.Name = "label1";
            label1.Size = new Size(191, 64);
            label1.TabIndex = 13;
            label1.Text = "Tasks";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Snap ITC", 30F);
            label2.ForeColor = Color.Orchid;
            label2.Location = new Point(357, 592);
            label2.Name = "label2";
            label2.Size = new Size(333, 64);
            label2.TabIndex = 14;
            label2.Text = "Money Jar";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Snap ITC", 30F);
            label3.ForeColor = Color.Orchid;
            label3.Location = new Point(1110, 592);
            label3.Name = "label3";
            label3.Size = new Size(565, 64);
            label3.TabIndex = 15;
            label3.Text = "Photo Verification";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(1924, 1175);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureUser);
            Controls.Add(lblSWAST);
            Controls.Add(pictureMoneyJar);
            Controls.Add(pictureVerification);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "SWAST";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureVerification).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureMoneyJar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void sfbtnGroceries_Click(object sender, EventArgs e)
        {
            
        }

#endregion
        private PictureBox pictureVerification;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureMoneyJar;
        private Label lblSWAST;
        private PictureBox pictureUser;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
