using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;

namespace GarmentApp
{
    public partial class FinancialYear : Form
    {
        private int selectedFyrId = 0;
        public FinancialYear()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void FinancialYear_Load(object sender, EventArgs e)
        {
            txtFyrName.Focus();
            btnEdit.Enabled = false;
            LoadFyrData();

            //ListView columns
            lvwFyrDtls.View = View.Details;
            lvwFyrDtls.FullRowSelect = true;
            lvwFyrDtls.GridLines = true;

            //Add Columns
            lvwFyrDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwFyrDtls.Columns.Add("F-YEAR NAME", 120, HorizontalAlignment.Left);
            lvwFyrDtls.Columns.Add("START DATE", 120, HorizontalAlignment.Left);
            lvwFyrDtls.Columns.Add("END DATE", 120, HorizontalAlignment.Left);
            lvwFyrDtls.Columns.Add("STATUS", 120, HorizontalAlignment.Left);

            SetControlsEnabled(false); // Disable all input controls
            //lvwFyrDtls.Enabled = false;

            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(FinancialYear_KeyDown);

        }

        private void txtFyrName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtFyrName.Text == "")
                {
                    MessageBox.Show("Please enter financial year", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtFyrName.Focus();
                    return;
                }
                dtpstartDate.Focus();
            }
        }

        private void dtpstartDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtpEndDate.Focus();
            }
        }

        private void dtpEndDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmbStatus.Focus();
            }
        }

        private void cmbStatus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbStatus.Text == "")
                {
                    MessageBox.Show("Please select status", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbStatus.Focus();
                    return;
                }
                btnSave.Focus();
            }
        }

        private void dtpstartDate_ValueChanged(object sender, EventArgs e)
        {
            DateTime startDate = dtpstartDate.Value;

            // Check if selected date is 31st March
            if (startDate.Day == 1 && startDate.Month == 4)
            {
                // Set END DATE to 1st April of the next year
                DateTime endDate = new DateTime(startDate.Year + 1, 3, 31);
                dtpEndDate.Value = endDate;
            }
        }

        private void ResetForm()
        {
            txtFyrName.Clear();
            cmbStatus.SelectedIndex = -1;
            txtFyrName.Focus();
            selectedFyrId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
            dtpstartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;

        }

        private void LoadFyrData()
        {
            lvwFyrDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT FYR_ID, FYR_NAME, FYR_START, FYR_END, FYR_STATUS FROM GP_FYR ORDER BY FYR_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["FYR_ID"].ToString());
                    item.SubItems.Add(reader["FYR_NAME"].ToString());
                    //item.SubItems.Add(reader["FYR_START"].ToString("dd/MM/yyyy"));
                    item.SubItems.Add(Convert.ToDateTime(reader["FYR_START"]).ToString("dd/MM/yyyy"));
                    //item.SubItems.Add(reader["FYR_END"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(reader["FYR_END"]).ToString("dd/MM/yyyy"));
                    item.SubItems.Add(reader["FYR_STATUS"].ToString());
                    lvwFyrDtls.Items.Add(item);
                }

                reader.Close();
            }
        }

        private void SetControlsEnabled(bool isEnabled)
        {
            txtFyrName.Enabled = isEnabled;
            dtpstartDate.Enabled = isEnabled;
            dtpEndDate.Enabled = isEnabled;
            cmbStatus.Enabled = isEnabled;

            btnSave.Enabled = isEnabled;
            btnEdit.Enabled = isEnabled;
            btnReset.Enabled = isEnabled;
            btnNew.Enabled = isEnabled;
        }
       
        private void btnSave_Click(object sender, EventArgs e)
        {
            string fyrName = txtFyrName.Text.Trim();
            string status = cmbStatus.Text.Trim();
            DateTime startDate = dtpstartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            if (string.IsNullOrEmpty(fyrName))
            {
                MessageBox.Show("Please enter finanacial year name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFyrName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please select status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd;

                    //Check if item already exists
                    string checkQuery = "SELECT COUNT(*) FROM GP_FYR WHERE FYR_NAME = @FYR_NAME AND FYR_ID <> @FYR_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@FYR_NAME", fyrName);
                        checkCmd.Parameters.AddWithValue("@FYR_ID", selectedFyrId);  // 0 for new, actual ID for edit
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Financial year name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtFyrName.Focus();
                            return;
                        }
                    }

                    // Validate that start date is 01-April
                    if (!(startDate.Day == 1 && startDate.Month == 4))
                    {
                        MessageBox.Show("Start date must be 01-April.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpstartDate.Focus();
                        return;
                    }

                    // Validate that end date is 31-March of the next year
                    DateTime expectedEndDate = new DateTime(startDate.Year + 1, 3, 31);
                    if (endDate != expectedEndDate)
                    {
                        MessageBox.Show("End date must be 31-March of the next year.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpEndDate.Focus();
                        return;
                    }


                    // ✅ If new or updated year is being set as 'Active', first mark all others as 'Inactive'
                    if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        string deactivateQuery = "UPDATE GP_FYR SET FYR_STATUS = 'Inactive' WHERE FYR_STATUS = 'Active'";
                        using (SqlCommand deactivateCmd = new SqlCommand(deactivateQuery, con))
                        {
                            deactivateCmd.ExecuteNonQuery();
                        }
                    }


                    if (selectedFyrId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertFinancialYear", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FYR_NAME", fyrName);
                        cmd.Parameters.AddWithValue("@FYR_START", startDate);
                        cmd.Parameters.AddWithValue("@FYR_END", endDate);
                        cmd.Parameters.AddWithValue("@FYR_STATUS", status);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Financial year saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateFinancialYear", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FYR_ID", selectedFyrId);
                        cmd.Parameters.AddWithValue("@FYR_NAME", fyrName);
                        cmd.Parameters.AddWithValue("@FYR_START", startDate);
                        cmd.Parameters.AddWithValue("@FYR_END", endDate);
                        cmd.Parameters.AddWithValue("@FYR_STATUS", status);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Financial year updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadFyrData();
                    ResetForm();
                    SetControlsEnabled(false);
                    // Disable buttons by default after populating
                    btnEdit.Enabled = false;
                    btnSave.Enabled = false;
                    btnReset.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lvwFyrDtls_Click(object sender, EventArgs e)
        {
            //if (lvwFyrDtls.SelectedItems.Count > 0)
            //{
            //    ListViewItem item = lvwFyrDtls.SelectedItems[0];
            //    selectedFyrId = int.Parse(item.SubItems[0].Text);
            //    txtFyrName.Text = item.SubItems[1].Text;

            //    string[] dateFormats = { "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" };

            //    // Safely parse start date
            //    DateTime startDate;
            //    if (DateTime.TryParseExact(item.SubItems[2].Text, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
            //        dtpstartDate.Value = startDate;
            //    else
            //        MessageBox.Show("Invalid Start Date format: " + item.SubItems[2].Text, "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            //    // Safely parse end date
            //    DateTime endDate;
            //    if (DateTime.TryParseExact(item.SubItems[3].Text, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
            //        dtpEndDate.Value = endDate;
            //    else
            //        MessageBox.Show("Invalid End Date format: " + item.SubItems[3].Text, "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            //    cmbStatus.Text = item.SubItems[4].Text;
            //}

            //btnEdit.Enabled = true;
            //btnSave.Enabled = false;
            //Fielddisable();
            if (lvwFyrDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwFyrDtls.SelectedItems[0];
                selectedFyrId = int.Parse(item.SubItems[0].Text);
                txtFyrName.Text = item.SubItems[1].Text;

                string[] dateFormats = { "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" };

                // Safely parse start date
                DateTime startDate;
                if (DateTime.TryParseExact(item.SubItems[2].Text, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    dtpstartDate.Value = startDate;
                else
                    MessageBox.Show("Invalid Start Date format: " + item.SubItems[2].Text, "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Safely parse end date
                DateTime endDate;
                if (DateTime.TryParseExact(item.SubItems[3].Text, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    dtpEndDate.Value = endDate;
                else
                    MessageBox.Show("Invalid End Date format: " + item.SubItems[3].Text, "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                cmbStatus.Text = item.SubItems[4].Text;
            }

            // Disable buttons by default after populating
            btnEdit.Enabled = false;
            btnSave.Enabled = false;
            btnReset.Enabled = false;

            Fielddisable();
        }

        public static class Common
        {
            public static void EnableControl(Control[] controls, bool enabled)
            {
                foreach (Control control in controls)
                {
                    control.Enabled = enabled;
                }
            }
        }

        private void Fielddisable()
        {
            Common.EnableControl(new Control[] { txtFyrName, dtpstartDate, dtpEndDate, cmbStatus }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtFyrName, dtpstartDate, dtpEndDate, cmbStatus }, true);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void FinancialYear_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.E)
            {
                SetControlsEnabled(true);
                btnEdit.Enabled = true;
                btnSave.Enabled = true;
                btnReset.Enabled = true;
                btnNew.Enabled = true;
            }
        }

        private void lvwFyrDtls_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            txtFyrName.Focus();
        }
    }
}
