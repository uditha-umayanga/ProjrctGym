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
    public partial class WorkOutPlan : Form
    {
        public WorkOutPlan()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();
            LoginForm back = new LoginForm();
            back.Show();
        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            detailsForm back = new detailsForm();
            back.Show();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
