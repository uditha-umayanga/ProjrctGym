using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class UC_workout : UserControl
    {
        public UC_workout()
        {
            InitializeComponent();
        }

        
        private void UC_workout_Load(object sender, EventArgs e)
        {
            
            LoadUserWorkoutPlans();
        }

        private void LoadUserWorkoutPlans()
        {
            
            string currentUsername = homePage.LoggedInUser;

            if (string.IsNullOrEmpty(currentUsername))
            {
                MessageBox.Show("No logged in user found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            DBConnection db = new DBConnection();

            
            string query = @"
                SELECT 
                    uh.Username, 
                    pe.ExerciseName, 
                    pe.Sets, 
                    pe.RepsOrDuration
                FROM dbo.User_Health_Details uh
                INNER JOIN dbo.WorkoutPlans wp 
                    ON uh.ActivityLevel = wp.ActivityLevel 
                    AND uh.Gender = wp.Gender
                INNER JOIN dbo.PlanExercises pe 
                    ON wp.PlanID = pe.PlanID
                WHERE uh.Username = @Username 
                  AND uh.BMI BETWEEN wp.MinBMI AND wp.MaxBMI;";

            try
            {
                using (SqlConnection con = db.getDBConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // @Username පැරාමීටර් එකට ලොග් වුණු යූසර්ව ආදේශ කරනවා
                        cmd.Parameters.AddWithValue("@Username", currentUsername);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            // 4. GridView එකට ඩේටා ටේබල් එක බයින්ඩ් කරනවා
                            // 💡 ඔයාගේ ඩිසයින් එකේ තියෙන Grid එකේ නම dataGridView1 නිසා ඒක එහෙම්ම තිබ්බා
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading workouts: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}