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
    }
}