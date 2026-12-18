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
    public partial class Item : Form
    {
        private int selectedItemId = 0;
        public Item()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Item_Load(object sender, EventArgs e)
        {
            txtItemName.Focus();
            LoadCategoryName();
            LoadItemData();
            btnEdit.Enabled = false;

            //ListView columns
            lvwItemDtls.View = View.Details;
            lvwItemDtls.FullRowSelect = true;
            lvwItemDtls.GridLines = true;

            //Add Columns
            lvwItemDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwItemDtls.Columns.Add("ITEM NAME", 100, HorizontalAlignment.Left);
            lvwItemDtls.Columns.Add("CATEGORY", 100, HorizontalAlignment.Left);
            lvwItemDtls.Columns.Add("DESCRIPTION", 180, HorizontalAlignment.Left);
            
        }

        private void txtItemName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtItemName.Text == "")
                {
                    MessageBox.Show("Please enter item name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemName.Focus();
                    return;
                }
                cmbCategory.Focus();
            }
        }

        private void cmbCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbCategory.Text == "" || cmbCategory.Text == "-- SELECT CATEGORY --")
                {
                    MessageBox.Show("Please select category name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCategory.Focus();
                    return;
                }
                txtDesc.Focus();
            }
        }

        private void txtDesc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
            }
        }

        private void txtItemName_KeyPress(object sender, KeyPressEventArgs e)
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

        private void LoadCategoryName()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT CTG_NAME FROM GP_CATEGORY WHERE CTG_NAME IS NOT NULL AND CTG_NAME <> '' ORDER BY CTG_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbCategory.Items.Clear(); // Clear existing Category if any
                    cmbCategory.Items.Add("-- SELECT CATEGORY --");
                    while (reader.Read())
                    {
                        string itemName = reader["CTG_NAME"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(itemName))
                        {
                            cmbCategory.Items.Add(itemName);
                        }
                    }

                    if (cmbCategory.Items.Count > 0)
                    {
                        cmbCategory.SelectedIndex = 0; // Optionally select the first item
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
            }
        }

        private void LoadItemData()
        {
            lvwItemDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ITEM_ID, ITEM_NAME, ITEM_CTG, ITEM_DESC FROM GP_ITEM ORDER BY ITEM_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["ITEM_ID"].ToString());
                    item.SubItems.Add(reader["ITEM_NAME"].ToString());
                    item.SubItems.Add(reader["ITEM_CTG"].ToString());
                    item.SubItems.Add(reader["ITEM_DESC"].ToString());
                    lvwItemDtls.Items.Add(item);
                }

                reader.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string itemName = txtItemName.Text.Trim();
            string ctgName = cmbCategory.Text.Trim();
            string description = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(itemName))
            {
                MessageBox.Show("Please enter item name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItemName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(ctgName) || ctgName == "-- SELECT CATEGORY --")
            {
                MessageBox.Show("Please select category name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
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
                    string checkQuery = "SELECT COUNT(*) FROM GP_ITEM WHERE ITEM_NAME = @ITEM_NAME AND ITEM_ID <> @ITEM_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@ITEM_NAME", itemName);
                        checkCmd.Parameters.AddWithValue("@ITEM_ID", selectedItemId);  // 0 for new, actual ID for edit
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Item name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtItemName.Focus();
                            return;
                        }
                    }


                    if (selectedItemId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertItem", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ITEM_NAME", itemName);
                        cmd.Parameters.AddWithValue("@ITEM_CTG", ctgName);
                        cmd.Parameters.AddWithValue("@ITEM_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Item saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateItem", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ITEM_ID", selectedItemId);
                        cmd.Parameters.AddWithValue("@ITEM_NAME", itemName);
                        cmd.Parameters.AddWithValue("@ITEM_CTG", ctgName);
                        cmd.Parameters.AddWithValue("@ITEM_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadItemData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ResetForm()
        {
            txtItemName.Clear();
            txtDesc.Clear();
            txtItemName.Focus();
            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "-- SELECT CATEGORY --";
            selectedItemId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void lvwItemDtls_Click(object sender, EventArgs e)
        {
            if (lvwItemDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwItemDtls.SelectedItems[0];
                selectedItemId = int.Parse(item.SubItems[0].Text);
                txtItemName.Text = item.SubItems[1].Text;
                cmbCategory.Text = item.SubItems[2].Text;
                txtDesc.Text = item.SubItems[3].Text;
            }
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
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
            Common.EnableControl(new Control[] { txtItemName, cmbCategory, txtDesc }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtItemName, cmbCategory, txtDesc }, true);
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            txtItemName.Focus();
        }
        //private void LoadItemData()
        //{
        //    lvwItemDtls.Items.Clear();

        //    string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        //    using (SqlConnection con = new SqlConnection(connectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("SELECT ITEM_ID, ITEM_NAME, ITEM_CTG, ITEM_DESC FROM GP_ITEM ORDER BY ITEM_NAME", con);
        //        con.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();

        //        while (reader.Read())
        //        {
        //            ListViewItem item = new ListViewItem(reader["ITEM_ID"].ToString());
        //            item.SubItems.Add(reader["ITEM_NAME"].ToString());
        //            item.SubItems.Add(reader["ITEM_CTG"].ToString());
        //            item.SubItems.Add(reader["ITEM_DESC"].ToString());
        //            lvwItemDtls.Items.Add(item);
        //        }

        //        reader.Close();
        //    }
        //}
    }
}
