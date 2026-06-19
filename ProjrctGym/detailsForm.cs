using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class detailsForm : Form
    {

        string loggedInUser;


        public detailsForm()
        {
            InitializeComponent();
        }

        public detailsForm(string username)
        {
            InitializeComponent();


            loggedInUser = username;
        }

        private void detailsForm_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            homePage back = new homePage();
            back.Show();
        }

        private void btnWorkoutPlan_Click(object sender, EventArgs e)
        {






        }

        private void btnNutritionPlan_Click(object sender, EventArgs e)
        {


        }


        private void SaveUserDetailsToDatabase(double weight, double height, int workHours)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
                // Check if any of the fields are empty
                if (textBox1.Text.Trim() == "" || textBox4.Text.Trim() == "" || comboBox1.Text.Trim() == "" || comboBox2.Text.Trim() == "")
                {
                    MessageBox.Show("Please fill all the details!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Query to insert data into User_Health_Details table
                string query = "INSERT INTO User_Health_Details (Username, WeightKg, HeightCm, ActivityLevel, Gender) VALUES (@username, @weight, @height, @activity, @gender)";

                try
                {
                    DBConnection db = new DBConnection();

                    using (SqlConnection con = db.getDBConnection())
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                          

                            //to connect with login user
                            cmd.Parameters.AddWithValue("@username", loggedInUser);

                            cmd.Parameters.AddWithValue("@weight", textBox4.Text.Trim());
                            cmd.Parameters.AddWithValue("@height", textBox1.Text.Trim());
                            cmd.Parameters.AddWithValue("@activity", comboBox1.Text.Trim());
                            cmd.Parameters.AddWithValue("@gender", comboBox2.Text.Trim());

                            con.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Details Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Dashboard dashboardPage = new Dashboard(loggedInUser);
                        this.Hide();
                        dashboardPage.Show();

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
