using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General_Layout
{
    public class TaskManager
    {
        private Dictionary<DateTime, List<Task>> tasksByDate = new Dictionary<DateTime, List<Task>>();
        private MonthCalendar generalCalendar;
        private SaveDataCalender saveDataCalender;
        public TaskManager(MonthCalendar calendar, SaveDataCalender saveDataCalender)
        {
            generalCalendar = calendar;
            this.saveDataCalender = saveDataCalender;
            generalCalendar.DateSelected += GeneralCalendar_DateSelected;
        }
        public void AddTask(Task task)
        {

            if (!tasksByDate.ContainsKey(task.date))
            {
                tasksByDate[task.date] = new List<Task>();
            }
            tasksByDate[task.date].Add(task); // Add task only once
            saveDataCalender.AddTask(task.date, task.description, task.AssignedUser?.Name ?? "No one");

            SyncCalendar(); // Update bold dates
        }
        public void LoadTasks()
        {
            var tasks = saveDataCalender.LoadTasks();
            foreach (var task in tasks)
            {
                if (!tasksByDate.ContainsKey(task.date))
                {
                    tasksByDate[task.date] = new List<Task>();
                }
                tasksByDate[task.date].Add(task);
            }

            SyncCalendar();
        }
        public void SyncCalendar()
        {
            List<DateTime> boldDates = new List<DateTime>();
            foreach (DateTime date in tasksByDate.Keys)
            {
                boldDates.Add(date);
            }
            
                generalCalendar.BoldedDates = tasksByDate.Keys.ToArray();
                generalCalendar.UpdateBoldedDates(); // Ensure calendar updates the display
            
        }
        
        private void GeneralCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime selectedDate = generalCalendar.SelectionStart;

            if (tasksByDate.ContainsKey(selectedDate))
            {
                string message = $"Tasks for {selectedDate.ToShortDateString()}:\n";
                foreach (var task in tasksByDate[selectedDate])
                {
                    string assignedUserName = task.AssignedUser != null ? task.AssignedUser.Name : "No one";
                    message += $"- {task.description} (Assigned to: {assignedUserName})\n";
                }
                MessageBox.Show(message);
            }
            else
            {
                MessageBox.Show("No tasks for this date.");
            }
        }
        public MonthCalendar GetCalendar()
        {
            return generalCalendar; 
        }

        public List<Task> GetTasksForDate(DateTime date)
        {
            if (tasksByDate.ContainsKey(date))
            {
                return tasksByDate[date];
            }

            return new List<Task>(); // Return empty list if no tasks exist
        }
        public List<DateTime> GetBoldedDates()
        {
            return tasksByDate.Keys.ToList(); // Return all dates that have tasks
        }
    }
}
