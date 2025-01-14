using Newtonsoft.Json;
using System.IO;

namespace General_Layout
{
    public class Vote
    {
        //private string Name;
        //private bool Accept;
        private GoogleAuth googleAuth;
        private string jsonFilePath = "C:/Users/adm/student-cleaning/votes.json";

        public string Name { get; set; }
        public bool Accepted { get; set; }
        public string Uploader { get; set; }
        private static readonly object fileLock = new object();

        private Email sendNotifications = new Email();

        public List<Vote> LoadVotes()
        {
            lock (fileLock)
            {
                if (!File.Exists(jsonFilePath))
                {

                    File.WriteAllText(jsonFilePath, "[]");
                }

                string json = File.ReadAllText(jsonFilePath);
                return JsonConvert.DeserializeObject<List<Vote>>(json) ?? new List<Vote>();
            }
        }

        public void SaveVotes(List<Vote> votes)
        {
            lock (fileLock)
            {
                string json = JsonConvert.SerializeObject(votes, Formatting.Indented);
                File.WriteAllText(jsonFilePath, json);
            }
        }

        public bool ImageHasBeenVoted(string imageName)
        {
            var votes = LoadVotes();
            foreach (var vote in votes)
            {
                if (vote.Name == imageName)
                {
                    return true;
                }
            }
            return false;
        }

        public async void NotifyUploader(string imageName)
        {
            var votes = LoadVotes();
            var imageVote = votes.Find(v => v.Name == imageName);

            if (imageVote != null && imageVote.Uploader != null)
            {
                // Notify the uploader
                string uploaderEmail = await googleAuth.GetEmail();
                sendNotifications.SendNotification(uploaderEmail, "Your picture has been verified!", $"Your image was verified by other users.");
            }
        }

        public void VerifyPicture(string imageName)
        {
            // Load all votes
            var votes = LoadVotes();

            // Manually count the number of accepted votes for the given imageName
            int voteCount = 0;
            foreach (var v in votes)
            {
                if (v.Name == imageName && v.Accepted)
                {
                    voteCount++;
                }
            }

            // Check if the vote count meets the threshold for verification
            if (voteCount >= 2) // Example threshold
            {
                NotifyUploader(imageName);
                MessageBox.Show($"Picture '{imageName}' has been verified!");
            }
        }


    }
}
