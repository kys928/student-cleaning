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

namespace General_Layout
{
    public partial class CalendarForm : Form
    {
        private TaskManager taskManager;

        public CalendarForm(TaskManager taskManager)
        {
            InitializeComponent();
            this.taskManager = taskManager;

            generalCalendar.DateSelected += GeneralCalendar_DateSelected;

            SyncBoldedDates();
        }
        private void SyncBoldedDates()
        {
            // Get the bolded dates from the TaskManager
            var boldedDates = taskManager.GetBoldedDates();

            // Clear previously bolded dates and add new ones
            generalCalendar.RemoveAllBoldedDates();
            foreach (var date in boldedDates)
            {
                generalCalendar.AddBoldedDate(date);
            }

            // Refresh the calendar to reflect changes
            generalCalendar.UpdateBoldedDates();
        }


        private void GeneralCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            // Get the selected date
            DateTime selectedDate = generalCalendar.SelectionStart;

            // Ask TaskManager for tasks on the selected date
            var tasks = taskManager.GetTasksForDate(selectedDate);

            // Display tasks or a message if no tasks exist
            if (tasks.Count > 0)
            {
                string message = $"Tasks for {selectedDate.ToShortDateString()}:\n";
                foreach (var task in tasks)
                {
                    string assignedUserName;
                    if (task.AssignedUser != null)
                    {
                        assignedUserName = task.AssignedUser.Name;
                    }
                    else
                    {
                        assignedUserName = "No one";
                    }

                    message += $"- {task.description} (Assigned to: {assignedUserName})\n";
                }
                MessageBox.Show(message, "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No tasks for {selectedDate.ToShortDateString()}.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Define gradient colors
            Color startColor = Color.Red;
            Color endColor = Color.DeepSkyBlue;

            // Create a LinearGradientBrush for the form background
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    
    }

}
