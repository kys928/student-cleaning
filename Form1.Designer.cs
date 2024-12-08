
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
            btnCleaning = new Button();
            btnGarbage = new Button();
            btnParties = new Button();
            btnCalendar = new Button();
            btnSignin = new Button();
            pictureVerification = new PictureBox();
            openFileDialog1 = new OpenFileDialog();
            pictureMoneyJar = new PictureBox();
            btnAccept = new Button();
            btnDecline = new Button();
            lblSWAST = new Label();
            btnComplaint = new Button();
            pictureUser = new PictureBox();
            sfbtnGroceries = new Syncfusion.WinForms.Controls.SfButton();
            ((System.ComponentModel.ISupportInitialize)pictureVerification).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureMoneyJar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureUser).BeginInit();
            SuspendLayout();
            // 
            // btnCleaning
            // 
            btnCleaning.BackColor = Color.DeepPink;
            btnCleaning.Location = new Point(199, 128);
            btnCleaning.Name = "btnCleaning";
            btnCleaning.Size = new Size(112, 34);
            btnCleaning.TabIndex = 1;
            btnCleaning.Text = "Cleaning";
            btnCleaning.UseVisualStyleBackColor = false;
            btnCleaning.Click += btnCleaning_Click;
            // 
            // btnGarbage
            // 
            btnGarbage.BackColor = Color.SlateBlue;
            btnGarbage.Location = new Point(368, 128);
            btnGarbage.Name = "btnGarbage";
            btnGarbage.Size = new Size(112, 34);
            btnGarbage.TabIndex = 2;
            btnGarbage.Text = "Garbage";
            btnGarbage.UseVisualStyleBackColor = false;
            btnGarbage.Click += btnGarbage_Click;
            // 
            // btnParties
            // 
            btnParties.BackColor = Color.MediumOrchid;
            btnParties.Location = new Point(540, 128);
            btnParties.Name = "btnParties";
            btnParties.Size = new Size(112, 34);
            btnParties.TabIndex = 3;
            btnParties.Text = "Parties";
            btnParties.UseVisualStyleBackColor = false;
            btnParties.Click += btnParties_Click;
            // 
            // btnCalendar
            // 
            btnCalendar.BackColor = Color.Pink;
            btnCalendar.Location = new Point(698, 128);
            btnCalendar.Name = "btnCalendar";
            btnCalendar.Size = new Size(154, 34);
            btnCalendar.TabIndex = 4;
            btnCalendar.Text = "Calendar";
            btnCalendar.UseVisualStyleBackColor = false;
            btnCalendar.Click += btnCalendar_Click;
            // 
            // btnSignin
            // 
            btnSignin.BackColor = Color.Violet;
            btnSignin.Location = new Point(819, 24);
            btnSignin.Name = "btnSignin";
            btnSignin.Size = new Size(123, 42);
            btnSignin.TabIndex = 5;
            btnSignin.Text = "Sign in";
            btnSignin.UseVisualStyleBackColor = false;
            btnSignin.Click += btnLogin_Click;
            // 
            // pictureVerification
            // 
            pictureVerification.BorderStyle = BorderStyle.Fixed3D;
            pictureVerification.Cursor = Cursors.Hand;
            pictureVerification.Image = (Image)resources.GetObject("pictureVerification.Image");
            pictureVerification.Location = new Point(626, 206);
            pictureVerification.Name = "pictureVerification";
            pictureVerification.Size = new Size(358, 297);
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
            pictureMoneyJar.Cursor = Cursors.Hand;
            pictureMoneyJar.Image = (Image)resources.GetObject("pictureMoneyJar.Image");
            pictureMoneyJar.Location = new Point(93, 216);
            pictureMoneyJar.Name = "pictureMoneyJar";
            pictureMoneyJar.Size = new Size(303, 345);
            pictureMoneyJar.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureMoneyJar.TabIndex = 7;
            pictureMoneyJar.TabStop = false;
            pictureMoneyJar.Click += pictureMoneyJar_Click;
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.GreenYellow;
            btnAccept.Location = new Point(649, 527);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(130, 34);
            btnAccept.TabIndex = 8;
            btnAccept.Text = "Accept";
            btnAccept.UseVisualStyleBackColor = false;
            btnAccept.Click += btnAccept_Click;
            // 
            // btnDecline
            // 
            btnDecline.BackColor = Color.Crimson;
            btnDecline.Location = new Point(836, 527);
            btnDecline.Name = "btnDecline";
            btnDecline.Size = new Size(132, 34);
            btnDecline.TabIndex = 9;
            btnDecline.Text = "Decline";
            btnDecline.UseVisualStyleBackColor = false;
            btnDecline.Click += btnDecline_Click;
            // 
            // lblSWAST
            // 
            lblSWAST.AutoSize = true;
            lblSWAST.BackColor = Color.LightSalmon;
            lblSWAST.Font = new Font("Snap ITC", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSWAST.Location = new Point(34, 35);
            lblSWAST.Name = "lblSWAST";
            lblSWAST.Size = new Size(194, 51);
            lblSWAST.TabIndex = 10;
            lblSWAST.Text = "SWAST";
            // 
            // btnComplaint
            // 
            btnComplaint.BackColor = Color.Fuchsia;
            btnComplaint.BackgroundImageLayout = ImageLayout.None;
            btnComplaint.Location = new Point(891, 128);
            btnComplaint.Name = "btnComplaint";
            btnComplaint.Size = new Size(124, 34);
            btnComplaint.TabIndex = 11;
            btnComplaint.Text = "Complaint";
            btnComplaint.UseVisualStyleBackColor = false;
            btnComplaint.Click += btnComplaint_Click;
            // 
            // pictureUser
            // 
            pictureUser.Image = (Image)resources.GetObject("pictureUser.Image");
            pictureUser.Location = new Point(962, 24);
            pictureUser.Name = "pictureUser";
            pictureUser.Size = new Size(53, 52);
            pictureUser.TabIndex = 12;
            pictureUser.TabStop = false;
            pictureUser.Click += pictureUser_Click;
            // 
            // sfbtnGroceries
            // 
            sfbtnGroceries.BackColor = Color.FromArgb(192, 192, 0);
            sfbtnGroceries.Font = new Font("Segoe UI Semibold", 9F);
            sfbtnGroceries.ForeColor = Color.Black;
            sfbtnGroceries.Location = new Point(34, 128);
            sfbtnGroceries.Name = "sfbtnGroceries";
            sfbtnGroceries.Size = new Size(109, 39);
            sfbtnGroceries.Style.BackColor = Color.FromArgb(192, 192, 0);
            sfbtnGroceries.Style.ForeColor = Color.Black;
            sfbtnGroceries.TabIndex = 13;
            sfbtnGroceries.Text = "Groceries";
            sfbtnGroceries.UseVisualStyleBackColor = false;
            sfbtnGroceries.Click += sfbtnGroceries_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(1027, 609);
            Controls.Add(sfbtnGroceries);
            Controls.Add(pictureUser);
            Controls.Add(btnComplaint);
            Controls.Add(lblSWAST);
            Controls.Add(btnDecline);
            Controls.Add(btnAccept);
            Controls.Add(pictureMoneyJar);
            Controls.Add(pictureVerification);
            Controls.Add(btnSignin);
            Controls.Add(btnCalendar);
            Controls.Add(btnParties);
            Controls.Add(btnGarbage);
            Controls.Add(btnCleaning);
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
        private Button btnCleaning;
        private Button btnGarbage;
        private Button btnParties;
        private Button btnCalendar;
        private Button btnSignin;
        private PictureBox pictureVerification;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureMoneyJar;
        private Button btnAccept;
        private Button btnDecline;
        private Label lblSWAST;
        private Button btnComplaint;
        private PictureBox pictureUser;
        private Syncfusion.WinForms.Controls.SfButton sfbtnGroceries;
    }
}
