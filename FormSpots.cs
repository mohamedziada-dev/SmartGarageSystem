using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class FormSpots : Form
    {
        // fields: the number of spots never changes, so we use arrays
        string[] spotNames = { "A1", "A2", "A3", "B1", "B2", "B3" };
        string[] drivers = { "Ahmed Ali", "", "Mona Hassan", "", "Omar Khaled", "" };
        string[] plates = { "س م ر 123", "", "ق ن ا 456", "", "أ ب ج 789", "" };
        string[] phones = { "01012345678", "", "01198765432", "", "01255443322", "" };
        DateTime[] occupied = new DateTime[6];
        DateTime[] available = new DateTime[6];
        decimal[] prices = new decimal[6];

        public FormSpots()
        {
            InitializeComponent();
        }

        public void CenterPanel()
        {
            panelMain.Left = (this.ClientSize.Width - panelMain.Width) / 2;
            panelMain.Top = (this.ClientSize.Height - panelMain.Height) / 2;
        }

        private void FormSpots_Load(object sender, EventArgs e)
        {
            CenterPanel();
            for (int i = 0; i < spotNames.Length; i++)
            {
                occupied[i] = DateTime.Today;
                available[i] = DateTime.Today;
            }

            occupied[0] = new DateTime(2026, 12, 12);
            available[0] = new DateTime(2026, 12, 13);
            prices[0] = 50;

            occupied[2] = new DateTime(2026, 12, 11);
            available[2] = new DateTime(2026, 12, 13);
            prices[2] = 100;

            occupied[4] = new DateTime(2026, 12, 10);
            available[4] = new DateTime(2026, 12, 17);
            prices[4] = 300;

            // Section 7: add the columns (name in code, header text)
            dgvSpots.Columns.Add("colSpot", "Spot");
            dgvSpots.Columns.Add("colDriver", "Driver Name");
            dgvSpots.Columns.Add("colPlate", "Car Plate");
            dgvSpots.Columns.Add("colPhone", "Phone Number");
            dgvSpots.Columns.Add("colOccupied", "Date Occupied");
            dgvSpots.Columns.Add("colAvailable", "Date Available");
            dgvSpots.Columns.Add("colPrice", "Price");
            dgvSpots.Columns.Add("colStatus", "Status");
            dgvSpots.AllowUserToAddRows = false;
            dgvSpots.ReadOnly = true;
            dgvSpots.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            foreach (string s in spotNames)
            {
                cboSpot.Items.Add(s);
                dgvSpots.Rows.Add(s, "", "", "", "", "", "", "");
            }

            cboSpot.SelectedIndex = 0;
            RefreshGrid();
        }

        private void FormSpots_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        // the grid can be sorted, so we find the spot by its name
        private int SpotIndex(DataGridViewRow r)
        {
            string name = r.Cells[0].Value.ToString();
            for (int i = 0; i < spotNames.Length; i++)
            {
                if (spotNames[i] == name) return i;
            }

            return 0;
        }

        private void RefreshGrid()
        {
            foreach (DataGridViewRow r in dgvSpots.Rows)
            {
                int i = SpotIndex(r);
                if (drivers[i] == "")
                {
                    r.Cells[1].Value = "-";
                    r.Cells[2].Value = "-";
                    r.Cells[3].Value = "-";
                    r.Cells[4].Value = "-";
                    r.Cells[5].Value = "-";
                    r.Cells[6].Value = "-";
                    r.Cells[7].Value = "Available";
                }
                else
                {
                    r.Cells[1].Value = drivers[i];
                    r.Cells[2].Value = plates[i];
                    r.Cells[3].Value = phones[i];
                    r.Cells[4].Value = occupied[i].ToString("dd/MM/yyyy");
                    r.Cells[5].Value = available[i].ToString("dd/MM/yyyy");
                    r.Cells[6].Value = prices[i].ToString("F2") + " EGP";
                    r.Cells[7].Value = "Occupied";
                }
            }

            UpdateInfo();
        }

        private void UpdateInfo()
        {
            int n = dgvSpots.Rows.Count;
            int free = 0;
            foreach (DataGridViewRow r in dgvSpots.Rows)
            {
                if (r.Cells[7].Value.ToString() == "Available") free++;
            }

            lblInfo.Text = "Total Spots: " + n + " | Available: " + free
                + " | Occupied: " + (n - free);
        }

        private void LoadSpot(int i)
        {
            txtDriver.Text = drivers[i];
            txtPlate.Text = plates[i];
            mtbPhone.Text = phones[i];
            dtpOccupied.Value = occupied[i];
            dtpAvailable.Value = available[i];
            nudPrice.Value = prices[i];
        }

        private void dgvSpots_CellClick(object sender,
                                        DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // the header row
            DataGridViewRow r = dgvSpots.Rows[e.RowIndex];
            int i = SpotIndex(r);
            cboSpot.SelectedIndex = i;
            LoadSpot(i);
        }

        private void cboSpot_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSpot(cboSpot.SelectedIndex);
        }

        private bool CheckInputs()
        {
            bool ok = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtDriver.Text))
            {
                errorProvider1.SetError(txtDriver, "Driver name is required");
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(txtPlate.Text))
            {
                errorProvider1.SetError(txtPlate, "Car plate is required");
                ok = false;
            }

            if (!mtbPhone.MaskCompleted || !mtbPhone.Text.StartsWith("01"))
            {
                errorProvider1.SetError(mtbPhone, "11 digits starting 01");
                ok = false;
            }

            if (dtpAvailable.Value.Date < dtpOccupied.Value.Date)
            {
                errorProvider1.SetError(dtpAvailable, "Cannot be earlier than Date Occupied");
                ok = false;
            }

            return ok;
        }

        private void SaveSpot(int i)
        {
            drivers[i] = txtDriver.Text.Trim();
            plates[i] = txtPlate.Text.Trim();
            phones[i] = mtbPhone.Text;
            occupied[i] = dtpOccupied.Value.Date;
            available[i] = dtpAvailable.Value.Date;
            prices[i] = nudPrice.Value;
            RefreshGrid();
        }

        private void ClearInputs()
        {
            txtDriver.Clear();
            txtPlate.Clear();
            mtbPhone.Text = "";
            dtpOccupied.Value = DateTime.Today;
            dtpAvailable.Value = DateTime.Today;
            nudPrice.Value = 0;
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (!CheckInputs()) return;

            int i = cboSpot.SelectedIndex;
            if (drivers[i] != "")
            {
                MessageBox.Show("Spot " + spotNames[i] + " is already occupied!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveSpot(i);
            ClearInputs();
            MessageBox.Show("Spot " + spotNames[i] + " booked successfully!", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = dgvSpots.CurrentRow;
            if (r == null) return;

            int i = SpotIndex(r);
            if (i != cboSpot.SelectedIndex)
            {
                MessageBox.Show("Click the row you want to update first.");
                return;
            }

            if (!CheckInputs()) return;

            SaveSpot(i);
        }

        private void btnLeave_Click(object sender, EventArgs e)
        {
            if (dgvSpots.CurrentRow == null) return;

            int i = SpotIndex(dgvSpots.CurrentRow);
            if (drivers[i] == "")
            {
                MessageBox.Show("This spot is already empty.");
                return;
            }

            DialogResult answer = MessageBox.Show("Empty spot " + spotNames[i] + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                drivers[i] = "";
                plates[i] = "";
                phones[i] = "";
                occupied[i] = DateTime.Today;
                available[i] = DateTime.Today;
                prices[i] = 0;
                ClearInputs();
                RefreshGrid();
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string key = txtSearch.Text.Trim().ToLower();
            int found = 0;
            foreach (DataGridViewRow r in dgvSpots.Rows)
            {
                string line = r.Cells[0].Value.ToString() + " "
                    + r.Cells[1].Value.ToString() + " "
                    + r.Cells[2].Value.ToString() + " "
                    + r.Cells[3].Value.ToString() + " "
                    + r.Cells[4].Value.ToString() + " "
                    + r.Cells[5].Value.ToString() + " "
                    + r.Cells[6].Value.ToString() + " "
                    + r.Cells[7].Value.ToString();
                bool match = key != "" && line.ToLower().Contains(key);
                r.DefaultCellStyle.BackColor =
                    match ? Color.Yellow : Color.White;
                if (match) found++;
            }

            lblInfo.Text = found + " match(es) for \"" + txtSearch.Text + "\"";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
