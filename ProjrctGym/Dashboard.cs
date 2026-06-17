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
        // 1. Log wela inna userge nama save karaganna variable eka
        private string loggedInUser;

        // 2. Constructor ekata username parameter eka add kala
        public Dashboard(string username)
        {
            InitializeComponent();

            // Username eka variable ekata assign karagannawa
            loggedInUser = username;

            // Form eka open weddima Dashboard eka kiyana title ekath ekka nama pennanawa
            lblTitle.Text = "Dashboard - " + loggedInUser;
        }

        // Add User Control saha Title eka wenas kireema
        private void addUserControl(UserControl uc, string titleText)
        {
            uc.Dock = DockStyle.Fill; // User control eka panel eke size ekata fit karanawa
            panel3.Controls.Clear(); // Kalin thiyena view eka ain karanawa
            panel3.Controls.Add(uc); // Aluth view eka add karanawa
            uc.BringToFront();

            // 3. Label eke text eka update kireema (username ekath ekka)
            lblTitle.Text = titleText + " - " + loggedInUser;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // switching workout form when clicking workout icon
            UC_workout dashboard = new UC_workout();
            addUserControl(dashboard, "Workout Dashboard");
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            // switching nutrition form when clicking nutrition icon
            UC_nutrition nutrition = new UC_nutrition();
            addUserControl(nutrition, "Nutrition Plan");
        }

        private void Feedback_Click(object sender, EventArgs e)
        {
            // switching feedback form when clicking feedback icon
            UC_feedback feedback = new UC_feedback();
            addUserControl(feedback, "User Feedback");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // 4. UC_profile ekata loggedInUser pass karanawa
            UC_profile profile = new UC_profile(loggedInUser);
            addUserControl(profile, "User Profile");
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            homePage home =
               new homePage();

            home.Show();
            this.Hide();
        }
    }
}