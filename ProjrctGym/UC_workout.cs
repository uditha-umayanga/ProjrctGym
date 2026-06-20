using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; 

namespace ProjrctGym
{
    public partial class UC_workout : UserControl
    {
        
        private string connectionString = @"Data Source=localhost;Initial Catalog=GymCareDB;Integrated Security=True";
        private string currentUser;

        public UC_workout(string username)
        {
            InitializeComponent();
            currentUser = username;
        }

        private void UC_workout_Load(object sender, EventArgs e)
        {
            LoadWorkoutData();
        }

        private void LoadWorkoutData()
        {
            //database connection

            string query = "SELECT ExerciseName, Sets, RepsOrDuration FROM dbo.PlanExercises WHERE username = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Parameterized query ekak yawanna ona nisa SqlCommand ekak hadagamu
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // currentUser variable eka query ekata pass karanawa
                        command.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = currentUser;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            // DataGridView ekata data load karanawa
                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}