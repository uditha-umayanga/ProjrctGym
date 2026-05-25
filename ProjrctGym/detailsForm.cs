using System;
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
            homePage back = new homePage();
            back.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            WorkOutPlan workOutPlan = new WorkOutPlan();
            workOutPlan.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            NutritionForm  NutritionForm  = new NutritionForm ();
            NutritionForm.Show();
            this.Hide();





        }
    }
}
