using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General_Layout
{
    public class User
    {
        public string UserID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

       
        public User(string userId, string name, string email)
        {
            UserID = userId;
            Name = name;
            Email = email;
        }

        public void FileComplaint(string taskId, string complaintText)
        {
            if (string.IsNullOrEmpty(taskId) || string.IsNullOrEmpty(complaintText))
            {
                Console.WriteLine("Complaint cannot be published, you are missing complaint text/task ID.");
                return;
            }

            Console.WriteLine($"Complaint filed by {Name} for Task ID {taskId}: {complaintText}");
        }
    }
}
