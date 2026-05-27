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
    public partial class homePage : Form
    {
        
        public homePage()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            registerForm registerForm = new registerForm();
            registerForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        
           
            
            {
                if (string.IsNullOrEmpty(txtLoginName.Text.Trim())) 
                {
                    MessageBox.Show("Please enter your  User Name to Loging", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }
                string connectionStrig = @"Data Source = DESKTOP-DK6VUN0;;Initial Catalog=GymCareDB;Integrated Security=True;";

                string query = "SELECT COUNT(*) FROM Register WHERE Name=@name";

                try
                {
                    using(SqlConnection con = new SqlConnection(connectionStrig))
                    {
                        using (SqlCommand cmd = new SqlCommand(query,con))
                        {
                            cmd.Parameters.AddWithValue("@name",txtLoginName.Text.Trim());
                            con.Open();

                            int userCount = (int)cmd.ExecuteScalar();

                            if(userCount > 0)
                            {
                                MessageBox.Show("Loging Successfully!!!Welcome Back GYMCARE","Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                detailsForm detailsForm = new detailsForm();
                                detailsForm.Show();

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Loging Failed!!!This usename is not Registered", "Loging Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtLoginName.Clear();
                                txtLoginName.Focus();
                                this.Hide();
                                homePage home = new homePage();
                                home.Show();


                            }
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Database error" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
