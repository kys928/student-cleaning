using Google.Apis.Auth.OAuth2;
using Syncfusion.WinForms.Controls;
using System.Drawing.Drawing2D;

namespace General_Layout
{
    public partial class Form1 : Form
    {
        private SfButton gradientButton;
        private SfButton cleaningButton;
        private SfButton garbageButton;
        private SfButton partiesButton;
        private SfButton calenderButton;
        private SfButton complaintButton;
        private SfButton acceptButton;
        private SfButton declineButton;
        private SfButton signinButton;
        private SfButton signoutButton;
        private GoogleAuth googleAuth;
        private string clientId = "246463347261-mg1adpl0otp17ge8b5suer23iu3a5oo3.apps.googleusercontent.com";
        private string clientSecret = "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";
        private OpenFileDialog openFileDialog;
        private Email email = new Email();



        //private SfButton gradientButton;

        private UserCredential credential;

        public Form1()
        {
            InitializeComponent();
            InitializeGradientButton();
            googleAuth = new GoogleAuth(clientId, clientSecret);
            //DisplayUserInitials(googleAuth.GetInitials());
            openFileDialog = new OpenFileDialog
            {
                Title = "Select Profile Picture",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif|All files|*.*",
                Multiselect = false
            };
        }

        Panel backgroundPanel = new Panel
        {
            BackColor = System.Drawing.Color.LightGray,
            Size = new System.Drawing.Size(300, 200),
            Location = new System.Drawing.Point(10, 10)
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            //    // Define gradient colors
            Color startColor = Color.Navy;
            Color endColor = Color.Purple;

            // Create a LinearGradientBrush for the form background
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        public void InitializeGradientButton()
        {
            // Create and initialize the SfButton
            gradientButton = new SfButton
            {
                Text = "Groceries",
                Location = new Point(110, 370),
                Size = new Size(250, 80),
            };

            gradientButton.Font = new Font(gradientButton.Font.FontFamily, 14, FontStyle.Bold);

            gradientButton.Paint += GroceriesButton_Paint;
            gradientButton.Click += GroceriesButton_Click;

            this.Controls.Add(gradientButton);

            cleaningButton = new SfButton
            {
                Text = "Cleaning",
                Location = new Point(gradientButton.Location.X + gradientButton.Width + 40, gradientButton.Location.Y),
                Size = new Size(250, 80),
            };

            cleaningButton.Font = new Font(cleaningButton.Font.FontFamily, 14, FontStyle.Bold);

            cleaningButton.Paint += CleaningButton_Paint;
            cleaningButton.Click += CleaningButton_Click;

            this.Controls.Add(cleaningButton);

            garbageButton = new SfButton
            {
                Text = "Garbage",
                Location = new Point(cleaningButton.Location.X + cleaningButton.Width + 40, cleaningButton.Location.Y),
                Size = new Size(250, 80),
            };

            garbageButton.Font = new Font(garbageButton.Font.FontFamily, 14, FontStyle.Bold);

            garbageButton.Paint += GarbageButton_Paint;
            garbageButton.Click += GarbageButton_Click;

            this.Controls.Add(garbageButton);

            partiesButton = new SfButton
            {
                Text = "Parties",
                Location = new Point(garbageButton.Location.X + garbageButton.Width + 40, garbageButton.Location.Y),
                Size = new Size(250, 80),
            };

            partiesButton.Font = new Font(partiesButton.Font.FontFamily, 14, FontStyle.Bold);

            partiesButton.Paint += PartiesButton_Paint;
            partiesButton.Click += PartiesButton_Click;

            this.Controls.Add(partiesButton);

            calenderButton = new SfButton
            {
                Text = "Calender",
                Location = new Point(partiesButton.Location.X + partiesButton.Width + 40, partiesButton.Location.Y),
                Size = new Size(285, 80),
            };

            calenderButton.Font = new Font(calenderButton.Font.FontFamily, 14, FontStyle.Bold);

            calenderButton.Paint += CalenderButton_Paint;
            calenderButton.Click += CalenderButton_Click;

            this.Controls.Add(calenderButton);

            complaintButton = new SfButton
            {
                Text = "Complaint",
                Location = new Point(calenderButton.Location.X + calenderButton.Width + 40, calenderButton.Location.Y),
                Size = new Size(250, 80),
            };

            complaintButton.Font = new Font(complaintButton.Font.FontFamily, 14, FontStyle.Bold);

            complaintButton.Paint += ComplaintButton_Paint;
            complaintButton.Click += ComplaintButton_Click;

            this.Controls.Add(complaintButton);

            acceptButton = new SfButton
            {
                Text = "Accept",
                Location = new Point(1200, 1100),
                Size = new Size(200, 60),
            };

            acceptButton.Font = new Font(acceptButton.Font.FontFamily, 14, FontStyle.Bold);

            acceptButton.Paint += AcceptButton_Paint;
            acceptButton.Click += AcceptButton_Click;

            this.Controls.Add(acceptButton);

            declineButton = new SfButton
            {
                Text = "Decline",
                Location = new Point(acceptButton.Location.X + acceptButton.Width + 10, acceptButton.Location.Y),
                Size = new Size(200, 60),
            };

            declineButton.Font = new Font(declineButton.Font.FontFamily, 14, FontStyle.Bold);

            declineButton.Paint += DeclineButton_Paint;
            declineButton.Click += DeclineButton_Click;

            this.Controls.Add(declineButton);

            signinButton = new SfButton
            {
                Text = "Sign In",
                Location = new Point(1500, 130),
                Size = new Size(200, 60),
            };

            signinButton.Font = new Font(signinButton.Font.FontFamily, 14, FontStyle.Bold);

            signinButton.Paint += SignInButton_Paint;
            signinButton.Click += SignInButton_Click;

            this.Controls.Add(signinButton);

            signoutButton = new SfButton
            {
                Text = "Sign out",
                Location = new Point(1250, 130),
                Size = new Size(200, 60),
            };
            signoutButton.Font = new Font(signoutButton.Font.FontFamily, 14, FontStyle.Bold);

            signoutButton.Paint += SignOutButton_Paint;
            signoutButton.Click += btnSignOut_Click;

            this.Controls.Add(signoutButton);


        }

        private async void SignInButton_Click(object sender, EventArgs e)
        {
            await googleAuth.SignIn();


            if (googleAuth.Logged())
            {
                MessageBox.Show($"Google sign-in successful");

                string initials = googleAuth.GetInitials();
                DisplayUserInitials(initials);
                string eMale = await googleAuth.GetEmail();
                email.SendVerificationEmail(eMale);
                MessageBox.Show($"Email sent to {eMale}");
            }
            else
            {
                MessageBox.Show("Sign-in failed.");
            }



        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {

            googleAuth.SignOut();
            RemoveProfilePicture();
        }

        private void RemoveProfilePicture()
        {
            foreach (Control control in this.Controls)
            {
                if (control is PictureBox && control.Name == "userPictureBox")
                {
                    this.Controls.Remove(control);
                    control.Dispose();

                }
            }
        }



        public void DisplayUserInitials(string initials)
        {

            PictureBox userPictureBox = new PictureBox
            {
                Name = "userPictureBox",
                Size = new Size(80, 80),
                Location = new Point(1750, 120),
                //BackColor = Color.DeepPink,
                BorderStyle = BorderStyle.FixedSingle,
                Image = CreateInitialsImage(initials),
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            this.Controls.Add(userPictureBox);
        }

        private Image CreateInitialsImage(string initials)
        {
            int width = 100;
            int height = 100;
            Bitmap bitmap = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.DeepPink);
                using (Font font = new Font("Arial", 24, FontStyle.Bold))
                {
                    SizeF textSize = g.MeasureString(googleAuth.GetInitials(), font);
                    float x = (width - textSize.Width) / 2;
                    float y = (height - textSize.Height) / 2;
                    g.DrawString(initials, font, Brushes.White, x, y);
                }
            }
            return bitmap;
        }

        private void CleaningButton_Paint(object? sender, PaintEventArgs e)
        {
            Color startColor = Color.Red;
            Color endColor = Color.Yellow;

            // Cast the sender to SfButton and get its ClientRectangle
            SfButton button = sender as SfButton;
            if (button != null)
            {
                // Create a LinearGradientBrush for the button's background
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }

                // Draw the button text
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void GroceriesButton_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.DodgerBlue;
            Color endColor = Color.Purple;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void GarbageButton_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.Orange;
            Color endColor = Color.Brown;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void PartiesButton_Paint(object? sender, PaintEventArgs e)
        {
            Color startColor = Color.Aqua;
            Color endColor = Color.Green;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void CalenderButton_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.Red;
            Color endColor = Color.DeepSkyBlue;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void ComplaintButton_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.Gray;
            Color endColor = Color.Brown;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void AcceptButton_Paint(object? sender, PaintEventArgs e)
        {
            Color startColor = Color.LimeGreen;
            Color endColor = Color.Green;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void DeclineButton_Paint(object? sender, PaintEventArgs e)
        {
            Color startColor = Color.IndianRed;
            Color endColor = Color.LightCoral;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void SignInButton_Paint(object? sender, PaintEventArgs e)
        {
            Color startColor = Color.DeepPink;
            Color endColor = Color.Black;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void SignOutButton_Paint(object? sender, PaintEventArgs e)
        {
            Color startColor = Color.DeepPink;
            Color endColor = Color.Black;

            SfButton button = sender as SfButton;
            if (button != null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(button.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                System.Windows.Forms.TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void GroceriesButton_Click(object sender, EventArgs e)
        {
            GroceriesForm groceriesForm = new GroceriesForm();
            groceriesForm.ShowDialog();
        }


        private void CleaningButton_Click(object sender, EventArgs e)
        {
            CleaningForm cleaningForm = new CleaningForm();
            cleaningForm.ShowDialog();
        }

        public void GarbageButton_Click(object sender, EventArgs e)
        {
            GarbageForm garbageForm = new GarbageForm();
            garbageForm.ShowDialog();
        }

        public void PartiesButton_Click(object sender, EventArgs e)
        {
            PartyForm partyForm = new PartyForm();
            partyForm.ShowDialog();
        }

        public void CalenderButton_Click(object sender, EventArgs e)
        {
            CalendarForm calendarForm = new CalendarForm();
            calendarForm.ShowDialog();
        }


        private void pictureMoneyJar_Click(object sender, EventArgs e)
        {
            MoneyJarForm moneyJarForm = new MoneyJarForm();
            moneyJarForm.ShowDialog();
        }

        private void pictureVerification_Click(object sender, EventArgs e)
        {

        }

        private void DeclineButton_Click(object sender, EventArgs e)
        {

        }

        private void AcceptButton_Click(object sender, EventArgs e)
        {

        }

        private void ComplaintButton_Click(object sender, EventArgs e)
        {
            ComplaintForm complaintForm = new ComplaintForm();
            complaintForm.ShowDialog();
        }

        private void pictureUser_Click(object sender, EventArgs e)
        {
            UserAccountForm userAccountForm = new UserAccountForm();
            userAccountForm.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
        }
    }
}