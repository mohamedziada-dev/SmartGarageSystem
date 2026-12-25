namespace SmartGarageSystem
{
    partial class FormSpots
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
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSpot = new System.Windows.Forms.Label();
            this.cboSpot = new System.Windows.Forms.ComboBox();
            this.lblDriver = new System.Windows.Forms.Label();
            this.txtDriver = new System.Windows.Forms.TextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.mtbPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblDateOccupied = new System.Windows.Forms.Label();
            this.dtpOccupied = new System.Windows.Forms.DateTimePicker();
            this.lblDateAvailable = new System.Windows.Forms.Label();
            this.dtpAvailable = new System.Windows.Forms.DateTimePicker();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnLeave = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.dgvSpots = new System.Windows.Forms.DataGridView();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Parking Spots and Live Availability";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblSpot.AutoSize = true;
            this.lblSpot.Text = "Spot:";
            this.lblSpot.Name = "lblSpot";
            this.lblSpot.Location = new System.Drawing.Point(25, 55);
            this.cboSpot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSpot.Name = "cboSpot";
            this.cboSpot.Location = new System.Drawing.Point(25, 75);
            this.cboSpot.Size = new System.Drawing.Size(85, 23);
            this.cboSpot.SelectedIndexChanged += new System.EventHandler(this.cboSpot_SelectedIndexChanged);
            this.lblDriver.AutoSize = true;
            this.lblDriver.Text = "Driver Name:";
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Location = new System.Drawing.Point(135, 55);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Location = new System.Drawing.Point(135, 75);
            this.txtDriver.Size = new System.Drawing.Size(175, 23);
            this.lblPlate.AutoSize = true;
            this.lblPlate.Text = "Car Plate:";
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Location = new System.Drawing.Point(335, 55);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Location = new System.Drawing.Point(335, 75);
            this.txtPlate.Size = new System.Drawing.Size(145, 23);
            this.lblPhone.AutoSize = true;
            this.lblPhone.Text = "Phone Number:";
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Location = new System.Drawing.Point(505, 55);
            this.mtbPhone.Mask = "00000000000";
            this.mtbPhone.Name = "mtbPhone";
            this.mtbPhone.Location = new System.Drawing.Point(505, 75);
            this.mtbPhone.Size = new System.Drawing.Size(165, 23);
            this.lblDateOccupied.AutoSize = true;
            this.lblDateOccupied.Text = "Date Occupied:";
            this.lblDateOccupied.Name = "lblDateOccupied";
            this.lblDateOccupied.Location = new System.Drawing.Point(25, 110);
            this.dtpOccupied.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOccupied.CustomFormat = "dd/MM/yyyy";
            this.dtpOccupied.Name = "dtpOccupied";
            this.dtpOccupied.Location = new System.Drawing.Point(25, 130);
            this.dtpOccupied.Size = new System.Drawing.Size(130, 23);
            this.lblDateAvailable.AutoSize = true;
            this.lblDateAvailable.Text = "Date Available:";
            this.lblDateAvailable.Name = "lblDateAvailable";
            this.lblDateAvailable.Location = new System.Drawing.Point(180, 110);
            this.dtpAvailable.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAvailable.CustomFormat = "dd/MM/yyyy";
            this.dtpAvailable.Name = "dtpAvailable";
            this.dtpAvailable.Location = new System.Drawing.Point(180, 130);
            this.dtpAvailable.Size = new System.Drawing.Size(130, 23);
            this.lblPrice.AutoSize = true;
            this.lblPrice.Text = "Price (EGP):";
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Location = new System.Drawing.Point(335, 110);
            this.nudPrice.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.nudPrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudPrice.Value = new decimal(new int[] {0, 0, 0, 0});
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Increment = new decimal(new int[] {10, 0, 0, 0});
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Location = new System.Drawing.Point(335, 130);
            this.nudPrice.Size = new System.Drawing.Size(115, 23);
            this.btnBook.Text = "Book Spot";
            this.btnBook.Name = "btnBook";
            this.btnBook.Location = new System.Drawing.Point(25, 170);
            this.btnBook.Size = new System.Drawing.Size(95, 32);
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Location = new System.Drawing.Point(130, 170);
            this.btnUpdate.Size = new System.Drawing.Size(85, 32);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnLeave.Text = "Empty Spot";
            this.btnLeave.Name = "btnLeave";
            this.btnLeave.Location = new System.Drawing.Point(225, 170);
            this.btnLeave.Size = new System.Drawing.Size(95, 32);
            this.btnLeave.Click += new System.EventHandler(this.btnLeave_Click);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Location = new System.Drawing.Point(500, 175);
            this.txtSearch.Size = new System.Drawing.Size(165, 23);
            this.btnFind.Text = "Find";
            this.btnFind.Name = "btnFind";
            this.btnFind.Location = new System.Drawing.Point(680, 170);
            this.btnFind.Size = new System.Drawing.Size(80, 32);
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            this.dgvSpots.MultiSelect = false;
            this.dgvSpots.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSpots.Name = "dgvSpots";
            this.dgvSpots.Location = new System.Drawing.Point(25, 215);
            this.dgvSpots.Size = new System.Drawing.Size(750, 240);
            this.dgvSpots.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSpots_CellClick);
            this.lblInfo.AutoSize = true;
            this.lblInfo.Text = "";
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Location = new System.Drawing.Point(25, 480);
            this.btnClose.Text = "Back";
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(690, 473);
            this.btnClose.Size = new System.Drawing.Size(85, 32);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.errorProvider1.ContainerControl = this;
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.panelMain.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.lblSpot);
            this.panelMain.Controls.Add(this.cboSpot);
            this.panelMain.Controls.Add(this.lblDriver);
            this.panelMain.Controls.Add(this.txtDriver);
            this.panelMain.Controls.Add(this.lblPlate);
            this.panelMain.Controls.Add(this.txtPlate);
            this.panelMain.Controls.Add(this.lblPhone);
            this.panelMain.Controls.Add(this.mtbPhone);
            this.panelMain.Controls.Add(this.lblDateOccupied);
            this.panelMain.Controls.Add(this.dtpOccupied);
            this.panelMain.Controls.Add(this.lblDateAvailable);
            this.panelMain.Controls.Add(this.dtpAvailable);
            this.panelMain.Controls.Add(this.lblPrice);
            this.panelMain.Controls.Add(this.nudPrice);
            this.panelMain.Controls.Add(this.btnBook);
            this.panelMain.Controls.Add(this.btnUpdate);
            this.panelMain.Controls.Add(this.btnLeave);
            this.panelMain.Controls.Add(this.txtSearch);
            this.panelMain.Controls.Add(this.btnFind);
            this.panelMain.Controls.Add(this.dgvSpots);
            this.panelMain.Controls.Add(this.lblInfo);
            this.panelMain.Controls.Add(this.btnClose);
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(800, 520);
            this.panelMain.TabIndex = 0;
            this.Controls.Add(this.panelMain);
            this.Name = "FormSpots";
            this.Text = "Smart Garage - Parking Spots Manager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormSpots_Load);
            this.Resize += new System.EventHandler(this.FormSpots_Resize);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSpot;
        private System.Windows.Forms.ComboBox cboSpot;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriver;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.MaskedTextBox mtbPhone;
        private System.Windows.Forms.Label lblDateOccupied;
        private System.Windows.Forms.DateTimePicker dtpOccupied;
        private System.Windows.Forms.Label lblDateAvailable;
        private System.Windows.Forms.DateTimePicker dtpAvailable;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnLeave;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.DataGridView dgvSpots;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        public System.Windows.Forms.Panel panelMain;
    }
}
