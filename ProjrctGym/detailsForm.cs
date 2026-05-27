using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class detailsForm : Form
    {
        public detailsForm()
        {
            InitializeComponent();
        }

        private void detailsForm_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            homePage back = new homePage();
            back.Show();
        }

        private void btnWorkoutPlan_Click(object sender, EventArgs e)
        {
           
            double weight = double.Parse(txtWeight.Text);
            double height = double.Parse(txtHeight.Text);
            int workHours = int.Parse(txtWorkHours.Text);

          
            double heightMeters = height / 100;
            double bmi = weight / (heightMeters * heightMeters);

            string workoutPlan = "🏋️‍♂️  YOUR PERSONALIZED WORKOUT PLAN  🏋️‍♂️\n";
            workoutPlan += "--------------------------------------------------------\n\n";

          
            if (bmi < 18.5)
            {
                workoutPlan += "🎯 Primary Goal: Muscle Gain & Hypertrophy\n\n";
                workoutPlan += "• Focus heavily on compound strength training movements.\n";
                workoutPlan += "• Implement progressive overload (gradually increase weights).\n";
                workoutPlan += "• Keep cardio sessions minimal to preserve calories for growth.\n";
            }
            else if (bmi >= 18.5 && bmi < 25.0)
            {
                workoutPlan += "🎯 Primary Goal: Fitness Maintenance & Conditioning\n\n";
                workoutPlan += "• Maintain a balanced routine mixing weight lifting and cardio.\n";
                workoutPlan += "• Aim for 3 to 4 days of target weight training per week.\n";
                workoutPlan += "• Include 1 to 2 days of moderate-intensity steady-state cardio.\n";
            }
            else
            {
                workoutPlan += "🎯 Primary Goal: Fat Loss & Lean Muscle Retention\n\n";
                workoutPlan += "• Prioritize high-intensity training splits.\n";
                workoutPlan += "• Focus on heavy compound movements to keep metabolic rate high.\n";
                workoutPlan += "• Incorporate scheduled cardio or HIIT at the end of workouts.\n";
            }

           
            workoutPlan += "\n⏱️ Weekly Schedule Recommendation:\n\n";
            if (workHours > 50)
            {
                workoutPlan += "• Setup: High-Efficiency Express Routine.\n";
                workoutPlan += "• Frequency: 2-3 times a week.\n";
                workoutPlan += "• Style: 30-minute intense full-body circuits.\n";
            }
            else
            {
                workoutPlan += "• Setup: Standard Split Routine.\n";
                workoutPlan += "• Frequency: 4 days a week.\n";
                workoutPlan += "• Style: Upper/Lower or Push/Pull/Legs program structure.\n";
            }

           
            MessageBox.Show(workoutPlan, "GymCare Fitness Engine", MessageBoxButtons.OK, MessageBoxIcon.None);

            
            SaveUserDetailsToDatabase(weight, height, workHours);
        }
      
       private void btnNutritionPlan_Click(object sender, EventArgs e)
        {
           
            double weight = double.Parse(txtWeight.Text);
            double height = double.Parse(txtHeight.Text);
            int workHours = int.Parse(txtWorkHours.Text);

           
            double heightMeters = height / 100;
            double bmi = weight / (heightMeters * heightMeters);

            string nutritionPlan = "🥗  YOUR PERSONALIZED NUTRITION PLAN  🥗\n";
            nutritionPlan += "--------------------------------------------------------\n\n";

          
            if (bmi < 18.5)
            {
                nutritionPlan += "🎯 Target Strategy: Caloric Surplus\n\n";
                nutritionPlan += "• Aim for a clean caloric surplus to safely gain healthy mass.\n";
                nutritionPlan += "• Increase lean protein intake using eggs, poultry, fish, and nuts.\n";
                nutritionPlan += "• Fuel your heavy workout sessions with clean, complex carbohydrates.\n";
                nutritionPlan += "• Eat smaller, high-frequency meals throughout your day.\n";
            }
            else if (bmi >= 18.5 && bmi < 25.0)
            {
                nutritionPlan += "🎯 Target Strategy: Caloric Maintenance\n\n";
                nutritionPlan += "• Consume a balanced nutrition profile to sustain performance.\n";
                nutritionPlan += "• Keep an even macro distribution of proteins, healthy fats, and carbs.\n";
                nutritionPlan += "• Prioritize whole foods over pre-processed snack options.\n";
                nutritionPlan += "• Ensure optimal daily hydration levels based on target activity.\n";
            }
            else
            {
                nutritionPlan += "🎯 Target Strategy: Controlled Caloric Deficit\n\n";
                nutritionPlan += "• Implement a mild caloric deficit to promote steady fat loss.\n";
                nutritionPlan += "• Increase fibrous vegetable choices and lean dietary protein intake.\n";
                nutritionPlan += "• Strongly minimize fast-acting sugars, sodas, and empty simple carbs.\n";
                nutritionPlan += "• Manage overall serving sizes carefully during primary daily meals.\n";
            }

            
            MessageBox.Show(nutritionPlan, "GymCare Nutrition Engine", MessageBoxButtons.OK, MessageBoxIcon.None);

         
            SaveUserDetailsToDatabase(weight, height, workHours);
        }

        
        private void SaveUserDetailsToDatabase(double weight, double height, int workHours)
        {
            int currentUserId = 123; 
            string connectionString = @"Data Source=DESKTOP-DK6VUN0;Initial Catalog=GymCareDB;Integrated Security=True;";
            string query = "INSERT INTO userDetails (id, weight, height, work_hours) VALUES (@id, @weight, @height, @work_hours)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                        cmd.Parameters.AddWithValue("@weight", weight);
                        cmd.Parameters.AddWithValue("@height", height);
                        cmd.Parameters.AddWithValue("@work_hours", workHours);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
               
            }
        }
    }
}