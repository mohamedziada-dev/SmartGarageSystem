namespace SmartGarageSystem
{
    partial class FormMain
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.btnOpenSpots = new System.Windows.Forms.Button();
            this.btnOpenCalc = new System.Windows.Forms.Button();
            this.btnRed = new System.Windows.Forms.Button();
            this.btnGreen = new System.Windows.Forms.Button();
            this.btnBlue = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExitApp = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuGarage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSpots = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCalc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.whtsappToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblWelcome.Location = new System.Drawing.Point(30, 40);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(124, 35);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Location = new System.Drawing.Point(30, 80);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(297, 16);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Select a service from below or from the top menu:";
            // 
            // btnOpenSpots
            // 
            this.btnOpenSpots.Location = new System.Drawing.Point(30, 115);
            this.btnOpenSpots.Name = "btnOpenSpots";
            this.btnOpenSpots.Size = new System.Drawing.Size(200, 55);
            this.btnOpenSpots.TabIndex = 2;
            this.btnOpenSpots.Text = "Manage Parking Spots";
            this.btnOpenSpots.Click += new System.EventHandler(this.btnOpenSpots_Click);
            // 
            // btnOpenCalc
            // 
            this.btnOpenCalc.Location = new System.Drawing.Point(260, 115);
            this.btnOpenCalc.Name = "btnOpenCalc";
            this.btnOpenCalc.Size = new System.Drawing.Size(200, 55);
            this.btnOpenCalc.TabIndex = 3;
            this.btnOpenCalc.Text = "Subscription Calculator";
            this.btnOpenCalc.Click += new System.EventHandler(this.btnOpenCalc_Click);
            // 
            // btnRed
            // 
            this.btnRed.Location = new System.Drawing.Point(30, 200);
            this.btnRed.Name = "btnRed";
            this.btnRed.Size = new System.Drawing.Size(90, 32);
            this.btnRed.TabIndex = 4;
            this.btnRed.Text = "Red";
            this.btnRed.Click += new System.EventHandler(this.btnRed_Click);
            // 
            // btnGreen
            // 
            this.btnGreen.Location = new System.Drawing.Point(130, 200);
            this.btnGreen.Name = "btnGreen";
            this.btnGreen.Size = new System.Drawing.Size(90, 32);
            this.btnGreen.TabIndex = 5;
            this.btnGreen.Text = "Green";
            this.btnGreen.Click += new System.EventHandler(this.btnGreen_Click);
            // 
            // btnBlue
            // 
            this.btnBlue.Location = new System.Drawing.Point(230, 200);
            this.btnBlue.Name = "btnBlue";
            this.btnBlue.Size = new System.Drawing.Size(90, 32);
            this.btnBlue.TabIndex = 6;
            this.btnBlue.Text = "Blue";
            this.btnBlue.Click += new System.EventHandler(this.btnBlue_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(330, 200);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 32);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Reset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExitApp
            // 
            this.btnExitApp.Location = new System.Drawing.Point(360, 260);
            this.btnExitApp.Name = "btnExitApp";
            this.btnExitApp.Size = new System.Drawing.Size(110, 32);
            this.btnExitApp.TabIndex = 8;
            this.btnExitApp.Text = "Exit System";
            this.btnExitApp.Click += new System.EventHandler(this.btnExitApp_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGarage,
            this.mnuHelp,
            this.aboutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(500, 28);
            this.menuStrip1.TabIndex = 10;
            // 
            // mnuGarage
            // 
            this.mnuGarage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSpots,
            this.mnuCalc,
            this.mnuLogout,
            this.mnuExit});
            this.mnuGarage.Name = "mnuGarage";
            this.mnuGarage.Size = new System.Drawing.Size(71, 24);
            this.mnuGarage.Text = "&Garage";
            // 
            // mnuSpots
            // 
            this.mnuSpots.Name = "mnuSpots";
            this.mnuSpots.Size = new System.Drawing.Size(245, 26);
            this.mnuSpots.Text = "Parking Spots";
            this.mnuSpots.Click += new System.EventHandler(this.mnuSpots_Click);
            // 
            // mnuCalc
            // 
            this.mnuCalc.Name = "mnuCalc";
            this.mnuCalc.Size = new System.Drawing.Size(245, 26);
            this.mnuCalc.Text = "Subscription Calculator";
            this.mnuCalc.Click += new System.EventHandler(this.mnuCalc_Click);
            // 
            // mnuLogout
            // 
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Size = new System.Drawing.Size(245, 26);
            this.mnuLogout.Text = "Logout";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(245, 26);
            this.mnuExit.Text = "Exit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(55, 24);
            this.mnuHelp.Text = "&Help";
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Size = new System.Drawing.Size(133, 26);
            this.mnuAbout.Text = "About";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 308);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(500, 22);
            this.statusStrip1.TabIndex = 9;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 16);
            // 
            // panelMain
            // 
            this.panelMain.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelMain.Controls.Add(this.lblWelcome);
            this.panelMain.Controls.Add(this.lblSubTitle);
            this.panelMain.Controls.Add(this.btnOpenSpots);
            this.panelMain.Controls.Add(this.btnOpenCalc);
            this.panelMain.Controls.Add(this.btnRed);
            this.panelMain.Controls.Add(this.btnGreen);
            this.panelMain.Controls.Add(this.btnBlue);
            this.panelMain.Controls.Add(this.btnReset);
            this.panelMain.Controls.Add(this.btnExitApp);
            this.panelMain.Controls.Add(this.statusStrip1);
            this.panelMain.Controls.Add(this.menuStrip1);
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(500, 330);
            this.panelMain.TabIndex = 0;
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.whtsappToolStripMenuItem});
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(64, 24);
            this.aboutToolStripMenuItem.Text = "About";
            // 
            // whtsappToolStripMenuItem
            // 
            this.whtsappToolStripMenuItem.Name = "whtsappToolStripMenuItem";
            this.whtsappToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.whtsappToolStripMenuItem.Text = "Whtsapp";
            // 
            // FormMain
            // 
            this.ClientSize = new System.Drawing.Size(500, 330);
            this.Controls.Add(this.panelMain);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Garage System - Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMain_FormClosed);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.Resize += new System.EventHandler(this.FormMain_Resize);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Button btnOpenSpots;
        private System.Windows.Forms.Button btnOpenCalc;
        private System.Windows.Forms.Button btnRed;
        private System.Windows.Forms.Button btnGreen;
        private System.Windows.Forms.Button btnBlue;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExitApp;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuGarage;
        private System.Windows.Forms.ToolStripMenuItem mnuSpots;
        private System.Windows.Forms.ToolStripMenuItem mnuCalc;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        public System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem whtsappToolStripMenuItem;
    }
}
