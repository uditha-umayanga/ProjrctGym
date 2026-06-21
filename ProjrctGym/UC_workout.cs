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
            StyleUI();
            LoadWorkoutData();
        }

        private void StyleUI()
        {
            // Set UserControl background
            this.BackColor = Color.WhiteSmoke;

            // Main Container Panel to look like a Card
            Panel cardPanel = new Panel();
            cardPanel.BackColor = Color.White;
            cardPanel.Location = new Point(30, 80);
            cardPanel.Size = new Size(this.Width - 60, this.Height - 110);
            cardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(cardPanel);

            // Re-parent DataGridView to the card panel
            this.Controls.Remove(dataGridView1);
            cardPanel.Controls.Add(dataGridView1);

            // Hide the old label
            label1.Visible = false;

            // New Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Your Customized Workout Plan";
            titleLabel.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.Teal;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(30, 20);
            this.Controls.Add(titleLabel);

            // Subtitle Label
            Label subTitleLabel = new Label();
            subTitleLabel.Text = "Consistency is the key to success. Stick to your plan!";
            subTitleLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Italic);
            subTitleLabel.ForeColor = Color.Gray;
            subTitleLabel.AutoSize = true;
            subTitleLabel.Location = new Point(35, 55);
            this.Controls.Add(subTitleLabel);

            // Style the DataGridView
            dataGridView1.Location = new Point(20, 20);
            dataGridView1.Size = new Size(cardPanel.Width - 40, cardPanel.Height - 40);
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightSeaGreen;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dataGridView1.DefaultCellStyle.Padding = new Padding(5);
            
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.EnableHeadersVisualStyles = false;
            
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.ColumnHeadersHeight = 40;
            
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            
            // Adjust row height
            dataGridView1.RowTemplate.Height = 45;
            
            // Bring elements to front
            titleLabel.BringToFront();
            subTitleLabel.BringToFront();
        }

        private void LoadWorkoutData()
        {
            //database connection

            string query = "SELECT ExerciseName, Sets, RepsOrDuration FROM dbo.PlanExercises";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);


                        dataGridView1.DataSource = dataTable;
                        
                        // Clean up column names dynamically if needed
                        if (dataGridView1.Columns.Contains("ExerciseName"))
                            dataGridView1.Columns["ExerciseName"].HeaderText = "Exercise Name";
                        if (dataGridView1.Columns.Contains("RepsOrDuration"))
                            dataGridView1.Columns["RepsOrDuration"].HeaderText = "Reps / Duration";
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
