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
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Verification</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background: linear-gradient(to bottom, #000080, #800080);
            color: white;
            margin: 0;
            padding: 0;
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .message-container {
            background-color: rgba(0, 0, 0, 0.7);
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.5);
            width: 350px;
        }

        .message-container h2 {
            text-align: center;
            margin-bottom: 20px;
        }

        .message-text {
            text-align: center;
            font-size: 16px;
        }

        .error-message {
            color: red;
            font-size: 14px;
            text-align: center;
        }

    </style>
</head>
<body>
    <div class='message-container'>
        <h2>Verification Successful</h2>
        <p class='message-text'>
            You have been verified. If you did not request this verification, you can ignore this email.
        </p>
    </div>
</body>
</html>
",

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

        public void SendNotification(string email, string subject, string body)
        {
            using (System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient("smtp.example.com"))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential("your-email@example.com", "your-password");

                System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new System.Net.Mail.MailAddress("your-email@example.com");
                mailMessage.To.Add(email);
                mailMessage.Subject = subject;
                mailMessage.Body = body;

                client.Send(mailMessage);
            }
        }
    }
}
