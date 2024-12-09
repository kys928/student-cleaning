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
            SuspendLayout();
            // 
            // Calendar
            // 
            Calendar.BackColor = Color.Indigo;
            Calendar.CalendarDimensions = new Size(2, 2);
            Calendar.ForeColor = Color.LightCoral;
            Calendar.Location = new Point(4, 1);
            Calendar.Name = "Calendar";
            Calendar.RightToLeft = RightToLeft.No;
            Calendar.TabIndex = 0;
            Calendar.TitleBackColor = SystemColors.ActiveBorder;
            Calendar.TrailingForeColor = Color.LightCoral;
            Calendar.DateChanged += Calendar_DateChanged;
            // 
            // CalendarForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(635, 483);
            Controls.Add(Calendar);
            Name = "CalendarForm";
            Text = "CalendarForm";
            ResumeLayout(false);
        }

        #endregion

        private MonthCalendar Calendar;
    }
}