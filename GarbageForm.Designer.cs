namespace General_Layout
{
    partial class GarbageForm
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
            GarbageDatePicker = new DateTimePicker();
            textBox1 = new TextBox();
            lblGarbage = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            label1 = new Label();
            garbageCB = new ComboBox();
            SuspendLayout();
            // 
            // GarbageDatePicker
            // 
            GarbageDatePicker.CalendarForeColor = Color.IndianRed;
            GarbageDatePicker.Location = new Point(406, 156);
            GarbageDatePicker.Margin = new Padding(2);
            GarbageDatePicker.Name = "GarbageDatePicker";
            GarbageDatePicker.Size = new Size(322, 31);
            GarbageDatePicker.TabIndex = 0;
            GarbageDatePicker.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Gainsboro;
            textBox1.Location = new Point(22, 64);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(373, 359);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // lblGarbage
            // 
            lblGarbage.AutoSize = true;
            lblGarbage.BackColor = Color.Transparent;
            lblGarbage.Font = new Font("Snap ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGarbage.ForeColor = Color.Snow;
            lblGarbage.Location = new Point(22, 30);
            lblGarbage.Margin = new Padding(2, 0, 2, 0);
            lblGarbage.Name = "lblGarbage";
            lblGarbage.Size = new Size(176, 29);
            lblGarbage.TabIndex = 2;
            lblGarbage.Text = "Description: ";
            lblGarbage.Click += lblGarbage_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.SandyBrown;
            btnSubmit.Font = new Font("Snap ITC", 9F);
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
            btnCancel.BackColor = Color.SandyBrown;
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
            // garbageCB
            // 
            garbageCB.FormattingEnabled = true;
            garbageCB.Location = new Point(406, 192);
            garbageCB.Name = "garbageCB";
            garbageCB.Size = new Size(182, 33);
            garbageCB.TabIndex = 6;
            // 
            // GarbageForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(742, 456);
            Controls.Add(garbageCB);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblGarbage);
            Controls.Add(textBox1);
            Controls.Add(GarbageDatePicker);
            Margin = new Padding(2);
            Name = "GarbageForm";
            Text = "GarbageForm";
            Load += GarbageForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker GarbageDatePicker;
        private TextBox textBox1;
        private Label lblGarbage;
        private Button btnSubmit;
        private Button btnCancel;
        private Label label1;
        private ComboBox garbageCB;
    }
}