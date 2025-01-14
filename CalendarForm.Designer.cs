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
            generalCalendar = new MonthCalendar();
            label1 = new Label();
            SuspendLayout();
            // 
            // generalCalendar
            // 
            generalCalendar.BackColor = Color.Indigo;
            generalCalendar.CalendarDimensions = new Size(2, 2);
            generalCalendar.ForeColor = Color.LightCoral;
            generalCalendar.Location = new Point(198, 106);
            generalCalendar.Name = "generalCalendar";
            generalCalendar.RightToLeft = RightToLeft.No;
            generalCalendar.TabIndex = 0;
            generalCalendar.TitleBackColor = SystemColors.ActiveBorder;
            generalCalendar.TrailingForeColor = Color.LightCoral;
            //generalCalendar.DateChanged += Calendar_DateChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Snap ITC", 14F);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(399, 59);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(256, 36);
            label1.TabIndex = 1;
            label1.Text = "Date for Tasks";
            // 
            // CalendarForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 699);
            Controls.Add(label1);
            Controls.Add(generalCalendar);
            Margin = new Padding(2);
            Name = "CalendarForm";
            Text = "CalendarForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MonthCalendar generalCalendar;
        private Label label1;
    }
}