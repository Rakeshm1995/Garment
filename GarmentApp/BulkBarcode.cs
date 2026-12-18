using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace GarmentApp
{
    public partial class BulkBarcode : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        public BulkBarcode()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void BulkBarcode_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            cmbItem.Focus();
            LoadItemName();
            LoadCategoryName();
            LoadTaxPer();

            //ListView columns
            lvwBulkPacket.View = View.Details;
            lvwBulkPacket.FullRowSelect = true;
            lvwBulkPacket.GridLines = true;

            //Add Columns
            lvwBulkPacket.Columns.Add("BULKPACKET ID", 150, HorizontalAlignment.Left);
            lvwBulkPacket.Columns.Add("ITEM NAME", 120, HorizontalAlignment.Left);
            lvwBulkPacket.Columns.Add("CATEGORY", 100, HorizontalAlignment.Left);
            lvwBulkPacket.Columns.Add("SIZE", 60, HorizontalAlignment.Left);
            lvwBulkPacket.Columns.Add("TAX PERCENT", 90, HorizontalAlignment.Right);
            lvwBulkPacket.Columns.Add("PIECES", 80, HorizontalAlignment.Right);
            lvwBulkPacket.Columns.Add("MRP PER PCS", 120, HorizontalAlignment.Right);

            cmbItem.Items.Insert(0, "-- SELECT ITEM --");
            cmbItem.SelectedIndex = 0;

            cmbCategory.Items.Insert(0, "-- SELECT CATEGORY --");
            cmbCategory.SelectedIndex = 0;

            cmbSize.Items.Insert(0, "-- SELECT SIZE --");
            cmbSize.SelectedIndex = 0;

            cmbTaxPer.Items.Insert(0, "-- SELECT TAX(%) --");
            cmbTaxPer.SelectedIndex = 0;

            txtBulkPacket.Text = "SEARCH BULKPACKET";
            txtBulkPacket.ForeColor = Color.Gray;

            ResetForm();
            btnEdit.Enabled = false;
        }

        private void LoadItemName()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT ITEM_NAME FROM GP_ITEM WHERE ITEM_NAME IS NOT NULL AND ITEM_NAME <> '' ORDER BY ITEM_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbItem.Items.Clear(); // Clear existing Item if any
                    //cmbItem.Items.Add("-- SELECT ITEM --");
                    while (reader.Read())
                    {
                        string itemName = reader["ITEM_NAME"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(itemName))
                        {
                            cmbItem.Items.Add(itemName);
                        }
                    }

                    if (cmbItem.Items.Count > 0)
                    {
                        cmbItem.SelectedIndex = 0; // Optionally select the first item
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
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
                    //cmbCategory.Items.Add("-- SELECT CATEGORY --");
                    while (reader.Read())
                    {
                        string categoryName = reader["CTG_NAME"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(categoryName))
                        {
                            cmbCategory.Items.Add(categoryName);
                        }
                    }

                    if (cmbCategory.Items.Count > 0)
                    {
                        cmbCategory.SelectedIndex = 0; // Optionally select the first Category
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
            }
        }

        private void LoadTaxPer()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            //string query = "SELECT TAX_PER FROM GP_TAX WHERE TAX_PER IS NOT NULL AND TAX_PER <> '' ORDER BY TAX_PER";
            string query = "SELECT TAX_PER FROM GP_TAX WHERE TAX_PER IS NOT NULL ORDER BY TAX_PER";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbTaxPer.Items.Clear(); // Clear existing TaxPer if any
                    //cmbTaxPer.Items.Add("-- SELECT TAX(%) --");
                    while (reader.Read())
                    {
                        string taxPer = reader["TAX_PER"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(taxPer))
                        {
                            cmbTaxPer.Items.Add(taxPer);
                        }
                    }

                    if (cmbTaxPer.Items.Count > 0)
                    {
                        cmbTaxPer.SelectedIndex = 0; // Optionally select the first TaxPer
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
            }
        }

        private void Resetfields()
        {
            cmbItem.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            cmbSize.SelectedIndex = 0;
            cmbTaxPer.SelectedIndex = 0;
            txtQty.Clear();
            txtMrpPerPc.Clear();
            cmbItem.Focus();
        }

        private void ResetForm()
        {
            cmbItem.Enabled = false;
            cmbCategory.Enabled = false;
            cmbSize.Enabled = false;
            cmbTaxPer.Enabled = false;
            txtQty.Enabled = false;
            txtMrpPerPc.Enabled = false;
        }

        private void NewReset()
        {
            cmbItem.SelectedIndex = -1;
            cmbItem.Text = "-- SELECT ITEM --";

            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "-- SELECT CATEGORY --";

            cmbSize.SelectedIndex = -1;
            cmbSize.Text = "-- SELECT SIZE --";

            cmbTaxPer.SelectedIndex = -1;
            cmbTaxPer.Text = "-- SELECT TAX(%) --";

            txtBulkPacket.Text = "SEARCH BULKPACKET";
            txtBulkPacket.ForeColor = Color.Gray;

            lvwBulkPacket.Items.Clear();
            txtQty.Text = "";
            txtMrpPerPc.Text = "";
            txtPacket.Text = "";
            chkSelectAll.Checked = false;
            dtpDate.Value = System.DateTime.Today;
        }

        private void cmbItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbItem.Text == "")
                {
                    MessageBox.Show("Please select item name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbItem.Focus();
                    return;
                }
                cmbCategory.Focus();
            }
        }

        private void cmbCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbCategory.Text == "")
                {
                    MessageBox.Show("Please select category", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbCategory.Focus();
                    return;
                }
                cmbSize.Focus();
            }
        }

        private void cmbSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbSize.Text == "")
                {
                    MessageBox.Show("Please select size", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbSize.Focus();
                    return;
                }
                cmbTaxPer.Focus();
            }
        }

        private void cmbTaxPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbTaxPer.Text == "")
                {
                    MessageBox.Show("Please select Tax Percent", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbTaxPer.Focus();
                    return;
                }
                txtQty.Focus();
            }
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtQty.Text == "" || txtQty.Text == "0")
                {
                    MessageBox.Show("Please enter quantity/ Quantity can't be zero", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtQty.Focus();
                    return;
                }
                txtMrpPerPc.Focus();
            }
        }

        private void txtMrpPerPc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMrpPerPc.Text == "" || txtMrpPerPc.Text == "0")
                {
                    MessageBox.Show("Please enter MRP Per Pcs/ MRP can't be zero", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMrpPerPc.Focus();
                    return;
                }
                btnAdd.Focus();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Resetfields();
            txtPacket.Clear();
            txtBulkPacket.Clear();
            lvwBulkPacket.Items.Clear();
            txtBulkPacket.Text = "SEARCH BULKPACKET";
            txtBulkPacket.ForeColor = Color.Gray;
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            dtpDate.Value = System.DateTime.Today;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //// Check if all required fields are filled
            //if (string.IsNullOrWhiteSpace(cmbItem.Text) ||
            //    string.IsNullOrWhiteSpace(cmbCategory.Text) ||
            //    string.IsNullOrWhiteSpace(cmbSize.Text) ||
            //    string.IsNullOrWhiteSpace(cmbTaxPer.Text) ||
            //    string.IsNullOrWhiteSpace(txtQty.Text) ||
            //    string.IsNullOrWhiteSpace(txtMrpPerPc.Text))
            //{
            //    MessageBox.Show("Please fill in all required fields before adding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //// Parse quantity
            //int quantity = 1;
            //if (!int.TryParse(txtQty.Text, out quantity) || quantity <= 0)
            //{
            //    MessageBox.Show("Please enter a valid positive quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //// If a row is selected, update only that one row
            //if (lvwBulkPacket.SelectedItems.Count > 0)
            //{
            //    ListViewItem item = lvwBulkPacket.SelectedItems[0]; // Get the selected row

            //    // Update the selected row with new values
            //    item.SubItems[1].Text = cmbItem.SelectedItem.ToString();
            //    item.SubItems[2].Text = cmbCategory.SelectedItem.ToString();
            //    item.SubItems[3].Text = cmbSize.SelectedItem.ToString();
            //    item.SubItems[4].Text = cmbTaxPer.SelectedItem.ToString();
            //    item.SubItems[5].Text = txtQty.Text;
            //    item.SubItems[6].Text = Convert.ToDecimal(txtMrpPerPc.Text).ToString("0.00");
            //}
            //else
            //{
            //        ListViewItem item = new ListViewItem(""); // Empty for the checkbox column
            //        item.Checked = false;

            //        item.SubItems.Add(cmbItem.SelectedItem.ToString());
            //        item.SubItems.Add(cmbCategory.SelectedItem.ToString());
            //        item.SubItems.Add(cmbSize.SelectedItem.ToString());
            //        item.SubItems.Add(cmbTaxPer.SelectedItem.ToString());
            //        item.SubItems.Add(txtQty.Text); // Each row is treated as 1 quantity
            //        //item.SubItems.Add(txtMrpPerPc.Text).ToString("0.00");
            //        decimal mrp = 0;
            //        decimal.TryParse(txtMrpPerPc.Text, out mrp);
            //        item.SubItems.Add(mrp.ToString("0.00"));

            //        lvwBulkPacket.Items.Add(item);
            //}

            //Resetfields();
            //cmbItem.Focus();

            if (cmbItem.SelectedIndex == -1 || cmbItem.Text == "-- SELECT ITEM --" ||
                cmbCategory.SelectedIndex == -1 || cmbCategory.Text == "-- SELECT CATEGORY --" ||
                cmbSize.SelectedIndex == -1 || cmbSize.Text == "-- SELECT SIZE --" ||
                cmbTaxPer.SelectedIndex == -1 || cmbTaxPer.Text == "-- SELECT TAX(%) --" ||
                string.IsNullOrWhiteSpace(txtQty.Text) ||
                string.IsNullOrWhiteSpace(txtMrpPerPc.Text))
            {
                MessageBox.Show("Please fill in all required fields before adding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Parse quantity
            int quantity = 1;
            if (!int.TryParse(txtQty.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid positive quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // If a row is selected, update only that one row
            if (lvwBulkPacket.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBulkPacket.SelectedItems[0]; // Get the selected row

                // Update the selected row with new values
                item.SubItems[1].Text = (cmbItem.SelectedItem != null) ? cmbItem.SelectedItem.ToString() : string.Empty;
                item.SubItems[2].Text = (cmbCategory.SelectedItem != null) ? cmbCategory.SelectedItem.ToString() : string.Empty;
                item.SubItems[3].Text = (cmbSize.SelectedItem != null) ? cmbSize.SelectedItem.ToString() : string.Empty;
                item.SubItems[4].Text = (cmbTaxPer.SelectedItem != null) ? cmbTaxPer.SelectedItem.ToString() : string.Empty;

                item.SubItems[5].Text = txtQty.Text;
                item.SubItems[6].Text = Convert.ToDecimal(txtMrpPerPc.Text).ToString("0.00");
            }
            else
            {
                ListViewItem item = new ListViewItem(""); // Empty for the checkbox column
                item.Checked = false;

                item.SubItems.Add(cmbItem.SelectedItem.ToString());
                item.SubItems.Add(cmbCategory.SelectedItem.ToString());
                item.SubItems.Add(cmbSize.SelectedItem.ToString());
                item.SubItems.Add(cmbTaxPer.SelectedItem.ToString());
                item.SubItems.Add(txtQty.Text); // Each row is treated as 1 quantity
                decimal mrp = 0;
                decimal.TryParse(txtMrpPerPc.Text, out mrp);
                item.SubItems.Add(mrp.ToString("0.00"));

                lvwBulkPacket.Items.Add(item);
            }

            Resetfields();
            cmbItem.Focus();
        }

        private void lvwBulkPacket_DoubleClick(object sender, EventArgs e)
        {
            if (lvwBulkPacket.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBulkPacket.SelectedItems[0]; // Get selected row

                if (!string.IsNullOrWhiteSpace(item.SubItems[0].Text)) // if first column has value
                {
                    // Populate form fields with the selected row data
                    cmbItem.Text = item.SubItems[1].Text;
                    cmbCategory.Text = item.SubItems[2].Text;
                    cmbSize.Text = item.SubItems[3].Text;
                    cmbTaxPer.Text = item.SubItems[4].Text;
                    txtQty.Text = item.SubItems[5].Text;
                    txtMrpPerPc.Text = item.SubItems[6].Text;

                    if (txtBulkPacket.Text != "SEARCH BULKPACKET")
                    {
                        btnSave.Enabled = false;
                        btnEdit.Enabled = true;
                        ResetForm();
                    }
                    else
                    {
                        btnSave.Enabled = false;
                        btnEdit.Enabled = false;
                    }
                }
                else
                {
                    // If first column is empty → just populate fields
                    cmbItem.Text = item.SubItems[1].Text;
                    cmbCategory.Text = item.SubItems[2].Text;
                    cmbSize.Text = item.SubItems[3].Text;
                    cmbTaxPer.Text = item.SubItems[4].Text;
                    txtQty.Text = item.SubItems[5].Text;
                    txtMrpPerPc.Text = item.SubItems[6].Text;
                }
            }
        }

        private int GetLastBulkPacketSerial(SqlConnection con, string prefix)
        {
            string query = "SELECT MAX(CAST(RIGHT(BULK_PACKET, 3) AS INT)) FROM GP_BULKPACKET WHERE BULK_PACKET LIKE @prefix + '%'";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                var result = cmd.ExecuteScalar();
                return (result != DBNull.Value && result != null) ? Convert.ToInt32(result) : 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //if (lvwBulkPacket.Items.Count == 0)
            //{
            //    MessageBox.Show("No data to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}

            //try
            //{
            //    using (SqlConnection con = new SqlConnection(connectionString))
            //    {
            //        con.Open();

            //        // STEP 1: Generate a PACKET NO (used for all entries in this batch)
            //        string packetNo = "PKT" + DateTime.Now.ToString("yyMMddHHmmss");

            //        // STEP 2: Generate prefix for BULK_PACKET
            //        string prefix = "BP" + DateTime.Now.ToString("yyMMdd");
            //        int serial = GetLastBulkPacketSerial(con, prefix);

            //        foreach (ListViewItem item in lvwBulkPacket.Items)
            //        {
            //            serial++;
            //            string bulkPacketId = prefix + serial.ToString("D3");

            //            using (SqlCommand cmd = new SqlCommand("sp_Insert_BULKPACKET", con))
            //            {
            //                cmd.CommandType = CommandType.StoredProcedure;

            //                cmd.Parameters.AddWithValue("@BULK_PACKET", bulkPacketId);
            //                cmd.Parameters.AddWithValue("@BULKPKT_NO", packetNo); // 👈 Pass Packet Number
            //                cmd.Parameters.AddWithValue("@BULK_DATE", DateTime.Now);
            //                cmd.Parameters.AddWithValue("@BULK_ITEM", item.SubItems[1].Text);
            //                cmd.Parameters.AddWithValue("@BULK_CATEGORY", item.SubItems[2].Text);
            //                cmd.Parameters.AddWithValue("@BULK_SIZE", item.SubItems[3].Text);
            //                cmd.Parameters.AddWithValue("@BULK_TAXPER", Convert.ToDecimal(item.SubItems[4].Text));
            //                cmd.Parameters.AddWithValue("@BULK_PCS", Convert.ToInt32(item.SubItems[5].Text));
            //                cmd.Parameters.AddWithValue("@BULK_MRPPERPCS", Convert.ToDecimal(item.SubItems[6].Text));
            //                cmd.Parameters.AddWithValue("@BULK_STATUS", "Available");

            //                cmd.ExecuteNonQuery();
            //            }

            //            // Update BulkPacket ID in ListView
            //            item.SubItems[0].Text = bulkPacketId;
            //        }

            //        // Optionally display the packet number
            //        txtPacket.Text = packetNo; // If you have a TextBox for Packet #

            //        MessageBox.Show("Bulk packet data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error saving bulk packet data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            if (lvwBulkPacket.Items.Count == 0)
            {
                MessageBox.Show("No data to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Step 1: Packet No
                    string packetNo = txtPacket.Text.Trim();
                    if (string.IsNullOrEmpty(packetNo))
                    {
                        packetNo = "PKT" + DateTime.Now.ToString("yyMMddHHmmss");
                    }

                    string prefix = "BP" + DateTime.Now.ToString("yyMMdd");
                    int serial = GetLastBulkPacketSerial(con, prefix);

                    foreach (ListViewItem item in lvwBulkPacket.Items)
                    {
                        string bulkPacketId = item.SubItems[0].Text;

                        bool isNew = string.IsNullOrWhiteSpace(bulkPacketId);
                        if (isNew)
                        {
                            serial++;
                            bulkPacketId = prefix + serial.ToString("D3");
                        }

                        using (SqlCommand cmd = new SqlCommand(isNew ? "sp_Insert_BULKPACKET" : "sp_Update_BULKPACKET", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@BULK_PACKET", bulkPacketId);
                            cmd.Parameters.AddWithValue("@BULKPKT_NO", packetNo);
                            cmd.Parameters.AddWithValue("@BULK_DATE", DateTime.Now);
                            cmd.Parameters.AddWithValue("@BULK_ITEM", item.SubItems[1].Text);
                            cmd.Parameters.AddWithValue("@BULK_CATEGORY", item.SubItems[2].Text);
                            cmd.Parameters.AddWithValue("@BULK_SIZE", item.SubItems[3].Text);
                            cmd.Parameters.AddWithValue("@BULK_TAXPER", Convert.ToDecimal(item.SubItems[4].Text));
                            cmd.Parameters.AddWithValue("@BULK_PCS", Convert.ToInt32(item.SubItems[5].Text));
                            cmd.Parameters.AddWithValue("@BULK_MRPPERPCS", Convert.ToDecimal(item.SubItems[6].Text));
                            cmd.Parameters.AddWithValue("@BULK_STATUS", "Available");

                            cmd.ExecuteNonQuery();
                        }

                        item.SubItems[0].Text = bulkPacketId;
                    }

                    txtPacket.Text = packetNo;
                    MessageBox.Show("Bulk packet data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving bulk packet data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if input is not a digit or control key
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Block non-numeric input

                // Show alert message
                MessageBox.Show("Only digits are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void txtMrpPerPc_KeyPress(object sender, KeyPressEventArgs e)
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

        private void LoadBulkPacketDetails(string BulkID)
        {
            string query = "SELECT BULK_PACKET, BULK_ITEM, BULK_CATEGORY, BULK_SIZE, BULK_TAXPER, BULK_PCS, BULK_MRPPERPCS FROM GP_BULKPACKET WHERE BULKPKT_NO = @BULKPKT_NO";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BULKPKT_NO", BulkID);

                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        chkSelectAll.Checked = false;
                        lvwBulkPacket.Items.Clear(); // Clear old data
                        lvwBulkPacket.Columns.Clear();

                        // Add columns to ListView
                        lvwBulkPacket.Columns.Add("BULKPACKET ID", 150);
                        lvwBulkPacket.Columns.Add("ITEM NAME", 120);
                        lvwBulkPacket.Columns.Add("CATEGORY", 100);
                        lvwBulkPacket.Columns.Add("SIZE", 80);
                        lvwBulkPacket.Columns.Add("TAX PER", 60);
                        lvwBulkPacket.Columns.Add("PIECES", 80);
                        lvwBulkPacket.Columns.Add("MRP PER PCS", 120);

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["BULK_PACKET"].ToString()); // Barcode
                            item.SubItems.Add(reader["BULK_ITEM"].ToString()); // Item
                            item.SubItems.Add(reader["BULK_CATEGORY"].ToString()); // Category
                            item.SubItems.Add(reader["BULK_SIZE"].ToString()); // Size
                            item.SubItems.Add(reader["BULK_TAXPER"].ToString()); // Tax
                            item.SubItems.Add(reader["BULK_PCS"].ToString()); // Qty
                            item.SubItems.Add(reader["BULK_MRPPERPCS"].ToString()); // MRP

                            lvwBulkPacket.Items.Add(item);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void LoadPacketDetail(string BulkPacket)
        {
            if (string.IsNullOrEmpty(BulkPacket))
            {
                MessageBox.Show("Please enter a barcode!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT BULK_PACKET, BULK_DATE, BULK_ITEM, BULK_CATEGORY, BULK_SIZE, BULK_TAXPER, BULK_PCS, BULK_MRPPERPCS, BULKPKT_NO FROM GP_BULKPACKET WHERE BULK_PACKET = @Bulkpacket";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Bulkpacket", BulkPacket);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Check if barcode exists in database
                            {
                                ListViewItem item = new ListViewItem(reader["BULK_PACKET"].ToString());
                                item.SubItems.Add(reader["BULK_ITEM"].ToString());
                                item.SubItems.Add(reader["BULK_CATEGORY"].ToString());
                                item.SubItems.Add(reader["BULK_SIZE"].ToString());
                                item.SubItems.Add(reader["BULK_TAXPER"].ToString());
                                item.SubItems.Add(reader["BULK_PCS"].ToString());
                                item.SubItems.Add(reader["BULK_MRPPERPCS"].ToString());
                                item.SubItems.Add(reader["BULKPKT_NO"].ToString());
                                item.SubItems.Add(reader["BULK_DATE"].ToString());

                                lvwBulkPacket.Items.Add(item); // Add to ListView

                                // Update the Pack ID field with the retrieved Pack ID
                                txtPacket.Text = reader["BULKPKT_NO"].ToString();
                                dtpDate.Text = reader["BULK_DATE"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Barcode not found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenPacketIDForm()
        {
            ShowPacketID packetForm = new ShowPacketID();

            if (packetForm.ShowDialog() == DialogResult.OK) // Wait for user to select a Batch ID
            {
                txtPacket.Text = packetForm.SelectedBulkID; // Set selected Batch ID in main form
                LoadBulkPacketDetails(packetForm.SelectedBulkID); // Load barcodes
            }
        }

        private void txtPacket_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevent the beep sound
                OpenPacketIDForm();
                chkSelectAll.Checked = false;

                ResetForm();

                cmbItem.SelectedIndex = -1;
                cmbItem.Text = "-- SELECT ITEM --";

                cmbCategory.SelectedIndex = -1;
                cmbCategory.Text = "-- SELECT CATEGORY --";

                cmbSize.SelectedIndex = -1;
                cmbSize.Text = "-- SELECT SIZE --";

                cmbTaxPer.SelectedIndex = -1;
                cmbTaxPer.Text = "-- SELECT TAX(%) --";

                txtQty.Text = "";
                txtMrpPerPc.Text = "";
            }
        }

        private void txtBulkPacket_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txtBulkPacket.SelectionStart;
            txtBulkPacket.Text = txtBulkPacket.Text.ToUpper();
            txtBulkPacket.SelectionStart = selectionStart; // Preserve cursor position
        }

        private void txtBulkPacket_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) // Check if Enter key is pressed
            {
                txtBulkPacket.Text = txtBulkPacket.Text.ToUpper();
                e.Handled = true; // Prevent the beep sound
                LoadPacketDetail(txtBulkPacket.Text.Trim()); // Call function to load barcode details
                txtBulkPacket.SelectAll();
            }
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem li in lvwBulkPacket.Items)
            {
                li.Checked = chkSelectAll.Checked;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;

            string bulkpacket = txtBulkPacket.Text.Trim(); // Assuming txtBarcode is the textbox for entering barcode

            // Check if barcode is entered
            if (string.IsNullOrEmpty(bulkpacket))
            {
                MessageBox.Show("Please enter a valid bulkpacket.");
                return;
            }

            // Call the method to check barcode status
            CheckBulkPacketStatus(bulkpacket);

            SetFieldsEditable(true);


        }

        private string GetBulkStatus(string bulkpacket)
        {
            // Implement your database query or data table lookup here
            // Example of using SQL query
            string query = "SELECT BULK_STATUS FROM GP_BULKPACKET WHERE BULK_PACKET = @bulkpacket";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@bulkpacket", bulkpacket);

                var result = command.ExecuteScalar(); // Assuming bar_status is a string field
                return result != null ? result.ToString() : string.Empty;
            }
        }

        private void CheckBulkPacketStatus(string bulkpacket)
        {
            // Assuming you have a method to get data from a database or data table
            string bulkStatus = GetBulkStatus(bulkpacket);

            if (bulkStatus == "SALE")
            {
                // Show alert if status is "sale"
                MessageBox.Show("This bulkpacket is already sale. Cannot edit.", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //return;
                txtBulkPacket.Clear();
                txtPacket.Clear();
                lvwBulkPacket.Items.Clear();
                Resetfields();
                txtBulkPacket.Text = "SEARCH BULKPACKET";
                txtBulkPacket.ForeColor = Color.Gray;
                dtpDate.Value = System.DateTime.Today;
            }
        }

        private void SetFieldsEditable(bool isEditable)
        {
            // These fields should remain non-editable even when editing
            cmbCategory.Enabled = true;
            cmbItem.Enabled = true;
            cmbSize.Enabled = true;
            cmbTaxPer.Enabled = true;

            // These fields will be editable when clicking "Edit"
            txtQty.Enabled = true;
            txtMrpPerPc.Enabled = true;
        }

        private List<BarcodePrintService.BarcodeLabel> GetSelectedBarcodes()
        {
            List<BarcodePrintService.BarcodeLabel> list = new List<BarcodePrintService.BarcodeLabel>();

            foreach (ListViewItem item in lvwBulkPacket.Items)
            {
                if (item.Checked)
                {
                    list.Add(new BarcodePrintService.BarcodeLabel
                    {
                        Barcode = item.SubItems[0].Text,
                        ItemName = item.SubItems[1].Text,
                        Size = item.SubItems[3].Text,
                        Mrp = item.SubItems[6].Text,
                        MrpLabel = "MRP Per Pcs",
                        Qty = item.SubItems[5].Text
                    });
                }
            }

            return list;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            List<BarcodePrintService.BarcodeLabel> barcodesToPrint = GetSelectedBarcodes();

            BarcodePrintService.PrintLabels(barcodesToPrint, this);
        }

        private void txtMrpPerPc_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (!string.IsNullOrWhiteSpace(txtMrpPerPc.Text))
            {
                if (decimal.TryParse(txtMrpPerPc.Text, out value))
                {
                    txtMrpPerPc.Text = value.ToString("0.00"); // Always format to 2 decimals
                }
                else
                {
                    MessageBox.Show("Invalid number format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMrpPerPc.Clear();
                }
            }
        }

        private void txtBulkPacket_Enter(object sender, EventArgs e)
        {
            if (txtBulkPacket.Text == "SEARCH BULKPACKET")
            {
                txtBulkPacket.Text = "";
                txtBulkPacket.ForeColor = Color.Black;
            }
        }

        private void txtBulkPacket_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBulkPacket.Text))
            {
                txtBulkPacket.Text = "SEARCH BULKPACKET";
                txtBulkPacket.ForeColor = Color.Gray;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewReset();
            FieldEnable();
            btnEdit.Enabled = false;
            cmbItem.Focus();
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { cmbItem, cmbCategory, cmbSize, cmbTaxPer, txtBulkPacket, txtQty, txtMrpPerPc, txtPacket, btnAdd, btnReset, btnSave }, true);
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
    }
}
