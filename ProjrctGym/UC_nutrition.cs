using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ProjrctGym
{
    public partial class UC_nutrition : UserControl
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=GymCareDB;Integrated Security=True";
        private string currentUser;

        public UC_nutrition(string username)
        {
            InitializeComponent();
            currentUser = username;
        }

        private void UC_nutrition_Load(object sender, EventArgs e)
        {
            StyleUI();
           
            cmbGoal.Items.Clear();
            cmbGoal.Items.Add("Cut");
            cmbGoal.Items.Add("Bulk");

            
            cmbIntensity.Items.Clear();
            cmbIntensity.Items.Add("Hard");
            cmbIntensity.Items.Add("Moderate");
            cmbIntensity.Items.Add("Slow");

        }

        private void StyleUI()
        {
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            // --- Left Card: Settings ---
            Panel leftCard = new Panel();
            leftCard.BackColor = System.Drawing.Color.White;
            leftCard.Location = new System.Drawing.Point(20, 20);
            leftCard.Size = new System.Drawing.Size(280, this.Height - 40);
            leftCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.Controls.Add(leftCard);

            // Title for Left Card
            Label leftTitle = new Label();
            leftTitle.Text = "Build Your Plan";
            leftTitle.Font = new System.Drawing.Font("Segoe UI Black", 16F, System.Drawing.FontStyle.Bold);
            leftTitle.ForeColor = System.Drawing.Color.Teal;
            leftTitle.AutoSize = true;
            leftTitle.Location = new System.Drawing.Point(20, 20);
            leftCard.Controls.Add(leftTitle);

            // Move existing controls to Left Card
            this.Controls.Remove(lblGoal);
            this.Controls.Remove(cmbGoal);
            this.Controls.Remove(lblIntensity);
            this.Controls.Remove(cmbIntensity);
            this.Controls.Remove(btnGetPlan);

            leftCard.Controls.Add(lblGoal);
            leftCard.Controls.Add(cmbGoal);
            leftCard.Controls.Add(lblIntensity);
            leftCard.Controls.Add(cmbIntensity);
            leftCard.Controls.Add(btnGetPlan);

            // Style Left Controls
            lblGoal.Text = "Fitness Goal";
            lblGoal.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            lblGoal.Location = new System.Drawing.Point(20, 80);

            cmbGoal.Location = new System.Drawing.Point(20, 105);
            cmbGoal.Size = new System.Drawing.Size(240, 30);
            cmbGoal.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbGoal.DropDownStyle = ComboBoxStyle.DropDownList;

            lblIntensity.Text = "Workout Intensity";
            lblIntensity.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            lblIntensity.Location = new System.Drawing.Point(20, 150);

            cmbIntensity.Location = new System.Drawing.Point(20, 175);
            cmbIntensity.Size = new System.Drawing.Size(240, 30);
            cmbIntensity.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbIntensity.DropDownStyle = ComboBoxStyle.DropDownList;

            btnGetPlan.Text = "Generate Nutrition Plan";
            btnGetPlan.BackColor = System.Drawing.Color.Teal;
            btnGetPlan.ForeColor = System.Drawing.Color.White;
            btnGetPlan.FlatStyle = FlatStyle.Flat;
            btnGetPlan.FlatAppearance.BorderSize = 0;
            btnGetPlan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnGetPlan.Location = new System.Drawing.Point(20, 240);
            btnGetPlan.Size = new System.Drawing.Size(240, 45);
            btnGetPlan.Cursor = Cursors.Hand;

            // --- Right Card: Data Grid ---
            Panel rightCard = new Panel();
            rightCard.BackColor = System.Drawing.Color.White;
            rightCard.Location = new System.Drawing.Point(320, 20);
            rightCard.Size = new System.Drawing.Size(this.Width - 340, this.Height - 40);
            rightCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(rightCard);

            // Move existing controls to Right Card
            this.Controls.Remove(lblSummary);
            this.Controls.Remove(dgvNutrition);
            rightCard.Controls.Add(lblSummary);
            rightCard.Controls.Add(dgvNutrition);

            // Style Right Controls
            lblSummary.Text = "Select your goal and intensity to see your personalized plan here.";
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            lblSummary.ForeColor = System.Drawing.Color.DimGray;
            lblSummary.Location = new System.Drawing.Point(20, 20);
            lblSummary.AutoSize = true;

            // Style the DataGridView
            dgvNutrition.Location = new System.Drawing.Point(20, 80);
            dgvNutrition.Size = new System.Drawing.Size(rightCard.Width - 40, rightCard.Height - 100);
            dgvNutrition.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            
            dgvNutrition.BackgroundColor = System.Drawing.Color.White;
            dgvNutrition.BorderStyle = BorderStyle.None;
            dgvNutrition.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNutrition.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.LightSeaGreen;
            dgvNutrition.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvNutrition.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvNutrition.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            dgvNutrition.DefaultCellStyle.Padding = new Padding(5);
            
            dgvNutrition.RowHeadersVisible = false;
            dgvNutrition.EnableHeadersVisualStyles = false;
            
            dgvNutrition.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvNutrition.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
            dgvNutrition.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvNutrition.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dgvNutrition.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvNutrition.ColumnHeadersHeight = 40;
            
            dgvNutrition.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNutrition.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNutrition.ReadOnly = true;
            dgvNutrition.AllowUserToAddRows = false;
            dgvNutrition.RowTemplate.Height = 40;
        }

       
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

       
        private void GenerateNutritionPlan(string goal, string intensity)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Mulinma Current User ge Weight eka Database eken ganna
                    decimal userWeight = 70m; // Default value ekak thiyagamu
                    string weightQuery = "SELECT TOP 1 today_weight FROM gym_feedback WHERE username = @Username ORDER BY feedback_date DESC";
                    using (SqlCommand cmdWeight = new SqlCommand(weightQuery, conn))
                    {
                        cmdWeight.Parameters.AddWithValue("@Username", currentUser);
                        object result = cmdWeight.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            userWeight = Convert.ToDecimal(result);
                        }
                    }

                    // Get Progress Level adjustments (calories, protein multiplier, workout days)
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

                    // Base calories by goal, adjusted by intensity
                    int baseCalories = goal == "Bulk" ? 2400 : 2000;
                    int finalCalories = baseCalories + calorieAdjust;

                    // 2. Dan Hardcoded 70kg wenuwata, User ge aththa weight eka use karanawa
                    int finalProtein = (int)(userWeight * proteinMultiplier);

                    // Get matching food items from SriLankanFoodItem table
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

                    DisplayPlan(goal, intensity, finalCalories, finalProtein, workoutDays, levelDescription, foodTable);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       
        private void DisplayPlan(string goal, string intensity, int calories, int protein,
                                  int workoutDays, string levelDescription, DataTable foodTable)
        {
            // Summary label above the grid
            lblSummary.Text = $"Goal: {goal}   |   Intensity: {intensity}   |   " +
                               $"Target: {calories} kcal/day   |   Protein: {protein}g/day   |   " +
                               $"Workout Days: {workoutDays}/week\n{levelDescription}";
            lblSummary.ForeColor = System.Drawing.Color.Teal;
            lblSummary.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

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