using System.IO;
using System.Net;
using System.Text;

namespace General_Layout
{
    public class LocalServer
    {
        private HttpListener listener;

        public void StartServer()
        {
            listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:5000/");
            listener.Start();
            Task.Run(() => ListenForRequests());
        }

        private async Task ListenForRequests()
        {
            while (listener.IsListening)
            {
                try
                {
                    var context = await listener.GetContextAsync();
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding))
                        {
                            string formData = reader.ReadToEnd();
                            string studentId = ExtractFormValue(formData, "studentId");
                            string password = ExtractFormValue(formData, "password");


                            MessageBox.Show($"Student ID: {studentId}\nPassword: {password}");


                            byte[] responseBytes = Encoding.UTF8.GetBytes("<h1>Login successful</h1>");
                            context.Response.OutputStream.Write(responseBytes, 0, responseBytes.Length);
                            context.Response.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private string ExtractFormValue(string formData, string key)
        {
            string[] pairs = formData.Split('&');
            foreach (var pair in pairs)
            {
                string[] kvp = pair.Split('=');
                if (kvp[0] == key && kvp.Length > 1)
                {
                    return WebUtility.UrlDecode(kvp[1]);
                }
            }
            return null;
        }

        public void StopServer()
        {
            listener?.Stop();
        }
    }
}
