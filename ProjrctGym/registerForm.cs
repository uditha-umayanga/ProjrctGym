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
            homePage back = new homePage();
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
                    //check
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
       
        private void button3_Click_1(object sender, EventArgs e)
        {
            

        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            if (textBox4.Text.Trim() == "" || textBox5.Text.Trim() == "" || textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all the details!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "INSERT INTO User_Details (full_name, email_address, password_hash) VALUES (@name, @email, @password)";


            try
            {

                DBConnection db = new DBConnection();


                using (SqlConnection con = db.getDBConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // 3. Form eke thiyena data tika Parameters walata denawa
                        cmd.Parameters.AddWithValue("@name", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", textBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", textBox6.Text.Trim());

                        con.Open();

                        // 4. Data tika table ekata save wenne me line eken!
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Registered Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 5. Success unata passe details form ekata yanawa
                        detailsForm details = new detailsForm(textBox4.Text.Trim());
                        details.Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                // If something goes wrong, this will tell you exactly what the error is
                MessageBox.Show("Connection Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // back to home page
        private void button4_Click_2(object sender, EventArgs e)
        {
            homePage home =
               new homePage();

            home.Show();
            this.Hide();
        }
    }  }
        

