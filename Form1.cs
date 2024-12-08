using DevExpress.XtraEditors;
using System.Drawing.Drawing2D;


namespace General_Layout
{
    public partial class Form1 : Form
    {
        private SimpleButton simpleButton;
        public Form1()
        {
            InitializeComponent();
            InitializesimpleButton();
            //pictureVerification.Image = Image.FromFile("C:\\Users\\adm\\Desktop\\UploadImg.jpg");
            //pictureMoneyJar.Image = Image.FromFile("C:\\Users\\adm\\Desktop\\MoneyJar.jpg");
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Color startColor = Color.Blue;//top color
            Color endColor = Color.Purple;//bottom color

            Rectangle rect = this.ClientRectangle;

            using (LinearGradientBrush brush = new LinearGradientBrush(rect, startColor, endColor, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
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

        private void InitializesimpleButton()
        {
            // Create and initialize the SfButton
            simpleButton = new SimpleButton

            {
                Text = "Groceries",
                Location = new Point(34, 128),
                Size = new Size(109, 39)
            };

            // Set gradient colors and style
            ChangeGroceriesButton_Gradient(simpleButton);

            // Add button to the form
            this.Controls.Add(simpleButton);
        }

        private void ChangeGroceriesButton_Gradient(SimpleButton simpleButton)
        {
            simpleButton.Appearance.BackColor = Color.Yellow;
            simpleButton.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            simpleButton.Appearance.BackColor2 = Color.Beige;

        }

        private void btnGroceries_Click(object sender, EventArgs e)
        {
            GroceriesForm groceriesForm = new GroceriesForm();
            //SfButton Groceries_button = new SfButton();
            groceriesForm.ShowDialog();





        }
    }
}
