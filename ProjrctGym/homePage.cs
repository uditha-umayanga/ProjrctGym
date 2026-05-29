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

        
       /* private void btnLogin_Click(object sender, EventArgs e)
        {
            
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter username",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsername.Focus();
                return;
            }

            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter password",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            string connectionString =
                @"Data Source=DESKTOP-DK6VUN0;
                  Initial Catalog=GymCareDB;
                  Integrated Security=True;";

            string query =
                "SELECT COUNT(*) FROM Register " +
                "WHERE Name=@name AND Password=@password";

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name",
                            txtUsername.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@password",
                            txtPassword.Text.Trim());

                        con.Open();

                        int userCount =
                            (int)cmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show(
                                "Login Successful! Welcome Back to GymCare",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            detailsForm details =
                                new detailsForm();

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
        }*/

       
        /*private void btnRegister_Click(object sender, EventArgs e)
        {
            registerForm register =
                new registerForm();

            register.Show();
            this.Hide();
        }*/

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter username",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsername.Focus();
                return;
            }

            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter password",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            string connectionString =
                @"Data Source=DESKTOP-DK6VUN0;
                  Initial Catalog=GymCareDB;
                  Integrated Security=True;";

            string query =
                "SELECT COUNT(*) FROM Register " +
                "WHERE Name=@name AND Password=@password";

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@name",
                            txtUsername.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@password",
                            txtPassword.Text.Trim());

                        con.Open();

                        int userCount =
                            (int)cmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show(
                                "Login Successful! Welcome Back to GymCare",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            detailsForm details =
                                new detailsForm();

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
    }
}