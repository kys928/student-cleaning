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
            CleaningDatePicker = new DateTimePicker();
            textBox1 = new TextBox();
            lblCleaning = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            label1 = new Label();
            cleaningCB = new ComboBox();
            SuspendLayout();
            // 
            // CleaningDatePicker
            // 
            CleaningDatePicker.CalendarForeColor = SystemColors.ActiveBorder;
            CleaningDatePicker.CalendarMonthBackground = Color.LightPink;
            CleaningDatePicker.CalendarTitleBackColor = Color.Maroon;
            CleaningDatePicker.CalendarTrailingForeColor = SystemColors.Desktop;
            CleaningDatePicker.Location = new Point(406, 156);
            CleaningDatePicker.Margin = new Padding(2);
            CleaningDatePicker.Name = "CleaningDatePicker";
            CleaningDatePicker.Size = new Size(322, 31);
            CleaningDatePicker.TabIndex = 0;
            CleaningDatePicker.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Info;
            textBox1.Location = new Point(22, 64);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(373, 359);
            textBox1.TabIndex = 1;
            // 
            // lblCleaning
            // 
            lblCleaning.AutoSize = true;
            lblCleaning.BackColor = Color.Transparent;
            lblCleaning.Font = new Font("Snap ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCleaning.ForeColor = Color.White;
            lblCleaning.Location = new Point(22, 31);
            lblCleaning.Margin = new Padding(2, 0, 2, 0);
            lblCleaning.Name = "lblCleaning";
            lblCleaning.Size = new Size(176, 29);
            lblCleaning.TabIndex = 2;
            lblCleaning.Text = "Description: ";
            lblCleaning.Click += lblCleaning_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(192, 64, 0);
            btnSubmit.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.Snow;
            btnSubmit.Location = new Point(592, 325);
            btnSubmit.Margin = new Padding(2);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(136, 51);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(192, 64, 0);
            btnCancel.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Snow;
            btnCancel.Location = new Point(419, 325);
            btnCancel.Margin = new Padding(2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 51);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(471, 89);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(192, 31);
            label1.TabIndex = 5;
            label1.Text = "Date of Task";
            // 
            // cleaningCB
            // 
            cleaningCB.FormattingEnabled = true;
            cleaningCB.Location = new Point(406, 203);
            cleaningCB.Name = "cleaningCB";
            cleaningCB.Size = new Size(182, 33);
            cleaningCB.TabIndex = 6;
            // 
            // CleaningForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleVioletRed;
            ClientSize = new Size(742, 456);
            Controls.Add(cleaningCB);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblCleaning);
            Controls.Add(textBox1);
            Controls.Add(CleaningDatePicker);
            Margin = new Padding(2);
            Name = "CleaningForm";
            Text = "CleaningForm";
            Load += CleaningForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker CleaningDatePicker;
        private TextBox textBox1;
        private Label lblCleaning;
        private Button btnSubmit;
        private Button btnCancel;
        private Label label1;
        private ComboBox cleaningCB;
    }
}