using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.SqlClient;

namespace ProjrctGym
{
    public partial class Dashboard : Form
    {
        private string loggedInUser;

        // Constructor accepting the logged-in user's name
        public Dashboard(string username)
        {
            InitializeComponent();

            
            loggedInUser = username;

            lblTitle.Text = "No Excuses, Let's go to work " + loggedInUser;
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
           
            UC_workout dashboard = new UC_workout(loggedInUser);
            addUserControl(dashboard, "Workout Dashboard");
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
            UC_nutrition nutrition = new UC_nutrition(loggedInUser);
            addUserControl(nutrition, "Nutrition Plan");
        }

        private void Feedback_Click(object sender, EventArgs e)
        {
        
            UC_feedback feedback = new UC_feedback(loggedInUser);
            addUserControl(feedback, "User Feedback");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
            UC_profile profile = new UC_profile(loggedInUser);
            addUserControl(profile, "Dashboard");
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
          
            homePage home = new homePage();
            home.Show();
            this.Hide();
        }

      

        private void panel3_Paint(object sender, PaintEventArgs e)
        { 

        }
        private void Dashboard_Load(object sender, EventArgs e)
        {
        
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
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
            // Immediately load the home dashboard (UC_profile) to ensure consistent UX
            UC_profile profile = new UC_profile(loggedInUser);
            addUserControl(profile, "Dashboard");
        }

    }
}