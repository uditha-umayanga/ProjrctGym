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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNutrition)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvNutrition
            // 
            this.dgvNutrition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNutrition.Location = new System.Drawing.Point(474, 304);
            this.dgvNutrition.Name = "dgvNutrition";
            this.dgvNutrition.RowHeadersWidth = 51;
            this.dgvNutrition.Size = new System.Drawing.Size(410, 214);
            this.dgvNutrition.TabIndex = 0;
            // 
            // lblGoal
            // 
            this.lblGoal.AutoSize = true;
            this.lblGoal.Location = new System.Drawing.Point(66, 282);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new System.Drawing.Size(77, 20);
            this.lblGoal.TabIndex = 1;
            this.lblGoal.Text = "Your goal";
            // 
            // lblIntensity
            // 
            this.lblIntensity.AutoSize = true;
            this.lblIntensity.Location = new System.Drawing.Point(66, 331);
            this.lblIntensity.Name = "lblIntensity";
            this.lblIntensity.Size = new System.Drawing.Size(167, 20);
            this.lblIntensity.TabIndex = 2;
            this.lblIntensity.Text = "How intense get result";
            this.lblIntensity.Click += new System.EventHandler(this.lblIntensity_Click);
            // 
            // cmbGoal
            // 
            this.cmbGoal.FormattingEnabled = true;
            this.cmbGoal.Location = new System.Drawing.Point(274, 279);
            this.cmbGoal.Name = "cmbGoal";
            this.cmbGoal.Size = new System.Drawing.Size(121, 28);
            this.cmbGoal.TabIndex = 3;
            // 
            // cmbIntensity
            // 
            this.cmbIntensity.FormattingEnabled = true;
            this.cmbIntensity.Location = new System.Drawing.Point(274, 323);
            this.cmbIntensity.Name = "cmbIntensity";
            this.cmbIntensity.Size = new System.Drawing.Size(121, 28);
            this.cmbIntensity.TabIndex = 4;
            this.cmbIntensity.SelectedIndexChanged += new System.EventHandler(this.cmbIntensity_SelectedIndexChanged);
            // 
            // btnGetPlan
            // 
            this.btnGetPlan.Location = new System.Drawing.Point(70, 452);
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
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.Location = new System.Drawing.Point(268, 98);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(306, 32);
            this.lblSummary.TabIndex = 6;
            this.lblSummary.Text = "\"Good food,Good Mood\"";
            this.lblSummary.Click += new System.EventHandler(this.lblSummary_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Teal;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(245, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(346, 48);
            this.label1.TabIndex = 7;
            this.label1.Text = "Your Nutrition Plan";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(287, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(273, 28);
            this.label2.TabIndex = 8;
            this.label2.Text = "\"What\'s on the menu today\"";
            // 
            // UC_nutrition
            // 
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.btnGetPlan);
            this.Controls.Add(this.cmbIntensity);
            this.Controls.Add(this.cmbGoal);
            this.Controls.Add(this.lblIntensity);
            this.Controls.Add(this.lblGoal);
            this.Controls.Add(this.dgvNutrition);
            this.Name = "UC_nutrition";
            this.Size = new System.Drawing.Size(1221, 695);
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
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}