using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace ProjrctGym
{
    public partial class frmReportViewer : Form
    {
        // Data tika thiyaganna variables hadagannawa
        private string r_username, r_weight, r_height, r_activity, r_gender, r_bmi;

        // Constructor eka wenas karanawa parameters ganna puluwan wenna
        public frmReportViewer(string username, string weight, string height, string activity, string gender, string bmi)
        {
            InitializeComponent();

            r_username = username;
            r_weight = weight;
            r_height = height;
            r_activity = activity;
            r_gender = gender;
            r_bmi = bmi;
        }

        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            try
            {
                ReportDocument cryRpt = new ReportDocument();

                // Oyage report eke nama methanata danna
                string reportPath = Application.StartupPath + "\\ProfileReport.rpt";
                cryRpt.Load(reportPath);

                // Report eke hadapu Parameters walata form eken genapu data pass karanawa
                cryRpt.SetParameterValue("pUsername", r_username);
                cryRpt.SetParameterValue("pWeight", r_weight);
                cryRpt.SetParameterValue("pHeight", r_height);
                cryRpt.SetParameterValue("pActivity", r_activity);
                cryRpt.SetParameterValue("pGender", r_gender);
                cryRpt.SetParameterValue("pBMI", r_bmi);

                crystalReportViewer1.ReportSource = cryRpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report eka load kirimedi doshayak: " + ex.Message);
            }
        }
    }
}