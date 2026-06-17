using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ProjrctGym
{
    public partial class UC_feedback : UserControl
    {
        // 1. FIXED: ඔයාගේ ඇත්තම Server Name එක (UDITHA\udith) Connection String එකට දැම්මා මචං!
        private string connectionString = @"Data Source=UDITHA\udith;Initial Catalog=GymCareDB;Integrated Security=True;";

        // System එකට ලොග් වෙලා ඉන්න පරිශීලකයාගේ ID එක
        private int currentUserID = 1;

        public UC_feedback()
        {
            InitializeComponent();
        }

        // Submit Button (button2) Click Event
        private void button2_Click(object sender, EventArgs e)
        {
            // 1. textBox1 එකෙන් බර ලබා ගැනීම
            decimal? weight = null;
            if (decimal.TryParse(textBox1.Text, out decimal parsedWeight))
            {
                weight = parsedWeight;
            }

            // 2. checkedListBox1 එකෙන් තෝරපු අපහසුතාවය ලබා ගැනීම
            string difficulty = "Normal";
            if (checkedListBox1.CheckedItems.Count > 0)
            {
                difficulty = checkedListBox1.CheckedItems[0].ToString();
            }

            // 3. checkedListBox2 එකෙන් ටාස්ක් එක ඉවරද නැද්ද යන්න ලබා ගැනීම
            bool isComplete = false;
            if (checkedListBox2.CheckedItems.Count > 0)
            {
                isComplete = true;
            }

            // 4. richTextBox1 එකෙන් අදහස් ලබා ගැනීම
            string comments = richTextBox1.Text;

            // FIXED: SubmissionDate එකට GETDATE() කියන SQL Function එක එකතු කලා (එතකොට එදා දවස සහ වෙලාව ඔටෝ වැටෙනවා)
            string query = @"INSERT INTO feedback (UserID, TodayWeight, WorkoutDifficulty, IsTaskComplete, Comments, SubmissionDate) 
                             VALUES (@UserID, @TodayWeight, @WorkoutDifficulty, @IsTaskComplete, @Comments, GETDATE());";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", currentUserID);
                    command.Parameters.AddWithValue("@TodayWeight", (object)weight ?? DBNull.Value);
                    command.Parameters.AddWithValue("@WorkoutDifficulty", difficulty);
                    command.Parameters.AddWithValue("@IsTaskComplete", isComplete);

                    if (string.IsNullOrWhiteSpace(comments))
                    {
                        command.Parameters.AddWithValue("@Comments", System.DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Comments", comments);
                    }

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("ස්තූතියි! ඔබගේ ප්‍රතිචාරය සාර්ථකව සුරකින ලදී.", "සාර්ථකයි", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                        }
                    }
                    catch (Exception ex)
                    {
                        // කෙලින්ම එන වැරැද්ද මෙතනින් බලාගන්න පුළුවන්
                        MessageBox.Show("Database Error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Form එකේ දත්ත Clear කරන කොටස
        private void ClearForm()
        {
            textBox1.Clear();

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }

            for (int i = 0; i < checkedListBox2.Items.Count; i++)
            {
                checkedListBox2.SetItemChecked(i, false);
            }

            richTextBox1.Clear();
        }
    }
}