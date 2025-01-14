using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Syncfusion.Windows.Forms.TabBar;

namespace General_Layout
{
    public partial class CleaningForm : Form
    {
        private TaskManager taskManager;
        private List<User> users;

        public CleaningForm(TaskManager taskManager, List<User> users)
        {
            InitializeComponent();
            this.taskManager = taskManager;
            this.users = users;
            cleaningCB.DataSource = users;
            cleaningCB.DisplayMember = "Name";
            cleaningCB.ValueMember = "UserID";
            //btnSubmit.Click += BtnSubmit_Click;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Define gradient colors
            Color startColor = Color.Red;
            Color endColor = Color.Yellow;

            // Create a LinearGradientBrush for the form background
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            if (textBox1 != null)
            {
                Rectangle borderRectangle = new Rectangle(textBox1.Location.X - 1, textBox1.Location.Y - 1,
                                                          textBox1.Width + 2, textBox1.Height + 2);
                using (Pen borderPen = new Pen(Color.Black, 3)) // Customize border color and thickness
                {
                    e.Graphics.DrawRectangle(borderPen, borderRectangle);
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblCleaning_Click(object sender, EventArgs e)
        {

        }

        private void CleaningForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = CleaningDatePicker.Value.Date;
            string description = textBox1.Text;
            User selectedUser = cleaningCB.SelectedItem as User;

            if (string.IsNullOrWhiteSpace(description) || selectedUser == null)
            {
                MessageBox.Show("Please write a description and select a user!");
                return;
            }

            var task = new Task(1, "Cleaning", description, selectedDate, null, 0, false, selectedUser);
            MessageBox.Show($"The task for {selectedUser.Name} added successfully!");
            taskManager.AddTask(task);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

