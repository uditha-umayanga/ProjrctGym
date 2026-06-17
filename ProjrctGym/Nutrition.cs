using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ProjrctGym
{
    public partial class Nutrition : Form
    {
        public Nutrition()
        {
            InitializeComponent();
        }

        // මෙතඩ් එකට අපි දැනට ලොග් වුණු යූසර්ගේ නම Parameter එකක් විදිහට පාස් කරනවා
        public void LoadCombinedData(string currentUsername)
        {
            string connectionString = "Data Source=localhost;Initial Catalog=GymcareDB;Integrated Security=True;";

            // අපි Query එකට අන්තිමට WHERE uh.Username = @currentuser කියලා කෑල්ලක් දැම්මා
            string query = @"SELECT uh.Username, pe.ExerciseName, pe.Sets, pe.RepsOrDuration
                     FROM dbo.User_Health_Details uh
                     INNER JOIN dbo.WorkoutPlans wp 
                         ON uh.BMI >= wp.MinBMI 
                         AND uh.BMI <= wp.MaxBMI
                         AND uh.ActivityLevel = wp.ActivityLevel
                         AND uh.Gender = wp.Gender
                     INNER JOIN dbo.PlanExercises pe 
                         ON wp.PlanID = pe.PlanID
                     WHERE uh.Username = @currentuser"; // 👈 දැනට ලොග් වුණු යූසර් විතරක් ෆිල්ටර් කරන්න

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    // දැනට ලොග් වුණු යූසර්ගේ නම SQL එකට සේෆ් විදිහට පාස් කරනවා
                    cmd.Parameters.AddWithValue("@currentuser", currentUsername);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // GridView එකේ නම (dataGridView1 වගේ නම් ඒක දෙන්න)
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UC_workout_Load(object sender, EventArgs e)
        {
            LoadCombinedData(homePage.LoggedInUser);
        }
    }
}