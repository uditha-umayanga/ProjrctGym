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
           

          

           
        }

        private void label10_Click(object sender, System.EventArgs e)
        {

        }

        private void button4_Click_1(object sender, System.EventArgs e)
        {

        }
    }
}