using System.Net;
using System.Net.Mail;

namespace General_Layout
{
    public class Email
    {
        public void SendVerificationEmail(string recipientEmail)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("swast499@gmail.com", "wkzs wwbi hnnt geob"),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("swast499@gmail.com"),
                    Subject = "Student ID Verification",
                    Body = @"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name ='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Student Login</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #000080; color: white; margin: 0; padding: 0; height: 100vh; display: flex; justify-content: center; align-items: center;'>
    <div style='background-color: rgba(0, 0, 0, 0.7); padding: 20px; border-radius: 10px; box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.5); width: 350px;'>
        <h2 style='text-align: center; margin-bottom: 20px;'>Student Login</h2>
        <form id='loginForm' action='submit-login' method='POST'>
            <input type='text' id='studentId' name='studentId' style='width: 100%; padding: 10px; margin: 10px 0; border: 2px solid #ffffff; border-radius: 5px; background-color: transparent; color: white; font-size: 16px;'placeholder='Student ID' required><br>
            <input type='password' id='password' name='password' style='width: 100%; padding: 10px; margin: 10px 0; border: 2px solid #ffffff; border-radius: 5px; background-color: transparent; color: white; font-size: 16px;' placeholder='Password' required><br>
            <button type='submit' style='width: 100%; padding: 10px; background-color: #0000ff; border: none; border-radius: 5px; color: white; font-size: 16px; cursor: pointer; transition: background 0.3s ease;'>Login</button>
        </form>
        <p id ='error-message' style='color: red; font-size: 14px; text-align: center;'></p>
    </div>
</body>
</html>",

                    IsBodyHtml = true,
                };
                mailMessage.To.Add(recipientEmail);
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}");
            }
        }
    }
}
