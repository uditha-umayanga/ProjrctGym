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
    public partial class UC_profile : UserControl
    {
        
        public UC_profile(string username)
        {
            InitializeComponent();

            
            label1.Text = username;
        }

        private void UC_profile_Load(object sender, EventArgs e)
        {

        }
    }
}