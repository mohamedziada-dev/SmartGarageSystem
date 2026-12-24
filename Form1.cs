using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class Form1 : Form
    {
        int attempts = 3;   // field

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim().ToLower();
            string pass = txtPass.Text;

            if (user == "admin" && pass == "1234")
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
    }
}
