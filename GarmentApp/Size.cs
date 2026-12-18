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
    public partial class Size : Form
    {
        private int selectedSizeId = 0;
        public Size()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Size_Load(object sender, EventArgs e)
        {
            txtCategory.Focus();
            btnEdit.Enabled = false;

            //ListView columns
            lvwSizeDtls.View = View.Details;
            lvwSizeDtls.FullRowSelect = true;
            lvwSizeDtls.GridLines = true;

            //Add Columns
            lvwSizeDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwSizeDtls.Columns.Add("SIZE NAME", 150, HorizontalAlignment.Left);
            lvwSizeDtls.Columns.Add("DESCRIPTION", 220, HorizontalAlignment.Left);

            LoadSizeData();
        }

        private void txtCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtCategory.Text == "")
                {
                    MessageBox.Show("Please enter Size", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void ResetForm()
        {
            txtCategory.Clear();
            txtDesc.Clear();
            txtCategory.Focus();
            selectedSizeId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void LoadSizeData()
        {
            lvwSizeDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SIZE_ID, SIZE_NAME, SIZE_DESC FROM GP_SIZE ORDER BY SIZE_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["SIZE_ID"].ToString());
                    item.SubItems.Add(reader["SIZE_NAME"].ToString());
                    item.SubItems.Add(reader["SIZE_DESC"].ToString());
                    lvwSizeDtls.Items.Add(item);
                }

                reader.Close();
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
            Common.EnableControl(new Control[] { txtCategory, txtDesc }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtCategory, txtDesc }, true);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            txtCategory.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sizeName = txtCategory.Text.Trim();
            string description = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(sizeName))
            {
                MessageBox.Show("Please enter size name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    string checkQuery = "SELECT COUNT(*) FROM GP_SIZE WHERE SIZE_NAME = @SIZE_NAME AND SIZE_ID <> @SIZE_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@SIZE_NAME", sizeName);
                        checkCmd.Parameters.AddWithValue("@SIZE_ID", selectedSizeId);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Size name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtCategory.Focus();
                            return;
                        }
                    }

                    if (selectedSizeId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertSize", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SIZE_NAME", sizeName);
                        cmd.Parameters.AddWithValue("@SIZE_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Size saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateSize", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SIZE_ID", selectedSizeId);
                        cmd.Parameters.AddWithValue("@SIZE_NAME", sizeName);
                        cmd.Parameters.AddWithValue("@SIZE_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Size updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadSizeData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void lvwSizeDtls_Click(object sender, EventArgs e)
        {
            if (lvwSizeDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwSizeDtls.SelectedItems[0];
                selectedSizeId = int.Parse(item.SubItems[0].Text);
                txtCategory.Text = item.SubItems[1].Text;
                txtDesc.Text = item.SubItems[2].Text;
            }
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            Fielddisable();
        }
    }
}
