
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
            //pictureUser = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureVerification).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureMoneyJar).BeginInit();
            //((System.ComponentModel.ISupportInitialize)acceptButton).BeginInit();
            SuspendLayout();
            // 
            // pictureVerification
            // 
            pictureVerification.BackColor = Color.Transparent;
            pictureVerification.Cursor = Cursors.Hand;
            pictureVerification.Image = (Image)resources.GetObject("pictureVerification.Image");
            pictureVerification.Location = new Point(1426, 790);
            pictureVerification.Margin = new Padding(2);
            pictureVerification.Name = "pictureVerification";
            pictureVerification.Size = new Size(634, 564);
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
            pictureMoneyJar.Location = new Point(428, 822);
            pictureMoneyJar.Margin = new Padding(2);
            pictureMoneyJar.Name = "pictureMoneyJar";
            pictureMoneyJar.Size = new Size(451, 564);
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
            lblSWAST.Location = new Point(132, 161);
            lblSWAST.Margin = new Padding(2, 0, 2, 0);
            lblSWAST.Name = "lblSWAST";
            lblSWAST.Size = new Size(500, 150);
            lblSWAST.TabIndex = 10;
            lblSWAST.Text = "SWAST";
            // 
            // pictureUser
            // 
            //pictureUser.BackColor = Color.Transparent;
            //pictureUser.Image = (Image)resources.GetObject("pictureUser.Image");
            //pictureUser.Location = new Point(2156, 138);
            //pictureUser.Margin = new Padding(2);
            //pictureUser.Name = "pictureUser";
            //pictureUser.Size = new Size(135, 135);
            //pictureUser.TabIndex = 12;
            //pictureUser.TabStop = false;
            //pictureUser.Click += pictureUser_Click;

            //acceptButton.AutoSize = true;
            //acceptButton.BackColor = Color.LimeGreen;
            //acceptButton.Font

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(1284, 761);
            //Controls.Add(pictureUser);
            Controls.Add(lblSWAST);
            Controls.Add(pictureMoneyJar);
            Controls.Add(pictureVerification);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "SWAST";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureVerification).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureMoneyJar).EndInit();
            //((System.ComponentModel.ISupportInitialize)pictureUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        //private void sfbtnGroceries_Click(object sender, EventArgs e)
        //{

        //}

        #endregion
        private PictureBox pictureVerification;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureMoneyJar;
        private Label lblSWAST;
        //private PictureBox pictureUser;
        //private Syncfusion.WinForms.Controls.SfButton sfbtnGroceries;
    }
}
