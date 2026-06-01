using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class homePage : Form
    {
        public homePage()
        {
            InitializeComponent();
        }

     

        private void button1_Click(object sender, EventArgs e)
        {
           
              
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            registerForm register =
               new registerForm();

            register.Show();
            this.Hide();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            registerForm register =
               new registerForm();

            register.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Validation tika uda thiyenawa...

            // Query eka liyanna (Oyaage database eke table ekatai columns walatai hariyanna wenas karanna)
            string query = "SELECT COUNT(*) FROM User_Details WHERE full_name=@name AND password_hash=@password";

            try
            {
                // 1. Api kalin hadapu class eken object ekak hadagannawa
                DBConnection db = new DBConnection();

                // 2. Class eken connection eka gannawa
                using (SqlConnection con = db.getDBConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                        // Connection eka open karanawa
                        con.Open();

                        int userCount = (int)cmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show(
                                "Login Successful! Welcome Back to GymCare",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            detailsForm details =
                                new detailsForm(txtUsername.Text.Trim());

                            details.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Invalid Username or Password",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            txtUsername.Clear();
                            txtPassword.Clear();
                            txtUsername.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}