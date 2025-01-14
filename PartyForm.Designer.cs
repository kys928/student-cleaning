namespace General_Layout
{
    partial class PartyForm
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
            PartyDatePicker = new DateTimePicker();
            textBox1 = new TextBox();
            lblParty = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // PartyDatePicker
            // 
            PartyDatePicker.Location = new Point(406, 156);
            PartyDatePicker.Margin = new Padding(2);
            PartyDatePicker.Name = "PartyDatePicker";
            PartyDatePicker.Size = new Size(322, 31);
            PartyDatePicker.TabIndex = 0;
            PartyDatePicker.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.LightGoldenrodYellow;
            textBox1.Location = new Point(22, 64);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(373, 359);
            textBox1.TabIndex = 1;
            // 
            // lblParty
            // 
            lblParty.AutoSize = true;
            lblParty.BackColor = Color.Transparent;
            lblParty.Font = new Font("Snap ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblParty.ForeColor = Color.Snow;
            lblParty.Location = new Point(22, 30);
            lblParty.Margin = new Padding(2, 0, 2, 0);
            lblParty.Name = "lblParty";
            lblParty.Size = new Size(176, 29);
            lblParty.TabIndex = 2;
            lblParty.Text = "Description: ";
            lblParty.Click += lblParty_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.SkyBlue;
            btnSubmit.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.Snow;
            btnSubmit.Location = new Point(592, 325);
            btnSubmit.Margin = new Padding(2);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(136, 51);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.SkyBlue;
            btnCancel.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Snow;
            btnCancel.Location = new Point(419, 325);
            btnCancel.Margin = new Padding(2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 51);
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
            label1.Location = new Point(471, 89);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(192, 31);
            label1.TabIndex = 5;
            label1.Text = "Date of Task";
            // 
            // PartyForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrchid;
            ClientSize = new Size(742, 456);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblParty);
            Controls.Add(textBox1);
            Controls.Add(PartyDatePicker);
            Margin = new Padding(2);
            Name = "PartyForm";
            Text = "PartyForm";
            Load += PartyForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker PartyDatePicker;
        private TextBox textBox1;
        private Label lblParty;
        private Button btnSubmit;
        private Button btnCancel;
        private Label label1;
    }
}