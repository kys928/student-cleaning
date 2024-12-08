namespace General_Layout
{
    partial class MoneyJarForm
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
            numUPD = new NumericUpDown();
            btnWithdraw = new Button();
            btnDeposit = new Button();
            lblMnyJar = new Label();
            ((System.ComponentModel.ISupportInitialize)numUPD).BeginInit();
            SuspendLayout();
            // 
            // numUPD
            // 
            numUPD.BackColor = Color.GhostWhite;
            numUPD.ForeColor = Color.HotPink;
            numUPD.Location = new Point(122, 176);
            numUPD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numUPD.Name = "numUPD";
            numUPD.Size = new Size(180, 31);
            numUPD.TabIndex = 0;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.GhostWhite;
            btnWithdraw.ForeColor = Color.HotPink;
            btnWithdraw.Location = new Point(58, 297);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(112, 34);
            btnWithdraw.TabIndex = 1;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.GhostWhite;
            btnDeposit.ForeColor = Color.HotPink;
            btnDeposit.Location = new Point(264, 297);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(112, 34);
            btnDeposit.TabIndex = 2;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // lblMnyJar
            // 
            lblMnyJar.AutoSize = true;
            lblMnyJar.Font = new Font("Showcard Gothic", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMnyJar.Location = new Point(96, 42);
            lblMnyJar.Name = "lblMnyJar";
            lblMnyJar.Size = new Size(236, 50);
            lblMnyJar.TabIndex = 3;
            lblMnyJar.Text = "Money Jar";
            lblMnyJar.Click += lblMnyJar_Click;
            // 
            // MoneyJarForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(447, 418);
            Controls.Add(lblMnyJar);
            Controls.Add(btnDeposit);
            Controls.Add(btnWithdraw);
            Controls.Add(numUPD);
            Name = "MoneyJarForm";
            Text = "MoneyJarForm";
            Load += MoneyJarForm_Load;
            ((System.ComponentModel.ISupportInitialize)numUPD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numUPD;
        private Button btnWithdraw;
        private Button btnDeposit;
        private Label lblMnyJar;
    }
}