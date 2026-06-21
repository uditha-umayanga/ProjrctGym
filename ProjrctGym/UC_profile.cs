using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProjrctGym
{
    public partial class UC_profile : UserControl
    {
        private string connectionString = @"Data Source=.;Initial Catalog=GymCareDB;Integrated Security=True";
        private string currentUsername = "uditha"; // Default fallback value
        private Label lblBmiStatus; // Label to show BMI category
        private Chart chart1;

        //  Default constructor for the Visual Studio Form Designer
        public UC_profile()
        {
            InitializeComponent();
        }

        //  Custom constructor to receive the logged-in user from the Dashboard
        public UC_profile(string username)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(username))
            {
                currentUsername = username;
            }
        }

        private void UC_profile_Load(object sender, EventArgs e)
        {
            // Dynamically replace the old calendar with the new advanced chart
            panel5.Controls.Remove(monthCalendar1);
            
            chart1 = new Chart();
            ChartArea chartArea1 = new ChartArea();
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            
            Series series1 = new Series();
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            
            chart1.Location = monthCalendar1.Location;
            chart1.Size = monthCalendar1.Size;
            chart1.Dock = DockStyle.Fill;
            panel5.Controls.Add(chart1);

            LoadLatestUserMetrics();
            LoadUserGender();
            LoadChartData();
        }

        private void LoadChartData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Subquery to get the latest 8 unique days, averaging weight if multiple entries exist per day
                    string query = @"
                        SELECT * FROM (
                            SELECT TOP 8 feedback_date, AVG(today_weight) as today_weight 
                            FROM gym_feedback 
                            WHERE username = @Username 
                            GROUP BY feedback_date
                            ORDER BY feedback_date DESC
                        ) as Recent 
                        ORDER BY feedback_date ASC";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Username", currentUsername);
                    
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    chart1.Series["Series1"].Points.Clear();
                    chart1.Series["Series1"].IsValueShownAsLabel = false; // Turn off labels, rely on Tooltips for cleaner UX
                    
                    // Advanced Chart Styling
                    ChartArea ca = chart1.ChartAreas[0];
                    ca.BackColor = System.Drawing.Color.White;
                    ca.BackGradientStyle = GradientStyle.TopBottom;
                    ca.BackSecondaryColor = System.Drawing.Color.Azure; // Very soft gradient
                    
                    // X-Axis formatting for Dates
                    ca.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(240, 240, 240);
                    ca.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                    ca.AxisX.LabelStyle.Format = "MMM dd";
                    ca.AxisX.Interval = 1; // Force label for each data point
                    ca.AxisX.IntervalType = DateTimeIntervalType.Days;
                    
                    // Y-Axis formatting
                    ca.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(240, 240, 240);
                    ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                    ca.AxisY.IsStartedFromZero = false; // Auto-scale to see variations clearly
                    
                    // Series Styling
                    Series s1 = chart1.Series["Series1"];
                    s1.ChartType = SeriesChartType.Spline; // Smooth curve
                    s1.BorderWidth = 4;
                    s1.Color = System.Drawing.Color.Teal;
                    s1.ToolTip = "Date: #VALX{MMM dd}\nWeight: #VALY{0.0} kg"; // Nice hover details
                    s1.XValueType = ChartValueType.Date; // Crucial for correct timeline plotting
                    
                    // Add modern markers
                    s1.MarkerStyle = MarkerStyle.Circle;
                    s1.MarkerSize = 10;
                    s1.MarkerColor = System.Drawing.Color.White;
                    s1.MarkerBorderColor = System.Drawing.Color.Teal;
                    s1.MarkerBorderWidth = 3;

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["feedback_date"] != DBNull.Value && row["today_weight"] != DBNull.Value)
                            {
                                DateTime date = Convert.ToDateTime(row["feedback_date"]);
                                decimal weight = Convert.ToDecimal(row["today_weight"]);
                                
                                // Pass the actual DateTime object, not a string
                                s1.Points.AddXY(date, weight);
                            }
                        }
                    }
                    else
                    {
                        // Add some dummy data if no feedback is available just to show the chart is working
                        s1.Points.AddXY(DateTime.Now, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading chart data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadLatestUserMetrics()
        {
            // Pulls the absolute newest entry uploaded by this specific user, including difficulty
            string query = @"SELECT TOP 1 today_weight, today_height, workout_difficulty 
                            FROM gym_feedback 
                            WHERE username = @Username 
                            ORDER BY feedback_id DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = currentUsername;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal weight = reader["today_weight"] != DBNull.Value ? Convert.ToDecimal(reader["today_weight"]) : 0;
                                decimal height = reader["today_height"] != DBNull.Value ? Convert.ToDecimal(reader["today_height"]) : 0;

                                textWeight.Text = weight.ToString("0.0") + " kg";
                                textHeight.Text = height.ToString("0.0") + " cm";

                                // Map workout difficulty database record to the Activity Level textbox
                                if (reader["workout_difficulty"] != DBNull.Value)
                                {
                                    textActivity.Text = reader["workout_difficulty"].ToString();
                                }
                                else
                                {
                                    textActivity.Text = "--";
                                }

                                // Calculate Body Mass Index (BMI) precisely with decimal literals
                                if (height > 0)
                                {

                                    decimal heightInMeters = height / 100.0M;
                                    decimal bmi = weight / (heightInMeters * heightInMeters);

                                    textBox16.Text = bmi.ToString("0.0");
                                    UpdateBmiStatus(bmi);
                                }
                                else
                                {
                                    textBox16.Text = "0.0";
                                    UpdateBmiStatus(0);
                                }
                            }
                            else
                            {
                                textWeight.Text = "-- kg";
                                textHeight.Text = "-- cm";
                                textActivity.Text = "--";
                                textBox16.Text = "0.0";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading user profile metrics: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateBmiStatus(decimal bmi)
        {
            if (lblBmiStatus == null)
            {
                lblBmiStatus = new Label();
                lblBmiStatus.AutoSize = false;
                lblBmiStatus.Size = new System.Drawing.Size(200, 30);
                lblBmiStatus.Location = new System.Drawing.Point(60, 95); // Centered below textBox16 (which is at 107, 41)
                lblBmiStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                lblBmiStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                panel6.Controls.Add(lblBmiStatus);
                lblBmiStatus.BringToFront();
            }

            if (bmi <= 0)
            {
                lblBmiStatus.Text = "";
            }
            else if (bmi < 18.5m)
            {
                lblBmiStatus.Text = "Underweight";
                lblBmiStatus.ForeColor = System.Drawing.Color.Orange;
            }
            else if (bmi >= 18.5m && bmi < 25m)
            {
                lblBmiStatus.Text = "Normal Weight";
                lblBmiStatus.ForeColor = System.Drawing.Color.MediumSeaGreen;
            }
            else if (bmi >= 25m && bmi < 30m)
            {
                lblBmiStatus.Text = "Overweight";
                lblBmiStatus.ForeColor = System.Drawing.Color.DarkOrange;
            }
            else
            {
                lblBmiStatus.Text = "Obese";
                lblBmiStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Helper method to look up user gender properties dynamically from User_Details
        private void LoadUserGender()
        {
            string query = "SELECT TOP 1 gender FROM User_Details WHERE username = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = currentUsername;

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            textGender.Text = result.ToString();
                        }
                        else
                        {
                            textGender.Text = "Male";
                        }
                    }
                    catch
                    {
                        textGender.Text = "Male";
                    }
                }
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Generate and open the modern HTML report
                HTMLReportGenerator reportGenerator = new HTMLReportGenerator();
                reportGenerator.GenerateAndOpenReport(
                    currentUsername,
                    textWeight.Text,
                    textHeight.Text,
                    textActivity.Text,
                    textGender.Text,
                    textBox16.Text
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report eka hadaddi doshayak: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }
    }
}