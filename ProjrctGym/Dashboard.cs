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

        // add parameters to constructor
        public Dashboard(string username)
        {
            InitializeComponent();

            // Assign username to the variable
            loggedInUser = username;

            lblTitle.Text = "Hello , " + loggedInUser + "  Let's make today count";
        }

        private void addUserControl(UserControl uc, string titleText)
        {
            uc.Dock = DockStyle.Fill;
            panel3.Controls.Clear();
            panel3.Controls.Add(uc);
            uc.BringToFront();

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
            // දෙපැත්තේම namespace එක සමාන නිසා දැන් මෙතනට කෙලින්ම UC_feedback කියලා ගන්න පුළුවන් මචං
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
            homePage home = new homePage();
            home.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'gymCareDBDataSet.feedback' table. You can move, or remove it, as needed.
            this.feedbackTableAdapter.Fill(this.gymCareDBDataSet.feedback);

        }
    }
}