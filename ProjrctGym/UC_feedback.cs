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
    public partial class UC_feedback : UserControl
    {
        //  Make sure to replace '.' with your actual SQL Server Name if required
        private string connectionString = @"Data Source=localhost;Initial Catalog=GymCareDB;Integrated Security=True";
        private string currentUser;

        public UC_feedback(string username)
        {
            InitializeComponent();
            currentUser = username;
        }

        private void UC_feedback_Load(object sender, EventArgs e)
        {
            // Successfully injects your test session variable setup
            if (string.IsNullOrEmpty(UserSession.CurrentUsername))
            {
                UserSession.CurrentUsername = "uditha";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUser))
            {
                MessageBox.Show("No active user session detected. Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime feedbackDate = DateTime.Now;

            // Parse from your default text box configurations safely
            decimal weight = 0;
            decimal.TryParse(textBox3.Text, out weight);

            decimal height = 0;
            decimal.TryParse(textBox7.Text, out height);

            // Fallback extraction method for your CheckedListBox fields
            string difficulty = "Normal";
            if (checkedListBox1.CheckedItems.Count > 0)
            {
                difficulty = checkedListBox1.CheckedItems[0].ToString();
            }

            // Evaluate task checkbox item state toggle
            int isTaskComplete = 0;
            if (checkedListBox2.CheckedItems.Count > 0)
            {
                isTaskComplete = 1;
            }

            string comments = textBox1.Text;

            // Query execution setup
            string query = @"INSERT INTO gym_feedback 
                    (username, feedback_date, today_weight, today_height, workout_difficulty, is_task_complete, additional_comments) 
                    VALUES 
                    (@Username, @FeedbackDate, @Weight, @Height, @Difficulty, @IsTaskComplete, @Comments)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Methana @Username ekata 'currentUser' eka pass karanna
                    command.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = currentUser;
                    command.Parameters.Add("@FeedbackDate", SqlDbType.Date).Value = feedbackDate;
                    command.Parameters.Add("@Weight", SqlDbType.Decimal).Value = weight;
                    command.Parameters.Add("@Height", SqlDbType.Decimal).Value = height;
                    command.Parameters.Add("@Difficulty", SqlDbType.VarChar, 20).Value = difficulty;
                    command.Parameters.Add("@IsTaskComplete", SqlDbType.Bit).Value = isTaskComplete;
                    command.Parameters.Add("@Comments", SqlDbType.VarChar, -1).Value = comments;

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Feedback submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while saving data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ClearForm()
        {
            textBox3.Clear();
            textBox7.Clear();
            textBox1.Clear(); 

            // Loop and clear the checkbox items safely
            for (int i = 0; i < checkedListBox1.Items.Count; i++) checkedListBox1.SetItemChecked(i, false);
            for (int i = 0; i < checkedListBox2.Items.Count; i++) checkedListBox2.SetItemChecked(i, false);
        }

        // Keep empty event placeholders so your designer metadata map does not break
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void checkedListBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}