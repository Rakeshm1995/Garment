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
    public partial class Company : Form
    {
        private int selectedCompanyId = 0; // 0 means insert; >0 means update

        public Company()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        public class GSTValidation
        {
            public static bool ValidateGST(string gstNumber)
            {
                string gstPattern = @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[A-Z0-9]{1}Z[A-Z0-9]{1}$";

                return Regex.IsMatch(gstNumber, gstPattern);
            }
        }

        public class PAN_Aadhar_Validation
        {
            public static bool ValidatePANorAadhar(string input)
            {
                string panPattern = @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$";
                string aadharPattern = @"^\d{12}$";

                if (Regex.IsMatch(input, panPattern) || Regex.IsMatch(input, aadharPattern))
                {
                    return true; // Valid PAN or Aadhar
                }
                return false; // Invalid input
            }
        }

        private void Company_Load(object sender, EventArgs e)
        {
            txtCompName.Focus();
            btnEdit.Enabled = false;

            //ListView columns
            lvwCompanyDtls.View = View.Details;
            lvwCompanyDtls.FullRowSelect = true;
            lvwCompanyDtls.GridLines = true;

            //Add Columns
            lvwCompanyDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwCompanyDtls.Columns.Add("COMPANY NAME", 120, HorizontalAlignment.Left);
            lvwCompanyDtls.Columns.Add("GST NO", 120, HorizontalAlignment.Left);
            lvwCompanyDtls.Columns.Add("PAN NO", 120, HorizontalAlignment.Left);
            lvwCompanyDtls.Columns.Add("MOBILE", 100, HorizontalAlignment.Left);
            lvwCompanyDtls.Columns.Add("E-MAIL", 100, HorizontalAlignment.Left);
            lvwCompanyDtls.Columns.Add("ADDRESS", 220, HorizontalAlignment.Left);

            LoadCompanyData();
        }

        private void txtCompName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtCompName.Text == "")
                {
                    MessageBox.Show("Please enter company name", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCompName.Focus();
                    return;
                }
                else
                {
                    txtGstNo.Focus();
                }
            }
        }

        private void txtGstNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtGstNo.Text == "")
                {
                    MessageBox.Show("Please enter GST No", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtGstNo.Focus();
                    return;
                }
                else
                {
                    txtPanNo.Focus();
                }
            }
        }

        private void txtPanNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtPanNo.Text == "")
                {
                    MessageBox.Show("Please enter PAN No", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPanNo.Focus();
                    return;
                }
                else
                {
                    txtMob.Focus();
                }
            }
        }

        private void txtMob_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMob.Text == "" || txtMob.Text.Length != 10)
                {
                    MessageBox.Show("Please enter a valid 10 digit mobile number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMob.Focus();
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
                else
                {
                    btnSave.Focus();
                }
            }
        }

        private void txtCompName_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtMob_KeyPress(object sender, KeyPressEventArgs e)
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
            if (txtMob.Text.Length >= 10 && !char.IsControl(e.KeyChar))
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

        private void txtGstNo_Leave(object sender, EventArgs e)
        {
            string input = txtGstNo.Text.Trim();

            // Allow moving to the next field if input is empty
            if (string.IsNullOrEmpty(input))
            {
                return;
            }

            // Validate GST number if entered
            if (!GSTValidation.ValidateGST(input))
            {
                MessageBox.Show("Invalid GST Number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGstNo.Focus(); // Keep focus on the GST field
            }
        }

        private void txtGstNo_TextChanged(object sender, EventArgs e)
        {
            txtGstNo.Text = txtGstNo.Text.ToUpper();
            txtGstNo.SelectionStart = txtGstNo.Text.Length;
        }

        private void txtPanNo_Leave(object sender, EventArgs e)
        {
            string input = txtPanNo.Text.Trim();

            // If input is empty, allow focus to move to the next field
            if (string.IsNullOrEmpty(input))
            {
                return; // Do nothing and move to the next field
            }

            // Validate PAN or Aadhar format
            if (!PAN_Aadhar_Validation.ValidatePANorAadhar(input))
            {
                MessageBox.Show("Invalid PAN Card Number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPanNo.Focus(); // Keep focus on the same field
            }
        }

        private void txtPanNo_TextChanged(object sender, EventArgs e)
        {
            txtPanNo.Text = txtPanNo.Text.ToUpper();
            txtPanNo.SelectionStart = txtPanNo.Text.Length;
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txtEmail.SelectionStart;
            txtEmail.Text = txtEmail.Text.ToLower();
            txtEmail.SelectionStart = selectionStart; // maintain cursor position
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Collect form input
            string cmpName = txtCompName.Text.Trim();
            string gstNo = txtGstNo.Text.Trim();
            string panNo = txtPanNo.Text.Trim();
            string mobile = txtMob.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            string terms = txtTerms.Text.Trim();

            if (string.IsNullOrEmpty(cmpName))
            {
                MessageBox.Show("Please enter company name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompName.Focus();
                return;
            }
            if (string.IsNullOrEmpty(gstNo))
            {
                MessageBox.Show("Please enter GST number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGstNo.Focus();
                return;
            }
            if (string.IsNullOrEmpty(panNo))
            {
                MessageBox.Show("Please enter PAN number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPanNo.Focus();
                return;
            }
            if (string.IsNullOrEmpty(mobile))
            {
                MessageBox.Show("Please enter mobile number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMob.Focus();
                return;
            }
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter E-mail ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Please enter address.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return;
            }

            // SQL connection string (update with your credentials)
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    SqlCommand cmd;

                    //Check if item already exists
                    string checkQuery = "SELECT COUNT(*) FROM GP_COMPANY WHERE CMP_NAME = @CMP_NAME AND CMP_ID <> @CMP_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@CMP_NAME", cmpName);
                        checkCmd.Parameters.AddWithValue("@CMP_ID", selectedCompanyId);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Company name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtCompName.Focus();
                            return;
                        }
                    }

                    if (selectedCompanyId > 0)
                    {
                        // Update existing company
                        cmd = new SqlCommand("sp_UpdateCompany", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CMP_ID", selectedCompanyId);
                    }
                    else
                    {
                        // Insert new company
                        cmd = new SqlCommand("sp_InsertCompany", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                    }

                    // Common parameters
                    cmd.Parameters.AddWithValue("@CMP_NAME", cmpName);
                    cmd.Parameters.AddWithValue("@CMP_GSTNO", gstNo);
                    cmd.Parameters.AddWithValue("@CMP_PANNO", panNo);
                    cmd.Parameters.AddWithValue("@CMP_MOB", mobile);
                    cmd.Parameters.AddWithValue("@CMP_EMAIL", email);
                    cmd.Parameters.AddWithValue("@CMP_ADDRESS", address);

                    cmd.ExecuteNonQuery();

                    // CMP_TERMS isn't handled by sp_InsertCompany/sp_UpdateCompany, so persist it
                    // with a direct update rather than touching those stored procedures.
                    int companyId = selectedCompanyId;
                    if (companyId <= 0)
                    {
                        using (SqlCommand idCmd = new SqlCommand("SELECT TOP 1 CMP_ID FROM GP_COMPANY WHERE CMP_NAME = @CMP_NAME ORDER BY CMP_ID DESC", con))
                        {
                            idCmd.Parameters.AddWithValue("@CMP_NAME", cmpName);
                            object idResult = idCmd.ExecuteScalar();
                            companyId = idResult != null ? Convert.ToInt32(idResult) : 0;
                        }
                    }

                    if (companyId > 0)
                    {
                        using (SqlCommand termsCmd = new SqlCommand("UPDATE GP_COMPANY SET CMP_TERMS = @CMP_TERMS WHERE CMP_ID = @CMP_ID", con))
                        {
                            termsCmd.Parameters.AddWithValue("@CMP_TERMS", string.IsNullOrEmpty(terms) ? (object)DBNull.Value : terms);
                            termsCmd.Parameters.AddWithValue("@CMP_ID", companyId);
                            termsCmd.ExecuteNonQuery();
                        }
                    }

                    string message = selectedCompanyId > 0 ? "Company data updated successfully!" : "Company data saved successfully!";
                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadCompanyData();
                    ResetFormFields();

                    selectedCompanyId = 0; // Reset for future inserts
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadCompanyData()
        {
            lvwCompanyDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT CMP_ID, CMP_NAME, CMP_GSTNO, CMP_PANNO, CMP_MOB, CMP_EMAIL, CMP_ADDRESS, CMP_TERMS FROM GP_COMPANY ORDER BY CMP_NAME";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["CMP_ID"].ToString());
                    item.SubItems.Add(reader["CMP_NAME"].ToString());
                    item.SubItems.Add(reader["CMP_GSTNO"].ToString());
                    item.SubItems.Add(reader["CMP_PANNO"].ToString());
                    item.SubItems.Add(reader["CMP_MOB"].ToString());
                    item.SubItems.Add(reader["CMP_EMAIL"].ToString());
                    item.SubItems.Add(reader["CMP_ADDRESS"].ToString());

                    // Terms & Conditions is too long for the grid; carry it on the row for the detail form instead.
                    item.Tag = reader["CMP_TERMS"] == DBNull.Value ? "" : reader["CMP_TERMS"].ToString();

                    lvwCompanyDtls.Items.Add(item);
                }
            }
        }

        private void ResetFormFields()
        {
            txtCompName.Text = "";
            txtGstNo.Text = "";
            txtPanNo.Text = "";
            txtMob.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtTerms.Text = "";
            FieldEnable();
        }

        private void lvwCompanyDtls_DoubleClick(object sender, EventArgs e)
        {
            //if (lvwCompanyDtls.SelectedItems.Count > 0)
            //{
            //    ListViewItem item = lvwCompanyDtls.SelectedItems[0]; // Get selected row

            //    // Populate form fields with the selected row data
            //    txtCompName.Text = item.SubItems[1].Text;
            //    txtGstNo.Text = item.SubItems[2].Text;
            //    txtPanNo.Text = item.SubItems[3].Text;
            //    txtMob.Text = item.SubItems[4].Text;
            //    txtEmail.Text = item.SubItems[5].Text;
            //    txtAddress.Text = item.SubItems[6].Text;

            //    // Store ITEM_ID in the Tag property of the TextBox or a variable
            //    txtCompName.Tag = item.SubItems[1].Text;
            //}
            //btnEdit.Enabled = true;
            //btnSave.Enabled = false;
            //Fielddisable();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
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
            Common.EnableControl(new Control[] { txtCompName, txtGstNo, txtPanNo, txtMob, txtEmail, txtAddress, txtTerms }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtCompName, txtGstNo, txtPanNo, txtMob, txtEmail, txtAddress, txtTerms }, true);
        }

        private void lvwCompanyDtls_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvwCompanyDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwCompanyDtls.SelectedItems[0];

                selectedCompanyId = Convert.ToInt32(item.SubItems[0].Text); // Assuming ID is in the first column
                txtCompName.Text = item.SubItems[1].Text;
                txtGstNo.Text = item.SubItems[2].Text;
                txtPanNo.Text = item.SubItems[3].Text;
                txtMob.Text = item.SubItems[4].Text;
                txtEmail.Text = item.SubItems[5].Text;
                txtAddress.Text = item.SubItems[6].Text;
                txtTerms.Text = item.Tag as string ?? "";
            }
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            Fielddisable();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetFormFields();
            txtCompName.Focus();
        }
    }
}
