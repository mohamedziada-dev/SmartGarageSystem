using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class FormMain : Form
    {
        public FormMain(string userName)
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + userName + "!";
            lblStatus.Text = "Logged in as " + userName + " | "
                           + DateTime.Today.ToString("dd/MM/yyyy");
        }

        public void CenterPanel()
        {
            panelMain.Left = (this.ClientSize.Width - panelMain.Width) / 2;
            panelMain.Top = (this.ClientSize.Height - panelMain.Height) / 2;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void OpenSpots()
        {
            lblStatus.Text = "Opened Parking Spots Manager";
            FormSpots spots = new FormSpots();
            spots.ShowDialog();
        }

        private void OpenCalculator()
        {
            lblStatus.Text = "Opened Subscription Calculator";
            FormCalculator calc = new FormCalculator();
            calc.ShowDialog();
        }

        private void btnOpenSpots_Click(object sender, EventArgs e)
        {
            OpenSpots();
        }

        private void mnuSpots_Click(object sender, EventArgs e)
        {
            OpenSpots();
        }

        private void btnOpenCalc_Click(object sender, EventArgs e)
        {
            OpenCalculator();
        }

        private void mnuCalc_Click(object sender, EventArgs e)
        {
            OpenCalculator();
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightCoral;
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightGreen;
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightSkyBlue;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.BackColor = SystemColors.Control;
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Smart Garage System v1.0 - CS311 Project", "About");
        }

        private void btnExitApp_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Do you really want to exit?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
