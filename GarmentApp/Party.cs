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
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace GarmentApp
{
    public partial class Party : Form
    {
        private int selectedPartyId = 0;

        public Party()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Party_Load(object sender, EventArgs e)
        {
            cmbPartyType.Focus();
            btnEdit.Enabled = false;
            LoadPartyData();

            //ListView columns
            lvwPartyDtls.View = View.Details;
            lvwPartyDtls.FullRowSelect = true;
            lvwPartyDtls.GridLines = true;

            //Add Columns
            lvwPartyDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("PARTY TYPE", 100, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("PARTY NAME", 150, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("GST NO", 100, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("PHONE NO", 80, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("E-MAIL", 100, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("ADDRESS", 220, HorizontalAlignment.Left);
            lvwPartyDtls.Columns.Add("DESCRIPTION", 220, HorizontalAlignment.Left);

            cmbPartyType.Items.Insert(0, "-- SELECT PARTY TYPE --");
            cmbPartyType.SelectedIndex = 0;
        }

        private void cmbPartyType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbPartyType.Text == "" || cmbPartyType.Text == "-- SELECT PARTY TYPE --")
                {
                    MessageBox.Show("Please select party type", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbPartyType.Focus();
                    return;
                }
                txtParty.Focus();
            }
        }

        private void txtParty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtParty.Text == "")
                {
                    MessageBox.Show("Please enter party name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtParty.Focus();
                    return;
                }
                txtGst.Focus();
            }
        }

        private void txtGst_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtGst.Text == "")
                {
                    MessageBox.Show("Please enter GST No", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtGst.Focus();
                    return;
                }
                txtPhone.Focus();
            }
        }

        private void txtPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtPhone.Text == "" || txtPhone.Text.Length != 10)
                {
                    MessageBox.Show("Please enter a valid 10 digit mobile number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }
                else
                {
                    txtEmail.Focus();
                }
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtEmail.Text == "")
                {
                    MessageBox.Show("Please enter valid E-Mail", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtEmail.Focus();
                    return;
                }
                else
                {
                    txtAddress.Focus();
                }
            }
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtAddress.Text == "")
                {
                    MessageBox.Show("Please enter address", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAddress.Focus();
                    return;
                }
                txtDesc.Focus();
            }
        }

        private void txtDesc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Backspace and other control characters
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow letters and space
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Cancel the key press

                // Show alert
                MessageBox.Show("Only letters and space are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if input is not a digit or control key
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Block non-numeric input

                // Show alert message
                MessageBox.Show("Only digits are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Restrict to 10 digits
            if (txtPhone.Text.Length >= 10 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Prevent further input

                // Optional alert for exceeding 10 digits
                MessageBox.Show("Mobile number cannot exceed 10 digits.", "Input Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            // Allow control characters like backspace
            if (char.IsControl(ch))
            {
                return;
            }

            // Allow letters, digits, comma, slash, and hyphen
            if (!char.IsLetterOrDigit(ch) && ch != ',' && ch != '/' && ch != '-' && e.KeyChar != ' ')
            {
                e.Handled = true; // Block the character
                MessageBox.Show("Only letters, digits, space, comma (,), slash (/), and hyphen (-) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtDesc_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            // Allow control characters like backspace
            if (char.IsControl(ch))
            {
                return;
            }

            // Allow letters, digits, comma, slash, and hyphen
            if (!char.IsLetterOrDigit(ch) && ch != ',' && ch != '/' && ch != '-' && e.KeyChar != ' ')
            {
                e.Handled = true; // Block the character
                MessageBox.Show("Only letters, digits, space, comma (,), slash (/), and hyphen (-) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public class GSTValidation
        {
            public static bool ValidateGST(string gstNumber)
            {
                string gstPattern = @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[A-Z0-9]{1}Z[A-Z0-9]{1}$";

                return Regex.IsMatch(gstNumber, gstPattern);
            }
        }

        private void txtGst_Leave(object sender, EventArgs e)
        {
            string input = txtGst.Text.Trim();

            // Allow moving to the next field if input is empty
            if (string.IsNullOrEmpty(input))
            {
                return;
            }

            // Validate GST number if entered
            if (!GSTValidation.ValidateGST(input))
            {
                MessageBox.Show("Invalid GST Number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGst.Focus(); // Keep focus on the GST field
            }
        }

        private void txtGst_TextChanged(object sender, EventArgs e)
        {
            txtGst.Text = txtGst.Text.ToUpper();
            txtGst.SelectionStart = txtGst.Text.Length;
        }

        private bool IsValidEmail(string email)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            // Auto convert to lowercase
            txtEmail.Text = txtEmail.Text.ToLower();

            // Optional: Validate email format
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txtEmail.SelectionStart;
            txtEmail.Text = txtEmail.Text.ToLower();
            txtEmail.SelectionStart = selectionStart; // maintain cursor position
        }

        private void LoadPartyData()
        {
            lvwPartyDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT PTY_ID, PTY_TYPE, PTY_NAME, PTY_GST, PTY_PHN, PTY_EMAIL, PTY_ADDRESS, PTY_DESC FROM GP_PARTY ORDER BY PTY_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["PTY_ID"].ToString());
                    item.SubItems.Add(reader["PTY_TYPE"].ToString());
                    item.SubItems.Add(reader["PTY_NAME"].ToString());
                    item.SubItems.Add(reader["PTY_GST"].ToString());
                    item.SubItems.Add(reader["PTY_PHN"].ToString());
                    item.SubItems.Add(reader["PTY_EMAIL"].ToString());
                    item.SubItems.Add(reader["PTY_ADDRESS"].ToString());
                    item.SubItems.Add(reader["PTY_DESC"].ToString());
                    lvwPartyDtls.Items.Add(item);
                }

                reader.Close();
            }
        }

        private void ResetForm()
        {
            cmbPartyType.SelectedIndex = -1;
            cmbPartyType.Text = "-- SELECT PARTY TYPE --";
            txtDesc.Clear();
            cmbPartyType.Focus();
            txtParty.Clear();
            txtGst.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            selectedPartyId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string partyType = cmbPartyType.Text.Trim();
            string partyName = txtParty.Text.Trim();
            string gst = txtGst.Text.Trim();
            string phn = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            string description = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(partyType) || partyType == "-- SELECT PARTY TYPE --")
            {
                MessageBox.Show("Please select party type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPartyType.Focus();
                return;
            }

            if (string.IsNullOrEmpty(partyName))
            {
                MessageBox.Show("Please enter party name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParty.Focus();
                return;
            }

            if (string.IsNullOrEmpty(gst))
            {
                MessageBox.Show("Please enter GST no.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGst.Focus();
                return;
            }

            if (string.IsNullOrEmpty(phn))
            {
                MessageBox.Show("Please enter phone no.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter E-Mail Id.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Please enter address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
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
                    string checkQuery = "SELECT COUNT(*) FROM GP_PARTY WHERE PTY_NAME = @PTY_NAME AND PTY_ID <> @PTY_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@PTY_NAME", partyName);
                        checkCmd.Parameters.AddWithValue("@PTY_ID", selectedPartyId);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Party name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtParty.Focus();
                            return;
                        }
                    }

                    if (selectedPartyId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertParty", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PTY_TYPE", partyType);
                        cmd.Parameters.AddWithValue("@PTY_NAME", partyName);
                        cmd.Parameters.AddWithValue("@PTY_GST", gst);
                        cmd.Parameters.AddWithValue("@PTY_PHN", phn);
                        cmd.Parameters.AddWithValue("@PTY_EMAIL", email);
                        cmd.Parameters.AddWithValue("@PTY_ADDRESS", address);
                        cmd.Parameters.AddWithValue("@PTY_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Party saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateParty", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PTY_ID", selectedPartyId);
                        cmd.Parameters.AddWithValue("@PTY_TYPE", partyType);
                        cmd.Parameters.AddWithValue("@PTY_NAME", partyName);
                        cmd.Parameters.AddWithValue("@PTY_GST", gst);
                        cmd.Parameters.AddWithValue("@PTY_PHN", phn);
                        cmd.Parameters.AddWithValue("@PTY_EMAIL", email);
                        cmd.Parameters.AddWithValue("@PTY_ADDRESS", address);
                        cmd.Parameters.AddWithValue("@PTY_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Party updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadPartyData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
            Common.EnableControl(new Control[] { cmbPartyType, txtParty, txtGst, txtPhone, txtEmail, txtAddress, txtDesc }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { cmbPartyType, txtParty, txtGst, txtPhone, txtEmail, txtAddress, txtDesc }, true);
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

        private void lvwPartyDtls_Click(object sender, EventArgs e)
        {
            if (lvwPartyDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwPartyDtls.SelectedItems[0];
                selectedPartyId = int.Parse(item.SubItems[0].Text);
                cmbPartyType.Text = item.SubItems[1].Text;
                txtParty.Text = item.SubItems[2].Text;
                txtGst.Text = item.SubItems[3].Text;
                txtPhone.Text = item.SubItems[4].Text;
                txtEmail.Text = item.SubItems[5].Text;
                txtAddress.Text = item.SubItems[6].Text;
                txtDesc.Text = item.SubItems[7].Text;
            }
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            Fielddisable();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            cmbPartyType.Focus();
        }
    }
}
