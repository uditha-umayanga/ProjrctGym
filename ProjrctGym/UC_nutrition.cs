using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ProjrctGym
{
    public partial class UC_nutrition : UserControl
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=GymCareDB;Integrated Security=True";

        public UC_nutrition()
        {
            InitializeComponent();
        }

        private void UC_nutrition_Load(object sender, EventArgs e)
        {
            // Populate the Goal combo box
            cmbGoal.Items.Clear();
            cmbGoal.Items.Add("Cut");
            cmbGoal.Items.Add("Bulk");

            // Populate the Intensity combo box
            cmbIntensity.Items.Clear();
            cmbIntensity.Items.Add("Hard");
            cmbIntensity.Items.Add("Moderate");
            cmbIntensity.Items.Add("Slow");

            // NOTE: LoadNutritionData() is intentionally NOT called here anymore.
            // The grid only populates after the user picks Goal + Intensity and clicks the button.
        }

        // ============ MAIN BUTTON CLICK ============
        private void btnGetPlan_Click(object sender, EventArgs e)
        {
            if (cmbGoal.SelectedItem == null || cmbIntensity.SelectedItem == null)
            {
                MessageBox.Show("Please select both your goal and intensity level.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string goal = cmbGoal.SelectedItem.ToString();         // "Cut" or "Bulk"
            string intensity = cmbIntensity.SelectedItem.ToString(); // "Hard","Moderate","Slow"

            GenerateNutritionPlan(goal, intensity);
        }

        // ============ CORE LOGIC ============
        private void GenerateNutritionPlan(string goal, string intensity)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Get Progress Level adjustments (calories, protein multiplier, workout days)
                    int calorieAdjust = 0;
                    decimal proteinMultiplier = 1.2m;
                    int workoutDays = 4;
                    string levelDescription = "";

                    string levelQuery = "SELECT CalorieAdjust, ProteinMultiplier, WorkoutDays, Description " +
                                         "FROM ProgressLevel WHERE LevelName = @Level AND Goal = @Goal";
                    using (SqlCommand cmd = new SqlCommand(levelQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Level", intensity);
                        cmd.Parameters.AddWithValue("@Goal", goal);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                calorieAdjust = (int)reader["CalorieAdjust"];
                                proteinMultiplier = (decimal)reader["ProteinMultiplier"];
                                workoutDays = (int)reader["WorkoutDays"];
                                levelDescription = reader["Description"].ToString();
                            }
                        }
                    }

                    // 2. Base calories by goal, adjusted by intensity
                    int baseCalories = goal == "Bulk" ? 2400 : 2000;
                    int finalCalories = baseCalories + calorieAdjust;

                    // Protein target uses a flat reference weight since weight isn't collected on this screen.
                    decimal referenceWeightKg = 70m;
                    int finalProtein = (int)(referenceWeightKg * proteinMultiplier);

                    // 3. Get matching food items from SriLankanFoodItem table
                    DataTable foodTable = new DataTable();
                    string foodQuery = "SELECT MealTime, FoodName, ServingSize, Calories, Protein_g, Carbs_g, Fat_g " +
                                        "FROM SriLankanFoodItem WHERE Category = @Goal OR Category = 'Both' " +
                                        "ORDER BY MealTime, Calories";
                    using (SqlCommand cmd = new SqlCommand(foodQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Goal", goal);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(foodTable);
                        }
                    }

                    // 4. Display results in the grid
                    DisplayPlan(goal, intensity, finalCalories, finalProtein, workoutDays, levelDescription, foodTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ============ DISPLAY RESULTS IN dgvNutrition ============
        private void DisplayPlan(string goal, string intensity, int calories, int protein,
                                  int workoutDays, string levelDescription, DataTable foodTable)
        {
            // Summary label above the grid (add a Label named lblSummary in the Designer if not already present)
            lblSummary.Text = $"Goal: {goal}   |   Intensity: {intensity}   |   " +
                               $"Target: {calories} kcal/day   |   Protein: {protein}g/day   |   " +
                               $"Workout Days: {workoutDays}/week\n{levelDescription}";

            dgvNutrition.AutoGenerateColumns = true;
            dgvNutrition.DataSource = foodTable;

            if (dgvNutrition.Columns.Count > 0)
            {
                dgvNutrition.Columns["MealTime"].HeaderText = "Meal";
                dgvNutrition.Columns["FoodName"].HeaderText = "Food";
                dgvNutrition.Columns["ServingSize"].HeaderText = "Serving";
                dgvNutrition.Columns["Calories"].HeaderText = "Calories";
                dgvNutrition.Columns["Protein_g"].HeaderText = "Protein (g)";
                dgvNutrition.Columns["Carbs_g"].HeaderText = "Carbs (g)";
                dgvNutrition.Columns["Fat_g"].HeaderText = "Fat (g)";

                dgvNutrition.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNutrition.ReadOnly = true;
                dgvNutrition.AllowUserToAddRows = false;
            }
        }

        private void lblSummary_Click(object sender, EventArgs e)
        {

        }
    }
}