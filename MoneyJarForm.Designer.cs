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
            numUPD.ForeColor = Color.Black;
            numUPD.Location = new Point(155, 218);
            numUPD.Margin = new Padding(2);
            numUPD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numUPD.Name = "numUPD";
            numUPD.Size = new Size(144, 27);
            numUPD.TabIndex = 0;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.OliveDrab;
            btnWithdraw.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnWithdraw.ForeColor = Color.Snow;
            btnWithdraw.Location = new Point(98, 304);
            btnWithdraw.Margin = new Padding(2);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(109, 41);
            btnWithdraw.TabIndex = 1;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.OliveDrab;
            btnDeposit.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeposit.ForeColor = Color.Snow;
            btnDeposit.Location = new Point(248, 304);
            btnDeposit.Margin = new Padding(2);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(109, 41);
            btnDeposit.TabIndex = 2;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // lblMnyJar
            // 
            lblMnyJar.AutoSize = true;
            lblMnyJar.BackColor = Color.Transparent;
            lblMnyJar.Font = new Font("Showcard Gothic", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMnyJar.ForeColor = Color.Snow;
            lblMnyJar.Location = new Point(125, 74);
            lblMnyJar.Margin = new Padding(2, 0, 2, 0);
            lblMnyJar.Name = "lblMnyJar";
            lblMnyJar.Size = new Size(204, 43);
            lblMnyJar.TabIndex = 3;
            lblMnyJar.Text = "Money Jar";
            lblMnyJar.Click += lblMnyJar_Click;
            // 
            // MoneyJarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(450, 460);
            Controls.Add(lblMnyJar);
            Controls.Add(btnDeposit);
            Controls.Add(btnWithdraw);
            Controls.Add(numUPD);
            Margin = new Padding(2);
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