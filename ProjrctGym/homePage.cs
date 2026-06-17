using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class homePage : Form
    {
        // 1. ලොග් වුණු යූසර්ව මුළු ප්‍රොජෙක්ට් එකටම මතක තියාගන්න Static Variable එක මෙතන හැදුවා
        public static string LoggedInUser = "";

        public homePage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // හිස්ව තබන්න
        }

        private void button2_Click(object sender, EventArgs e)
        {
            registerForm register = new registerForm();
            register.Show();
            this.Hide();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            // හිස්ව තබන්න
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            registerForm register = new registerForm();
            register.Show();
            this.Hide();
        }

        // 2. මෙන්න මේක තමයි ඔයාගේ නියම ලොගින් බටන් එක (button1_Click_1)
        private void button1_Click_1(object sender, EventArgs e)
        {
         Updated upstream
            // Validation tika uda thiyenawa...

            // Query eka liyanna (Oyaage database eke table ekatai columns walatai hariyanna wenas karanna)

            // 💡 සටහන: User_Details එකේ ලොගින් වෙන්න පාවිච්චි කරන්නේ Username නම් full_name වෙනුවට Username කියලා වෙනස් කරන්න
         Stashed changes
            string query = "SELECT COUNT(*) FROM User_Details WHERE full_name=@name AND password_hash=@password";

            try
            {
     Updated upstream
                // 1. Api kalin hadapu class eken object ekak hadagannawa

         Stashed changes
                DBConnection db = new DBConnection();

                // 2. Class eken connection eka gannawa
                using (SqlConnection con = db.getDBConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                        // Connection eka open karanawa
                        con.Open();

                        int userCount = (int)cmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            // 3. 🎯 ලොගින් එක සාර්ථක වුණු ගමන්ම Textbox එකේ තියෙන නම අපේ Variable එකට සේව් කළා
                            LoggedInUser = txtUsername.Text.Trim();

                            MessageBox.Show(
                                "Login Successful! Welcome Back to GymCare",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            detailsForm details =
                                new detailsForm();

                            details.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Invalid Username or Password",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            txtUsername.Clear();
                            txtPassword.Clear();
                            txtUsername.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void homePage_Load(object sender, EventArgs e)
        {
            // හිස්ව තබන්න
        }
    }
}