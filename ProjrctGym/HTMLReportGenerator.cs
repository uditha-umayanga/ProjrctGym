using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Diagnostics;

namespace ProjrctGym
{
    public class HTMLReportGenerator
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=GymCareDB;Integrated Security=True";

        public void GenerateAndOpenReport(string username, string weight, string height, string activity, string gender, string bmiValue)
        {
            try
            {
                // Parse BMI to determine status
                double bmi = 0;
                double.TryParse(bmiValue, out bmi);
                string bmiStatus = "Normal";
                string bmiColor = "#10b981"; // Emerald green

                if (bmi < 18.5) { bmiStatus = "Underweight"; bmiColor = "#f59e0b"; } // Amber
                else if (bmi >= 25 && bmi < 30) { bmiStatus = "Overweight"; bmiColor = "#f97316"; } // Orange
                else if (bmi >= 30) { bmiStatus = "Obese"; bmiColor = "#ef4444"; } // Red

                // Fetch recent history
                StringBuilder historyHtml = new StringBuilder();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT TOP 10 feedback_date, today_weight 
                        FROM gym_feedback 
                        WHERE username = @Username 
                        ORDER BY feedback_date DESC";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime date = Convert.ToDateTime(reader["feedback_date"]);
                                decimal w = Convert.ToDecimal(reader["today_weight"]);
                                historyHtml.Append($@"
                                    <tr>
                                        <td style='padding: 12px; border-bottom: 1px solid #e5e7eb;'>{date.ToString("MMM dd, yyyy")}</td>
                                        <td style='padding: 12px; border-bottom: 1px solid #e5e7eb; font-weight: 600; color: #0f766e;'>{w.ToString("0.0")} kg</td>
                                    </tr>");
                            }
                        }
                    }
                }

                if (historyHtml.Length == 0)
                {
                    historyHtml.Append("<tr><td colspan='2' style='padding: 12px; text-align: center; color: #6b7280;'>No recent feedback history found.</td></tr>");
                }

                string html = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>GymCare Profile Report - {username}</title>
    <link href='https://fonts.googleapis.com/css2?family=Inter:wght@400;600;800&display=swap' rel='stylesheet'>
    <style>
        body {{
            font-family: 'Inter', sans-serif;
            background-color: #f3f4f6;
            margin: 0;
            padding: 40px;
            color: #1f2937;
        }}
        .container {{
            max-width: 800px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 16px;
            box-shadow: 0 10px 25px rgba(0, 0, 0, 0.05);
            overflow: hidden;
        }}
        .header {{
            background: linear-gradient(135deg, #0d9488 0%, #0f766e 100%);
            color: white;
            padding: 40px;
            text-align: center;
        }}
        .header h1 {{
            margin: 0;
            font-size: 2.5rem;
            font-weight: 800;
        }}
        .header p {{
            margin: 10px 0 0 0;
            font-size: 1.1rem;
            opacity: 0.9;
        }}
        .content {{
            padding: 40px;
        }}
        .grid {{
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 20px;
            margin-bottom: 40px;
        }}
        .card {{
            background: #f8fafc;
            padding: 20px;
            border-radius: 12px;
            border: 1px solid #e2e8f0;
        }}
        .card h3 {{
            margin: 0 0 10px 0;
            color: #64748b;
            font-size: 0.9rem;
            text-transform: uppercase;
            letter-spacing: 0.05em;
        }}
        .card .value {{
            font-size: 1.8rem;
            font-weight: 800;
            color: #0f766e;
        }}
        .bmi-card {{
            grid-column: span 2;
            background: #f0fdfa;
            border-color: #ccfbf1;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }}
        .bmi-value {{
            font-size: 3rem;
            font-weight: 800;
            color: #0d9488;
        }}
        .bmi-status {{
            background: {bmiColor};
            color: white;
            padding: 8px 16px;
            border-radius: 999px;
            font-weight: 600;
            font-size: 1.1rem;
        }}
        table {{
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }}
        th {{
            background: #f8fafc;
            padding: 12px;
            text-align: left;
            font-weight: 600;
            color: #475569;
            border-bottom: 2px solid #e2e8f0;
        }}
        .footer {{
            text-align: center;
            padding: 20px;
            color: #94a3b8;
            font-size: 0.9rem;
            border-top: 1px solid #f1f5f9;
        }}
        @media print {{
            body {{ background: white; padding: 0; }}
            .container {{ box-shadow: none; max-width: 100%; border-radius: 0; }}
            .header {{ -webkit-print-color-adjust: exact; print-color-adjust: exact; }}
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>GymCare Profile Report</h1>
            <p>Comprehensive health & fitness overview for <strong>{username}</strong></p>
        </div>
        
        <div class='content'>
            <div class='grid'>
                <div class='card bmi-card'>
                    <div>
                        <h3>Body Mass Index (BMI)</h3>
                        <div class='bmi-value'>{bmiValue}</div>
                    </div>
                    <div class='bmi-status'>{bmiStatus}</div>
                </div>

                <div class='card'>
                    <h3>Current Weight</h3>
                    <div class='value'>{weight}</div>
                </div>
                <div class='card'>
                    <h3>Height</h3>
                    <div class='value'>{height}</div>
                </div>
                <div class='card'>
                    <h3>Activity Level</h3>
                    <div class='value'>{activity}</div>
                </div>
                <div class='card'>
                    <h3>Gender</h3>
                    <div class='value'>{gender}</div>
                </div>
            </div>

            <h2 style='color: #1e293b; margin-bottom: 15px;'>Recent Progress (Last 10 Records)</h2>
            <table>
                <thead>
                    <tr>
                        <th>Date</th>
                        <th>Recorded Weight</th>
                    </tr>
                </thead>
                <tbody>
                    {historyHtml.ToString()}
                </tbody>
            </table>
        </div>

        <div class='footer'>
            Generated on {DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt")} • GymCare Management System
        </div>
    </div>
</body>
</html>";

                // Save HTML to temp file
                string htmlFilePath = Path.Combine(Path.GetTempPath(), $"GymCare_Report_{username}_{DateTime.Now.Ticks}.html");
                File.WriteAllText(htmlFilePath, html);

                // Define the PDF output path in the user's Downloads folder
                string pdfFileName = $"GymCare_Report_{username}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.pdf";
                string pdfFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", pdfFileName);

                // Find MS Edge executable path
                string edgePath = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";
                if (!File.Exists(edgePath))
                {
                    edgePath = @"C:\Program Files\Microsoft\Edge\Application\msedge.exe";
                }
                
                if (File.Exists(edgePath))
                {
                    // Convert HTML to PDF using Edge Headless
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = edgePath,
                        Arguments = $"--headless --disable-gpu --print-to-pdf=\"{pdfFilePath}\" \"{htmlFilePath}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process p = Process.Start(psi))
                    {
                        p.WaitForExit(10000); // Wait up to 10 seconds
                    }

                    if (File.Exists(pdfFilePath))
                    {
                        // Open the generated PDF
                        Process.Start(new ProcessStartInfo(pdfFilePath) { UseShellExecute = true });
                        System.Windows.Forms.MessageBox.Show($"Report downloaded successfully to your Downloads folder!\n\nFile: {pdfFileName}", "Download Complete", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Fallback to HTML if PDF generation somehow failed
                        Process.Start(new ProcessStartInfo(htmlFilePath) { UseShellExecute = true });
                    }
                }
                else
                {
                    // Fallback to HTML if Edge is not found
                    Process.Start(new ProcessStartInfo(htmlFilePath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error generating HTML report: " + ex.Message, "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
    }
}
