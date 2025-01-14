using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General_Layout
{
    public class SaveDataCalender
    {
        private string filePath = "C:/Users/ARENAWATER/OneDrive/Desktop/GeneralCalendar.md";

        public SaveDataCalender(string filePath)
        {
            this.filePath = filePath;
        }

        public void AddTask(DateTime date, string taskDescription, string assignedUser)
        {
            // Format markdown content for the task
            string markdownContent = $"## {date.ToShortDateString()}\n" +
                                     $"- **Task**: {taskDescription}\n" +
                                     $"- **Assigned to**: {(!string.IsNullOrEmpty(assignedUser) ? assignedUser : "No one")}\n" +
                                     "---\n";

            // Append task details to the markdown file
            File.AppendAllText(filePath, markdownContent);
        }
        public List<Task> LoadTasks()
        {
            var tasks = new List<Task>();

            if (!File.Exists(filePath))
            {

                return tasks;
            }

            var lines = File.ReadAllLines(filePath);
            DateTime currentDate = DateTime.MinValue;
            string taskDescription = "";
            string assignedUser = "";

            foreach (var line in lines)
            {
                if (line.StartsWith("## "))
                {
                    currentDate = DateTime.Parse(line.Substring(3).Trim());
                }
                else if (line.StartsWith("- **Task**:"))
                {
                    taskDescription = line.Replace("- **Task**:", "").Trim();
                }
                else if (line.StartsWith("- **Assigned to**:"))
                {
                    assignedUser = line.Replace("- **Assigned to**:", "").Trim();
                }
                else if (line.StartsWith("---"))
                {
                    if (currentDate != DateTime.MinValue)
                    {
                        var user = !string.IsNullOrEmpty(assignedUser) && assignedUser != "No one"
                                   ? new User(Guid.NewGuid().ToString(), assignedUser, "")
                                   : null;

                        tasks.Add(new Task(1, "Task", taskDescription, currentDate, null, 0, false, user));
                    }

                    currentDate = DateTime.MinValue;
                    taskDescription = "";
                    assignedUser = "";
                }
            }

            return tasks;
        }
    }
}

