namespace SmartGarageSystem
{
    partial class Form1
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
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Smart Garage System";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(100, 20);
            this.lblUser.AutoSize = true;
            this.lblUser.Text = "Username:";
            this.lblUser.Name = "lblUser";
            this.lblUser.Location = new System.Drawing.Point(50, 73);
            this.txtUser.Name = "txtUser";
            this.txtUser.Location = new System.Drawing.Point(150, 70);
            this.txtUser.Size = new System.Drawing.Size(200, 23);
            this.lblPass.AutoSize = true;
            this.lblPass.Text = "Password:";
            this.lblPass.Name = "lblPass";
            this.lblPass.Location = new System.Drawing.Point(50, 113);
            this.txtPass.PasswordChar = '*';
            this.txtPass.Name = "txtPass";
            this.txtPass.Location = new System.Drawing.Point(150, 110);
            this.txtPass.Size = new System.Drawing.Size(200, 23);
            this.btnLogin.Text = "Login";
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Location = new System.Drawing.Point(160, 150);
            this.btnLogin.Size = new System.Drawing.Size(100, 32);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.lblAttempts.AutoSize = true;
            this.lblAttempts.Text = "";
            this.lblAttempts.ForeColor = System.Drawing.Color.Red;
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Location = new System.Drawing.Point(150, 200);
            this.ClientSize = new System.Drawing.Size(420, 250);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblAttempts);
            this.Name = "Form1";
            this.Text = "Smart Garage - Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblAttempts;
    }
}
