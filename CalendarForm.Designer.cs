namespace General_Layout
{
    partial class CalendarForm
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
            Calendar = new MonthCalendar();
            label1 = new Label();
            SuspendLayout();
            // 
            // Calendar
            // 
            Calendar.BackColor = Color.Indigo;
            Calendar.CalendarDimensions = new Size(2, 2);
            Calendar.ForeColor = Color.LightCoral;
            Calendar.Location = new Point(158, 85);
            Calendar.Margin = new Padding(7);
            Calendar.Name = "Calendar";
            Calendar.RightToLeft = RightToLeft.No;
            Calendar.TabIndex = 0;
            Calendar.TitleBackColor = SystemColors.ActiveBorder;
            Calendar.TrailingForeColor = Color.LightCoral;
            Calendar.DateChanged += Calendar_DateChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Snap ITC", 14F);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(319, 47);
            label1.Name = "label1";
            label1.Size = new Size(221, 31);
            label1.TabIndex = 1;
            label1.Text = "Date for Tasks";
            // 
            // CalendarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(864, 559);
            Controls.Add(label1);
            Controls.Add(Calendar);
            Margin = new Padding(2);
            Name = "CalendarForm";
            Text = "CalendarForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MonthCalendar Calendar;
        private Label label1;
    }
}