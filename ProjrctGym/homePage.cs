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
            regusterForm regusterForm = new regusterForm();
            regusterForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            detailsForm  detailsForm  = new detailsForm ();
            detailsForm.Show();
            this.Hide();
        }
    }
}
