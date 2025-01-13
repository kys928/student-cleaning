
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
            //btnSignOut = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureVerification).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureMoneyJar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureUser).BeginInit();
            SuspendLayout();
            // 
            // btnCleaning
            // 
            //btnCleaning.BackColor = Color.DeepPink;
            //btnCleaning.Location = new Point(199, 128);
            //btnCleaning.Name = "btnCleaning";
            //btnCleaning.Size = new Size(112, 34);
            //btnCleaning.TabIndex = 1;
            //btnCleaning.Text = "Cleaning";
            //btnCleaning.UseVisualStyleBackColor = false;
            //btnCleaning.Click += btnCleaning_Click;
            //// 
            //// btnGarbage
            //// 
            //btnGarbage.BackColor = Color.SlateBlue;
            //btnGarbage.Location = new Point(368, 128);
            //btnGarbage.Name = "btnGarbage";
            //btnGarbage.Size = new Size(112, 34);
            //btnGarbage.TabIndex = 2;
            //btnGarbage.Text = "Garbage";
            //btnGarbage.UseVisualStyleBackColor = false;
            //btnGarbage.Click += btnGarbage_Click;
            //// 
            //// btnParties
            //// 
            //btnParties.BackColor = Color.MediumOrchid;
            //btnParties.Location = new Point(540, 128);
            //btnParties.Name = "btnParties";
            //btnParties.Size = new Size(112, 34);
            //btnParties.TabIndex = 3;
            //btnParties.Text = "Parties";
            //btnParties.UseVisualStyleBackColor = false;
            //btnParties.Click += btnParties_Click;
            //// 
            //// btnCalendar
            //// 
            //btnCalendar.BackColor = Color.Pink;
            //btnCalendar.Location = new Point(698, 128);
            //btnCalendar.Name = "btnCalendar";
            //btnCalendar.Size = new Size(154, 34);
            //btnCalendar.TabIndex = 4;
            //btnCalendar.Text = "Calendar";
            //btnCalendar.UseVisualStyleBackColor = false;
            //btnCalendar.Click += btnCalendar_Click;
            //// 
            //// btnSignin
            //// 
            //btnSignin.BackColor = Color.Violet;
            //btnSignin.Location = new Point(649, 29);
            //btnSignin.Name = "btnSignin";
            //btnSignin.Size = new Size(123, 42);
            //btnSignin.TabIndex = 5;
            //btnSignin.Text = "Sign in";
            //btnSignin.UseVisualStyleBackColor = false;
            //btnSignin.Click += btnLogin_Click;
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
            //lblSWAST.Click += lblSWAST_Click;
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
            // btnSignOut
            // 
            //btnSignOut.Location = new Point(812, 35);
            //btnSignOut.Name = "btnSignOut";
            //btnSignOut.Size = new Size(115, 41);
            //btnSignOut.TabIndex = 13;
            //btnSignOut.Text = "Sign out";
            //btnSignOut.UseVisualStyleBackColor = true;
            //btnSignOut.Click += btnSignOut_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(1027, 609);
            //Controls.Add(btnSignOut);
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

        //private void sfbtnGroceries_Click(object sender, EventArgs e)
        //{

        //}

#endregion
        private PictureBox pictureVerification;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureMoneyJar;
        private Label lblSWAST;
        private PictureBox pictureUser;
        private Syncfusion.WinForms.Controls.SfButton sfbtnGroceries;
    }
}
