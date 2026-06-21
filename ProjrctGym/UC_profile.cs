using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ProjrctGym
{
    public partial class UC_profile : UserControl
    {
        private string connectionString = @"Data Source=.;Initial Catalog=GymCareDB;Integrated Security=True";
        private string currentUsername = "uditha"; // Default fallback value

        //  Default constructor for the Visual Studio Form Designer
        public UC_profile()
        {
            InitializeComponent();
        }

        //  Custom constructor to receive the logged-in user from the Dashboard
        public UC_profile(string username)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(username))
            {
                currentUsername = username;
            }
        }

        private void UC_profile_Load(object sender, EventArgs e)
        {
            LoadLatestUserMetrics();
            LoadUserGender();
        }

        public void LoadLatestUserMetrics()
        {
            // Pulls the absolute newest entry uploaded by this specific user, including difficulty
            string query = @"SELECT TOP 1 today_weight, today_height, workout_difficulty 
                            FROM gym_feedback 
                            WHERE username = @Username 
                            ORDER BY feedback_id DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = currentUsername;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal weight = reader["today_weight"] != DBNull.Value ? Convert.ToDecimal(reader["today_weight"]) : 0;
                                decimal height = reader["today_height"] != DBNull.Value ? Convert.ToDecimal(reader["today_height"]) : 0;

                                textWeight.Text = weight.ToString("0.0") + " kg";
                                textHeight.Text = height.ToString("0.0") + " cm";

                                // Map workout difficulty database record to the Activity Level textbox
                                if (reader["workout_difficulty"] != DBNull.Value)
                                {
                                    textActivity.Text = reader["workout_difficulty"].ToString();
                                }
                                else
                                {
                                    textActivity.Text = "--";
                                }

                                // Calculate Body Mass Index (BMI) precisely with decimal literals
                                if (height > 0)
                                {

                                    decimal heightInMeters = height / 100.0M;
                                    decimal bmi = weight / (heightInMeters * heightInMeters);

                                    textBox16.Text = bmi.ToString("0.0");
                                }
                                else
                                {
                                    textBox16.Text = "0.0";
                                }
                            }
                            else
                            {
                                textWeight.Text = "-- kg";
                                textHeight.Text = "-- cm";
                                textActivity.Text = "--";
                                textBox16.Text = "0.0";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading user profile metrics: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Helper method to look up user gender properties dynamically from User_Details
        private void LoadUserGender()
        {
            string query = "SELECT TOP 1 gender FROM User_Details WHERE username = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = currentUsername;

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            textGender.Text = result.ToString();
                        }
                        else
                        {
                            textGender.Text = "Male";
                        }
                    }
                    catch
                    {
                        textGender.Text = "Male";
                    }
                }
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    // Textbox wala thiyena data tika frmReportViewer ekata pass karanawa
                    frmReportViewer reportForm = new frmReportViewer(
                        currentUsername,     // Username eka
                        textWeight.Text,     // Weight eka thiyena textbox eka
                        textHeight.Text,     // Height eka thiyena textbox eka
                        textActivity.Text,   // Activity level eka
                        textGender.Text,     // Gender eka
                        textBox16.Text       // BMI eka thiyena textbox eka
                    );

                    reportForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Report eka open kireemedi doshayak: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}