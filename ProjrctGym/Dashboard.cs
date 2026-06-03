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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // switching workout form  when clicking workout icon
            WorkOutPlan workOut = new WorkOutPlan();
            this.Hide();
          
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            // switching nutrition form  when clicking nutrition icon
            NutritionForm nutrition = new NutritionForm();
            this.Hide();
        }

        private void Feedback_Click(object sender, EventArgs e)
        {
            // switching feedback form form  when clicking feedback icon
            Feedback_Form feedback = new Feedback_Form();
            this.Hide();
        }
    }
}
