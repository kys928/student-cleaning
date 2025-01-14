using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General_Layout
{
    public class Task
    {
        private static int taskIdCounter = 0;
        public int TaskID { get; private set; }
        public int taskId { get; set; }
        public string taskType { get; set; }
        public string description { get; set; }
        public DateTime date { get; set; }
        public User createdBy { get; set; }
        public double fineAmount { get; set; }
        public bool isCompleted { get; set; }
        public User AssignedUser { get; set; }

        public Task(int taskId, string taskType, string description, DateTime date, User createdby, double fineAmount, bool isComplited, User assignedUser)
        {
            TaskID = ++taskIdCounter;
            this.taskId = taskId;
            this.taskType = taskType;
            this.description = description;
            this.date = date;
            this.createdBy = createdby;
            this.fineAmount = fineAmount;
            this.isCompleted = isCompleted;
            AssignedUser = assignedUser;

        }

        public void UpdateDescription(string newDescription)
        {
            description = newDescription;
        }

        public void CompleteTask()
        {
            isCompleted = true;
        }
        public void DeleteTask()
        {
            isCompleted = true;
            taskId = 0;
            taskType = null;
            description = null;
            date = DateTime.MinValue;
            createdBy = null;
            fineAmount = 0;
        }
        public void AddTaskToCalendar(List<Task> calendar)
        {
            if (calendar == null)
            {
                throw new ArgumentNullException(nameof(calendar), "The calendar cannot be 0.");
            }

        }
    }
}


