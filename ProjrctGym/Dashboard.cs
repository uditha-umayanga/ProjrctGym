using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        //Add User Control 
        private void addUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill; // User control eka panel eke size ekata fit karanawa
            panel3.Controls.Clear(); // Kalin thiyena view eka ain karanawa
            panel3.Controls.Add(uc); // Aluth view eka add karanawa
            uc.BringToFront();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // switching workout form  when clicking workout icon
            UC_workout dashboard = new UC_workout();
            addUserControl(dashboard);

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            // switching nutrition form  when clicking nutrition icon
            UC_nutrition nutrition = new UC_nutrition();
            addUserControl(nutrition);
        }

        private void Feedback_Click(object sender, EventArgs e)
        {
            // switching feedback form form  when clicking feedback icon
            UC_feedback feedback = new UC_feedback();
            addUserControl(feedback);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UC_profile profile = new UC_profile();
            addUserControl(profile);
        }
    }
}
