using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Drawing.Drawing2D;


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
            LoginForm back = new LoginForm();
            back.Show();
        }

        private void button3_Click(object sender, System.EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, System.EventArgs e)
        {

        }



        private void label11_Click(object sender, System.EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, System.EventArgs e)
        {
        }


        public class CircularPictureBox : PictureBox
        {
            private int borderRadius = 30; // Default roundness

            public int BorderRadius
            {
                get { return borderRadius; }
                set
                {
                    borderRadius = value;
                    this.Invalidate(); // Forces the control to redraw when changed
                }
            }

            // This makes sure the picture box updates its shape if you resize it in the designer
            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);
                this.Invalidate();
            }

            protected override void OnPaint(PaintEventArgs pe)
            {
                base.OnPaint(pe);

                using (GraphicsPath gp = new GraphicsPath())
                {
                    pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Cleaned up exact coordinates for the 4 corners
                    gp.AddArc(0, 0, borderRadius, borderRadius, 180, 90);
                    gp.AddArc(this.Width - borderRadius, 0, borderRadius, borderRadius, 270, 90);
                    gp.AddArc(this.Width - borderRadius, this.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                    gp.AddArc(0, this.Height - borderRadius, borderRadius, borderRadius, 90, 90);

                    gp.CloseAllFigures();

                    // This is the line that cuts the actual image into the round shape
                    this.Region = new Region(gp);
                }
            }
        }

        private void fdf_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void registerForm_Load(object sender, EventArgs e)
        {

        }
        //Back to home page
        private void button4_Click_1(object sender, EventArgs e)
        {
            homePage home =
               new homePage();

            home.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }
    }  }
        

