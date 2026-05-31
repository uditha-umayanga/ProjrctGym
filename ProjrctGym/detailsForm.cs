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
        public detailsForm()
        {
            InitializeComponent();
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
            LoginForm back = new LoginForm();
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
    }
}
