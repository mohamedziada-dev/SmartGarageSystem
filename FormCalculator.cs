using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class FormCalculator : Form
    {
        public FormCalculator()
        {
            InitializeComponent();
        }

        public void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void FormCalculator_Load(object sender, EventArgs e)
        {
            CenterPanel();
            dtpStart.Value = DateTime.Today;
        }

        private void FormCalculator_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            int planCount = (int)nudDuration.Value;
            decimal basePrice = 0;
            string unit = "";

            if (rdoHourly.Checked)
            {
                basePrice = 10;
                unit = "Hour(s)";
            }
            else if (rdoDaily.Checked)
            {
                basePrice = 50;
                unit = "Day(s)";
            }
            else if (rdoWeekly.Checked)
            {
                basePrice = 300;
                unit = "Week(s)";
            }
            else if (rdoMonthly.Checked)
            {
                basePrice = 1000;
                unit = "Month(s)";
            }

            decimal extras = 0;
            if (chkWash.Checked) extras += 50 * nudWashCount.Value;
            if (chkCovered.Checked) extras += 100 * nudCoveredCount.Value;
            if (chkEvCharge.Checked) extras += 80 * nudEvChargeCount.Value;

            decimal total = (basePrice * planCount) + extras;
            lblTotal.Text = "Total: " + total.ToString("F2") + " EGP";
            lblPlanInfo.Text = "Duration: " + planCount + " " + unit + " from "
                + dtpStart.Value.ToString("dd/MM/yyyy");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            rdoMonthly.Checked = true;
            chkWash.Checked = false;
            chkCovered.Checked = false;
            chkEvCharge.Checked = false;
            nudDuration.Value = 1;
            nudWashCount.Value = 1;
            nudCoveredCount.Value = 1;
            nudEvChargeCount.Value = 1;
            dtpStart.Value = DateTime.Today;
            lblTotal.Text = "Total: 0.00 EGP";
            lblPlanInfo.Text = "Duration: -";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Resize(object sender, EventArgs e)
        {
           
        }
    }
}
