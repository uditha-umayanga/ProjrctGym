namespace ProjrctGym
{
    partial class UC_nutrition
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.dgvNutrition = new System.Windows.Forms.DataGridView();
            this.lblGoal = new System.Windows.Forms.Label();
            this.lblIntensity = new System.Windows.Forms.Label();
            this.cmbGoal = new System.Windows.Forms.ComboBox();
            this.cmbIntensity = new System.Windows.Forms.ComboBox();
            this.btnGetPlan = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNutrition)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvNutrition
            // 
            this.dgvNutrition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNutrition.Location = new System.Drawing.Point(351, 100);
            this.dgvNutrition.Name = "dgvNutrition";
            this.dgvNutrition.RowHeadersWidth = 51;
            this.dgvNutrition.Size = new System.Drawing.Size(410, 214);
            this.dgvNutrition.TabIndex = 0;
            // 
            // lblGoal
            // 
            this.lblGoal.AutoSize = true;
            this.lblGoal.Location = new System.Drawing.Point(41, 61);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new System.Drawing.Size(69, 17);
            this.lblGoal.TabIndex = 1;
            this.lblGoal.Text = "Your goal";
            // 
            // lblIntensity
            // 
            this.lblIntensity.AutoSize = true;
            this.lblIntensity.Location = new System.Drawing.Point(41, 124);
            this.lblIntensity.Name = "lblIntensity";
            this.lblIntensity.Size = new System.Drawing.Size(148, 17);
            this.lblIntensity.TabIndex = 2;
            this.lblIntensity.Text = "How intense get result";
            // 
            // cmbGoal
            // 
            this.cmbGoal.FormattingEnabled = true;
            this.cmbGoal.Location = new System.Drawing.Point(197, 61);
            this.cmbGoal.Name = "cmbGoal";
            this.cmbGoal.Size = new System.Drawing.Size(121, 24);
            this.cmbGoal.TabIndex = 3;
            // 
            // cmbIntensity
            // 
            this.cmbIntensity.FormattingEnabled = true;
            this.cmbIntensity.Location = new System.Drawing.Point(197, 124);
            this.cmbIntensity.Name = "cmbIntensity";
            this.cmbIntensity.Size = new System.Drawing.Size(121, 24);
            this.cmbIntensity.TabIndex = 4;
            // 
            // btnGetPlan
            // 
            this.btnGetPlan.Location = new System.Drawing.Point(44, 197);
            this.btnGetPlan.Name = "btnGetPlan";
            this.btnGetPlan.Size = new System.Drawing.Size(97, 24);
            this.btnGetPlan.TabIndex = 5;
            this.btnGetPlan.Text = "Get your plan";
            this.btnGetPlan.UseVisualStyleBackColor = true;
            this.btnGetPlan.Click += new System.EventHandler(this.btnGetPlan_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(371, 37);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(69, 17);
            this.lblSummary.TabIndex = 6;
            this.lblSummary.Text = "Your plan";
            this.lblSummary.Click += new System.EventHandler(this.lblSummary_Click);
            // 
            // UC_nutrition
            // 
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.btnGetPlan);
            this.Controls.Add(this.cmbIntensity);
            this.Controls.Add(this.cmbGoal);
            this.Controls.Add(this.lblIntensity);
            this.Controls.Add(this.lblGoal);
            this.Controls.Add(this.dgvNutrition);
            this.Name = "UC_nutrition";
            this.Size = new System.Drawing.Size(827, 418);
            this.Load += new System.EventHandler(this.UC_nutrition_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNutrition)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvNutrition;
        private System.Windows.Forms.Label lblGoal;
        private System.Windows.Forms.Label lblIntensity;
        private System.Windows.Forms.ComboBox cmbGoal;
        private System.Windows.Forms.ComboBox cmbIntensity;
        private System.Windows.Forms.Button btnGetPlan;
        private System.Windows.Forms.Label lblSummary;
    }
}