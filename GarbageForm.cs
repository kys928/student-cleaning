using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace General_Layout
{
    public partial class GarbageForm : Form
    {
        public GarbageForm()
        {
            InitializeComponent();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Define gradient colors
            Color startColor = Color.Orange;
            Color endColor = Color.Brown;

            // Create a LinearGradientBrush for the form background
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, startColor, endColor, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
            if (textBox1 != null)
            {
                Rectangle borderRectangle = new Rectangle(textBox1.Location.X - 1, textBox1.Location.Y - 1,
                                                          textBox1.Width + 2, textBox1.Height + 2);
                using (Pen borderPen = new Pen(Color.Black, 3)) // Customize border color and thickness
                {
                    e.Graphics.DrawRectangle(borderPen, borderRectangle);
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblGarbage_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void GarbageForm_Load(object sender, EventArgs e)
        {

        }
    }
}
