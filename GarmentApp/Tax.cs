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

namespace GarmentApp
{
    public partial class Tax : Form
    {
        private int selectedTaxId = 0;

        public Tax()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Tax_Load(object sender, EventArgs e)
        {
            cmbTax.Focus();
            btnEdit.Enabled = false;
            LoadTaxData();

            //ListView columns
            lvwTaxDtls.View = View.Details;
            lvwTaxDtls.FullRowSelect = true;
            lvwTaxDtls.GridLines = true;

            //Add Columns
            lvwTaxDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwTaxDtls.Columns.Add("TAX NAME", 120, HorizontalAlignment.Left);
            lvwTaxDtls.Columns.Add("TAX PER", 120, HorizontalAlignment.Left);
            lvwTaxDtls.Columns.Add("DESCRIPTION", 220, HorizontalAlignment.Left);

            cmbTax.Items.Insert(0, "-- SELECT TAX --");
            cmbTax.SelectedIndex = 0;
        }

        private void cmbTax_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbTax.Text == "" || cmbTax.Text == "-- SELECT TAX --")
                {
                    MessageBox.Show("Please select tax", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbTax.Focus();
                    return;
                }
                txtTaxPer.Focus();
            }
        }

        private void txtTaxPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtTaxPer.Text == "")
                {
                    MessageBox.Show("Please enter tax percent", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTaxPer.Focus();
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

        private void txtTaxPer_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Allow control keys (Backspace, Delete, etc.)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow only digits and one dot
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                MessageBox.Show("Only digits and a single dot (.) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If dot already exists, block another dot
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
                MessageBox.Show("Only one dot (.) is allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If there is already a dot, allow only 2 digits after it
            if (txt.Text.Contains("."))
            {
                int index = txt.Text.IndexOf(".");
                string afterDot = txt.Text.Substring(index + 1);

                if (afterDot.Length >= 2 && txt.SelectionStart > index)
                {
                    e.Handled = true;
                    MessageBox.Show("Only 2 digits are allowed after the decimal point.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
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

        private void LoadTaxData()
        {
            lvwTaxDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT TAX_ID, TAX_NAME, TAX_PER, PTY_DESC FROM GP_TAX ORDER BY TAX_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["TAX_ID"].ToString());
                    item.SubItems.Add(reader["TAX_NAME"].ToString());
                    item.SubItems.Add(reader["TAX_PER"].ToString());
                    item.SubItems.Add(reader["PTY_DESC"].ToString());
                    lvwTaxDtls.Items.Add(item);
                }

                reader.Close();
            }
        }

        private void ResetForm()
        {
            cmbTax.SelectedIndex = -1;
            cmbTax.Text = "-- SELECT TAX --";
            txtDesc.Clear();
            cmbTax.Focus();
            txtTaxPer.Clear();
            selectedTaxId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string taxName = cmbTax.Text.Trim();
            string taxPer = txtTaxPer.Text.Trim();
            string description = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(taxName) || taxName == "-- SELECT TAX --")
            {
                MessageBox.Show("Please select tax name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTax.Focus();
                return;
            }

            if (string.IsNullOrEmpty(taxPer))
            {
                MessageBox.Show("Please enter tax percent(%).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaxPer.Focus();
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd;

                    if (selectedTaxId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertTax", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TAX_NAME", taxName);
                        cmd.Parameters.AddWithValue("@TAX_PER", taxPer);
                        cmd.Parameters.AddWithValue("@PTY_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Tax saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateTax", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TAX_ID", selectedTaxId);
                        cmd.Parameters.AddWithValue("@TAX_NAME", taxName);
                        cmd.Parameters.AddWithValue("@TAX_PER", taxPer);
                        cmd.Parameters.AddWithValue("@PTY_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Tax updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadTaxData();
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
            Common.EnableControl(new Control[] { txtTaxPer, cmbTax, txtDesc }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtTaxPer, cmbTax, txtDesc }, true);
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

        private void lvwTaxDtls_Click(object sender, EventArgs e)
        {
            if (lvwTaxDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwTaxDtls.SelectedItems[0];
                selectedTaxId = int.Parse(item.SubItems[0].Text);
                cmbTax.Text = item.SubItems[1].Text;
                txtTaxPer.Text = item.SubItems[2].Text;
                txtDesc.Text = item.SubItems[3].Text;
            }
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            Fielddisable();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            cmbTax.Focus();
        }
    }
}
