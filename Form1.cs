using Syncfusion.WinForms.Controls;
using System.Drawing.Drawing2D;

namespace General_Layout
{
    public partial class Form1 : Form
    {
        private SfButton gradientButton;

        public Form1()
        {
            InitializeComponent();
            InitializeGradientButton();
        }

        private void InitializeGradientButton()
        {
            // Create and initialize the SfButton
            gradientButton = new SfButton
            {
                Text = "Groceries",
                Location = new Point(34, 128),
                Size = new Size(109, 39),
            };

            gradientButton.Paint += GroceriesButton_Paint;

            // Attach the click event handler
            gradientButton.Click += GroceriesButton_Click;

            // Add the button to the form
            this.Controls.Add(gradientButton);
        }

        private void GroceriesButton_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.Blue;
            Color endColor = Color.Purple;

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
                TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }


        }


        private void GroceriesButton_Click(object sender, EventArgs e)
        {
            GroceriesForm groceriesForm = new GroceriesForm();
            groceriesForm.ShowDialog();
        }

        private void btnCleaning_Click(object sender, EventArgs e)
        {
            CleaningForm cleaningForm = new CleaningForm();
            cleaningForm.ShowDialog();
        }

        private void btnGarbage_Click(object sender, EventArgs e)
        {
            GarbageForm garbageForm = new GarbageForm();
            garbageForm.ShowDialog();
        }

        private void btnParties_Click(object sender, EventArgs e)
        {
            PartyForm partyForm = new PartyForm();
            partyForm.ShowDialog();
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            CalendarForm calendarForm = new CalendarForm();
            calendarForm.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();
        }

        private void pictureMoneyJar_Click(object sender, EventArgs e)
        {
            MoneyJarForm moneyJarForm = new MoneyJarForm();
            moneyJarForm.ShowDialog();
        }

        private void pictureVerification_Click(object sender, EventArgs e)
        {

        }

        private void btnDecline_Click(object sender, EventArgs e)
        {

        }

        private void btnAccept_Click(object sender, EventArgs e)
        {

        }

        private void btnComplaint_Click(object sender, EventArgs e)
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

        }
    }
}
