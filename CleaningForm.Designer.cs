namespace General_Layout
{
    partial class CleaningForm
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
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            lblCleaning = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = SystemColors.ActiveBorder;
            dateTimePicker1.CalendarMonthBackground = Color.LightPink;
            dateTimePicker1.CalendarTitleBackColor = Color.Maroon;
            dateTimePicker1.CalendarTrailingForeColor = SystemColors.Desktop;
            dateTimePicker1.Location = new Point(325, 125);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(258, 27);
            dateTimePicker1.TabIndex = 0;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Info;
            textBox1.Location = new Point(18, 51);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(299, 288);
            textBox1.TabIndex = 1;
            // 
            // lblCleaning
            // 
            lblCleaning.AutoSize = true;
            lblCleaning.BackColor = Color.Transparent;
            lblCleaning.Font = new Font("Snap ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCleaning.ForeColor = Color.White;
            lblCleaning.Location = new Point(18, 25);
            lblCleaning.Margin = new Padding(2, 0, 2, 0);
            lblCleaning.Name = "lblCleaning";
            lblCleaning.Size = new Size(142, 24);
            lblCleaning.TabIndex = 2;
            lblCleaning.Text = "Description: ";
            lblCleaning.Click += lblCleaning_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(192, 64, 0);
            btnSubmit.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.Snow;
            btnSubmit.Location = new Point(474, 260);
            btnSubmit.Margin = new Padding(2);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(109, 41);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(192, 64, 0);
            btnCancel.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Snow;
            btnCancel.Location = new Point(335, 260);
            btnCancel.Margin = new Padding(2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(109, 41);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(377, 71);
            label1.Name = "label1";
            label1.Size = new Size(161, 27);
            label1.TabIndex = 5;
            label1.Text = "Date of Task";
            // 
            // CleaningForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleVioletRed;
            ClientSize = new Size(594, 365);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblCleaning);
            Controls.Add(textBox1);
            Controls.Add(dateTimePicker1);
            Margin = new Padding(2);
            Name = "CleaningForm";
            Text = "CleaningForm";
            Load += CleaningForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private Label lblCleaning;
        private Button btnSubmit;
        private Button btnCancel;
        private Label label1;
    }
}