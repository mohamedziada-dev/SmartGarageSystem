namespace SmartGarageSystem
{
    partial class FormCalculator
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblDuration = new System.Windows.Forms.Label();
            this.nudDuration = new System.Windows.Forms.NumericUpDown();
            this.grpPlan = new System.Windows.Forms.GroupBox();
            this.rdoHourly = new System.Windows.Forms.RadioButton();
            this.rdoDaily = new System.Windows.Forms.RadioButton();
            this.rdoWeekly = new System.Windows.Forms.RadioButton();
            this.rdoMonthly = new System.Windows.Forms.RadioButton();
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.chkWash = new System.Windows.Forms.CheckBox();
            this.nudWashCount = new System.Windows.Forms.NumericUpDown();
            this.chkCovered = new System.Windows.Forms.CheckBox();
            this.nudCoveredCount = new System.Windows.Forms.NumericUpDown();
            this.chkEvCharge = new System.Windows.Forms.CheckBox();
            this.nudEvChargeCount = new System.Windows.Forms.NumericUpDown();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPlanInfo = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).BeginInit();
            this.grpPlan.SuspendLayout();
            this.grpExtras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWashCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCoveredCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEvChargeCount)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(12, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(390, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Subscription and Services Calculator";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(12, 61);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(69, 16);
            this.lblStartDate.TabIndex = 1;
            this.lblStartDate.Text = "Start Date:";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "dd/MM/yyyy";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(87, 58);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(130, 22);
            this.dtpStart.TabIndex = 2;
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(247, 61);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(203, 16);
            this.lblDuration.TabIndex = 3;
            this.lblDuration.Text = "Plan Count (Hrs/Days/Wks/Mos):";
            // 
            // nudDuration
            // 
            this.nudDuration.Location = new System.Drawing.Point(457, 58);
            this.nudDuration.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.nudDuration.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDuration.Name = "nudDuration";
            this.nudDuration.Size = new System.Drawing.Size(55, 22);
            this.nudDuration.TabIndex = 4;
            this.nudDuration.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // grpPlan
            // 
            this.grpPlan.Controls.Add(this.rdoHourly);
            this.grpPlan.Controls.Add(this.rdoDaily);
            this.grpPlan.Controls.Add(this.rdoWeekly);
            this.grpPlan.Controls.Add(this.rdoMonthly);
            this.grpPlan.Location = new System.Drawing.Point(12, 98);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new System.Drawing.Size(215, 175);
            this.grpPlan.TabIndex = 5;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Subscription Plan";
            // 
            // rdoHourly
            // 
            this.rdoHourly.AutoSize = true;
            this.rdoHourly.Location = new System.Drawing.Point(15, 30);
            this.rdoHourly.Name = "rdoHourly";
            this.rdoHourly.Size = new System.Drawing.Size(123, 20);
            this.rdoHourly.TabIndex = 0;
            this.rdoHourly.Text = "Hourly (10 EGP)";
            // 
            // rdoDaily
            // 
            this.rdoDaily.AutoSize = true;
            this.rdoDaily.Location = new System.Drawing.Point(15, 65);
            this.rdoDaily.Name = "rdoDaily";
            this.rdoDaily.Size = new System.Drawing.Size(115, 20);
            this.rdoDaily.TabIndex = 1;
            this.rdoDaily.Text = "Daily (50 EGP)";
            // 
            // rdoWeekly
            // 
            this.rdoWeekly.AutoSize = true;
            this.rdoWeekly.Location = new System.Drawing.Point(15, 100);
            this.rdoWeekly.Name = "rdoWeekly";
            this.rdoWeekly.Size = new System.Drawing.Size(137, 20);
            this.rdoWeekly.TabIndex = 2;
            this.rdoWeekly.Text = "Weekly (300 EGP)";
            // 
            // rdoMonthly
            // 
            this.rdoMonthly.AutoSize = true;
            this.rdoMonthly.Checked = true;
            this.rdoMonthly.Location = new System.Drawing.Point(15, 135);
            this.rdoMonthly.Name = "rdoMonthly";
            this.rdoMonthly.Size = new System.Drawing.Size(144, 20);
            this.rdoMonthly.TabIndex = 3;
            this.rdoMonthly.TabStop = true;
            this.rdoMonthly.Text = "Monthly (1000 EGP)";
            // 
            // grpExtras
            // 
            this.grpExtras.Controls.Add(this.chkWash);
            this.grpExtras.Controls.Add(this.nudWashCount);
            this.grpExtras.Controls.Add(this.chkCovered);
            this.grpExtras.Controls.Add(this.nudCoveredCount);
            this.grpExtras.Controls.Add(this.chkEvCharge);
            this.grpExtras.Controls.Add(this.nudEvChargeCount);
            this.grpExtras.Location = new System.Drawing.Point(242, 98);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Size = new System.Drawing.Size(280, 175);
            this.grpExtras.TabIndex = 6;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Extra Services";
            // 
            // chkWash
            // 
            this.chkWash.AutoSize = true;
            this.chkWash.Location = new System.Drawing.Point(15, 35);
            this.chkWash.Name = "chkWash";
            this.chkWash.Size = new System.Drawing.Size(151, 20);
            this.chkWash.TabIndex = 0;
            this.chkWash.Text = "Car Wash (+50 EGP)";
            // 
            // nudWashCount
            // 
            this.nudWashCount.Location = new System.Drawing.Point(210, 32);
            this.nudWashCount.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudWashCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudWashCount.Name = "nudWashCount";
            this.nudWashCount.Size = new System.Drawing.Size(55, 22);
            this.nudWashCount.TabIndex = 1;
            this.nudWashCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkCovered
            // 
            this.chkCovered.AutoSize = true;
            this.chkCovered.Location = new System.Drawing.Point(15, 80);
            this.chkCovered.Name = "chkCovered";
            this.chkCovered.Size = new System.Drawing.Size(182, 20);
            this.chkCovered.TabIndex = 2;
            this.chkCovered.Text = "Covered Spot (+100 EGP)";
            // 
            // nudCoveredCount
            // 
            this.nudCoveredCount.Location = new System.Drawing.Point(210, 77);
            this.nudCoveredCount.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudCoveredCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCoveredCount.Name = "nudCoveredCount";
            this.nudCoveredCount.Size = new System.Drawing.Size(55, 22);
            this.nudCoveredCount.TabIndex = 3;
            this.nudCoveredCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkEvCharge
            // 
            this.chkEvCharge.AutoSize = true;
            this.chkEvCharge.Location = new System.Drawing.Point(15, 125);
            this.chkEvCharge.Name = "chkEvCharge";
            this.chkEvCharge.Size = new System.Drawing.Size(167, 20);
            this.chkEvCharge.TabIndex = 4;
            this.chkEvCharge.Text = "EV Charging (+80 EGP)";
            // 
            // nudEvChargeCount
            // 
            this.nudEvChargeCount.Location = new System.Drawing.Point(210, 122);
            this.nudEvChargeCount.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudEvChargeCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudEvChargeCount.Name = "nudEvChargeCount";
            this.nudEvChargeCount.Size = new System.Drawing.Size(55, 22);
            this.nudEvChargeCount.TabIndex = 5;
            this.nudEvChargeCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(12, 293);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(110, 32);
            this.btnCalc.TabIndex = 7;
            this.btnCalc.Text = "Calculate";
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(137, 293);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 32);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(437, 293);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(85, 32);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotal.Location = new System.Drawing.Point(12, 348);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(154, 28);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "Total: 0.00 EGP";
            // 
            // lblPlanInfo
            // 
            this.lblPlanInfo.AutoSize = true;
            this.lblPlanInfo.Location = new System.Drawing.Point(12, 388);
            this.lblPlanInfo.Name = "lblPlanInfo";
            this.lblPlanInfo.Size = new System.Drawing.Size(67, 16);
            this.lblPlanInfo.TabIndex = 11;
            this.lblPlanInfo.Text = "Duration: -";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.lblPlanInfo);
            this.panel1.Controls.Add(this.lblStartDate);
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.dtpStart);
            this.panel1.Controls.Add(this.btnBack);
            this.panel1.Controls.Add(this.lblDuration);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.nudDuration);
            this.panel1.Controls.Add(this.btnCalc);
            this.panel1.Controls.Add(this.grpPlan);
            this.panel1.Controls.Add(this.grpExtras);
            this.panel1.Location = new System.Drawing.Point(9, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(554, 432);
            this.panel1.TabIndex = 12;
            this.panel1.Resize += new System.EventHandler(this.panel1_Resize);
            // 
            // FormCalculator
            // 
            this.ClientSize = new System.Drawing.Size(575, 466);
            this.Controls.Add(this.panel1);
            this.Name = "FormCalculator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Garage - Subscription Calculator";
            this.Load += new System.EventHandler(this.FormCalculator_Load);
            this.Resize += new System.EventHandler(this.FormCalculator_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).EndInit();
            this.grpPlan.ResumeLayout(false);
            this.grpPlan.PerformLayout();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWashCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCoveredCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEvChargeCount)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown nudDuration;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.GroupBox grpExtras;
        private System.Windows.Forms.RadioButton rdoHourly;
        private System.Windows.Forms.RadioButton rdoDaily;
        private System.Windows.Forms.RadioButton rdoWeekly;
        private System.Windows.Forms.RadioButton rdoMonthly;
        private System.Windows.Forms.CheckBox chkWash;
        private System.Windows.Forms.NumericUpDown nudWashCount;
        private System.Windows.Forms.CheckBox chkCovered;
        private System.Windows.Forms.NumericUpDown nudCoveredCount;
        private System.Windows.Forms.CheckBox chkEvCharge;
        private System.Windows.Forms.NumericUpDown nudEvChargeCount;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPlanInfo;
        public System.Windows.Forms.Panel panel1;
    }
}
