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
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = SystemColors.ActiveBorder;
            dateTimePicker1.CalendarMonthBackground = Color.LightPink;
            dateTimePicker1.CalendarTitleBackColor = Color.Maroon;
            dateTimePicker1.CalendarTrailingForeColor = SystemColors.Desktop;
            dateTimePicker1.Location = new Point(24, 39);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(319, 31);
            dateTimePicker1.TabIndex = 0;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Info;
            textBox1.Location = new Point(24, 125);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(319, 256);
            textBox1.TabIndex = 1;
            // 
            // lblCleaning
            // 
            lblCleaning.AutoSize = true;
            lblCleaning.ForeColor = Color.White;
            lblCleaning.Location = new Point(24, 95);
            lblCleaning.Name = "lblCleaning";
            lblCleaning.Size = new Size(111, 25);
            lblCleaning.TabIndex = 2;
            lblCleaning.Text = "Description: ";
            lblCleaning.Click += lblCleaning_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.LightPink;
            btnSubmit.Location = new Point(231, 404);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 34);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightPink;
            btnCancel.Location = new Point(24, 404);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // CleaningForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleVioletRed;
            ClientSize = new Size(377, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblCleaning);
            Controls.Add(textBox1);
            Controls.Add(dateTimePicker1);
            Name = "CleaningForm";
            Text = "CleaningForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private Label lblCleaning;
        private Button btnSubmit;
        private Button btnCancel;
    }
}