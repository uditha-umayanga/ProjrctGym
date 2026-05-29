using System.Data.SqlClient;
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
    public partial class registerForm : Form
    {
        public registerForm()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, System.EventArgs e)
        {
            this.Close();
            homePage back = new homePage();
            back.Show();
        }

        private void button3_Click(object sender, System.EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, System.EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, System.EventArgs e)
        {
            string gender = "";
            if (rbMale.Checked)
            {
                gender = "Male";
            }
            else if (rbFemale.Checked)
            {
                gender = "Female";
            }
            else if (rbOther.Checked)
            {
                gender = "Other";
            }
            string connectionSting =
                @"Data Source = DESKTOP-DK6VUN0;
                Initial Catalog = GymCareDB;
                Integrated Security=True";

            SqlConnection con = new SqlConnection(connectionSting);

            string query = "INSERT INTO Register (Name,ContactNo,Email,Gender) VALUES (@name,@contact,@email,@gender)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@contact", txtContact.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@gender", gender);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Registration Successful");
        }

        private void label10_Click(object sender, System.EventArgs e)
        {

        }
    }
}