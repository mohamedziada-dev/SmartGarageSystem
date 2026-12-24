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
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.rdoHourly = new System.Windows.Forms.RadioButton();
            this.rdoDaily = new System.Windows.Forms.RadioButton();
            this.rdoWeekly = new System.Windows.Forms.RadioButton();
            this.rdoMonthly = new System.Windows.Forms.RadioButton();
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
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Subscription and Services Calculator";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Text = "Start Date:";
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Location = new System.Drawing.Point(25, 58);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.CustomFormat = "dd/MM/yyyy";
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Location = new System.Drawing.Point(100, 55);
            this.dtpStart.Size = new System.Drawing.Size(130, 23);
            this.lblDuration.AutoSize = true;
            this.lblDuration.Text = "Plan Count (Hrs/Days/Wks/Mos):";
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Location = new System.Drawing.Point(260, 58);
            this.nudDuration.Maximum = new decimal(new int[] {24, 0, 0, 0});
            this.nudDuration.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudDuration.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudDuration.Name = "nudDuration";
            this.nudDuration.Location = new System.Drawing.Point(470, 55);
            this.nudDuration.Size = new System.Drawing.Size(55, 23);
            this.grpPlan.Text = "Subscription Plan";
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Location = new System.Drawing.Point(25, 95);
            this.grpPlan.Size = new System.Drawing.Size(215, 175);
            this.grpExtras.Text = "Extra Services";
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Location = new System.Drawing.Point(255, 95);
            this.grpExtras.Size = new System.Drawing.Size(280, 175);
            this.rdoHourly.AutoSize = true;
            this.rdoHourly.Text = "Hourly (10 EGP)";
            this.rdoHourly.Name = "rdoHourly";
            this.rdoHourly.Location = new System.Drawing.Point(15, 30);
            this.rdoDaily.AutoSize = true;
            this.rdoDaily.Text = "Daily (50 EGP)";
            this.rdoDaily.Name = "rdoDaily";
            this.rdoDaily.Location = new System.Drawing.Point(15, 65);
            this.rdoWeekly.AutoSize = true;
            this.rdoWeekly.Text = "Weekly (300 EGP)";
            this.rdoWeekly.Name = "rdoWeekly";
            this.rdoWeekly.Location = new System.Drawing.Point(15, 100);
            this.rdoMonthly.AutoSize = true;
            this.rdoMonthly.Text = "Monthly (1000 EGP)";
            this.rdoMonthly.Checked = true;
            this.rdoMonthly.Name = "rdoMonthly";
            this.rdoMonthly.Location = new System.Drawing.Point(15, 135);
            this.chkWash.AutoSize = true;
            this.chkWash.Text = "Car Wash (+50 EGP)";
            this.chkWash.Name = "chkWash";
            this.chkWash.Location = new System.Drawing.Point(15, 35);
            this.nudWashCount.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.nudWashCount.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudWashCount.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudWashCount.Name = "nudWashCount";
            this.nudWashCount.Location = new System.Drawing.Point(210, 32);
            this.nudWashCount.Size = new System.Drawing.Size(55, 23);
            this.chkCovered.AutoSize = true;
            this.chkCovered.Text = "Covered Spot (+100 EGP)";
            this.chkCovered.Name = "chkCovered";
            this.chkCovered.Location = new System.Drawing.Point(15, 80);
            this.nudCoveredCount.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.nudCoveredCount.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudCoveredCount.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudCoveredCount.Name = "nudCoveredCount";
            this.nudCoveredCount.Location = new System.Drawing.Point(210, 77);
            this.nudCoveredCount.Size = new System.Drawing.Size(55, 23);
            this.chkEvCharge.AutoSize = true;
            this.chkEvCharge.Text = "EV Charging (+80 EGP)";
            this.chkEvCharge.Name = "chkEvCharge";
            this.chkEvCharge.Location = new System.Drawing.Point(15, 125);
            this.nudEvChargeCount.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.nudEvChargeCount.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudEvChargeCount.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudEvChargeCount.Name = "nudEvChargeCount";
            this.nudEvChargeCount.Location = new System.Drawing.Point(210, 122);
            this.nudEvChargeCount.Size = new System.Drawing.Size(55, 23);
            this.btnCalc.Text = "Calculate";
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Location = new System.Drawing.Point(25, 290);
            this.btnCalc.Size = new System.Drawing.Size(110, 32);
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            this.btnReset.Text = "Reset";
            this.btnReset.Name = "btnReset";
            this.btnReset.Location = new System.Drawing.Point(150, 290);
            this.btnReset.Size = new System.Drawing.Size(85, 32);
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnBack.Text = "Back";
            this.btnBack.Name = "btnBack";
            this.btnBack.Location = new System.Drawing.Point(450, 290);
            this.btnBack.Size = new System.Drawing.Size(85, 32);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.lblTotal.AutoSize = true;
            this.lblTotal.Text = "Total: 0.00 EGP";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Location = new System.Drawing.Point(25, 345);
            this.lblPlanInfo.AutoSize = true;
            this.lblPlanInfo.Text = "Duration: -";
            this.lblPlanInfo.Name = "lblPlanInfo";
            this.lblPlanInfo.Location = new System.Drawing.Point(25, 385);
            this.ClientSize = new System.Drawing.Size(560, 420);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.nudDuration);
            this.Controls.Add(this.grpPlan);
            this.Controls.Add(this.grpExtras);
            this.grpPlan.Controls.Add(this.rdoHourly);
            this.grpPlan.Controls.Add(this.rdoDaily);
            this.grpPlan.Controls.Add(this.rdoWeekly);
            this.grpPlan.Controls.Add(this.rdoMonthly);
            this.grpExtras.Controls.Add(this.chkWash);
            this.grpExtras.Controls.Add(this.nudWashCount);
            this.grpExtras.Controls.Add(this.chkCovered);
            this.grpExtras.Controls.Add(this.nudCoveredCount);
            this.grpExtras.Controls.Add(this.chkEvCharge);
            this.grpExtras.Controls.Add(this.nudEvChargeCount);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblPlanInfo);
            this.Name = "FormCalculator";
            this.Text = "Smart Garage - Subscription Calculator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormCalculator_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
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
    }
}
