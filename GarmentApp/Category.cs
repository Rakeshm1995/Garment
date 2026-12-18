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
    public partial class Category : Form
    {
        private int selectedCategoryId = 0;

        public Category()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Category_Load(object sender, EventArgs e)
        {
            txtCategory.Focus();
            btnEdit.Enabled = false;

            //ListView columns
            lvwCategoryDtls.View = View.Details;
            lvwCategoryDtls.FullRowSelect = true;
            lvwCategoryDtls.GridLines = true;

            //Add Columns
            lvwCategoryDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwCategoryDtls.Columns.Add("CATEGORY NAME", 150, HorizontalAlignment.Left);
            lvwCategoryDtls.Columns.Add("DESCRIPTION", 220, HorizontalAlignment.Left);

            LoadCategoryData();
        }

        private void txtCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtCategory.Text == "")
                {
                    MessageBox.Show("Please enter category", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCategory.Focus();
                    return;
                }
                else
                {
                    txtDesc.Focus();
                }
            }
        }

        private void txtDesc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
            }
        }

        private void txtCategory_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategory.Text.Trim();
            string description = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(categoryName))
            {
                MessageBox.Show("Please enter category name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategory.Focus();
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
                    string checkQuery = "SELECT COUNT(*) FROM GP_CATEGORY WHERE CTG_NAME = @CTG_NAME AND CTG_ID <> @CTG_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@CTG_NAME", categoryName);
                        checkCmd.Parameters.AddWithValue("@CTG_ID", selectedCategoryId);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Category name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtCategory.Focus();
                            return;
                        }
                    }

                    if (selectedCategoryId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertCategory", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CTG_NAME", categoryName);
                        cmd.Parameters.AddWithValue("@CTG_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Category saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateCategory", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CTG_ID", selectedCategoryId);
                        cmd.Parameters.AddWithValue("@CTG_NAME", categoryName);
                        cmd.Parameters.AddWithValue("@CTG_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadCategoryData();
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
            txtCategory.Clear();
            txtDesc.Clear();
            txtCategory.Focus();
            selectedCategoryId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void LoadCategoryData()
        {
            lvwCategoryDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT CTG_ID, CTG_NAME, CTG_DESC FROM GP_CATEGORY ORDER BY CTG_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["CTG_ID"].ToString());
                    item.SubItems.Add(reader["CTG_NAME"].ToString());
                    item.SubItems.Add(reader["CTG_DESC"].ToString());
                    lvwCategoryDtls.Items.Add(item);
                }

                reader.Close();
            }
        }

        private void lvwCategoryDtls_Click(object sender, EventArgs e)
        {
            if (lvwCategoryDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwCategoryDtls.SelectedItems[0];
                selectedCategoryId = int.Parse(item.SubItems[0].Text);
                txtCategory.Text = item.SubItems[1].Text;
                txtDesc.Text = item.SubItems[2].Text;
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
            Common.EnableControl(new Control[] { txtCategory, txtDesc }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtCategory, txtDesc }, true);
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
            txtCategory.Focus();
        }
    }
}
