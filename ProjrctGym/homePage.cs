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
                    "Please enter password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);




                txtPassword.Focus();
                return;
            }

           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            registerForm register = new registerForm();

            register.Show();
            this.Hide();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}