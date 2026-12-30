using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class Form1 : Form
    {
        int attempts = 4;   // field

        public Form1()
        {
            InitializeComponent();
        }
        public void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim().ToLower();
            string pass = txtPass.Text;

            if (user == "admin" && pass == "1020")
            {
                MessageBox.Show("Login successful!", "Welcome",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormMain main = new FormMain(txtUser.Text.Trim());
                main.Show();
                this.Hide();
                return;
            }

            attempts--;
            lblAttempts.Text = "Attempts left: " + attempts;
            txtPass.Clear();
            txtPass.Focus();

            if (attempts == 0)
            {
                btnLogin.Enabled = false;
                MessageBox.Show("Too many attempts.", "Locked",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
