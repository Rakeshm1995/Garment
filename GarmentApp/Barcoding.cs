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

//namespace GarmentApp
namespace GarmentApp.Barcoding   // ✅ IMPORTANT
{
    public partial class Barcoding : Form
    {
        string itemName, size, barcodeText;

        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        public Barcoding()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Barcoding_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            txtItem.Focus();

            //ListView columns
            lvwBarcode.View = View.Details;
            lvwBarcode.FullRowSelect = true;
            lvwBarcode.GridLines = true;

            //Add Columns
            lvwBarcode.Columns.Add("BARCODE", 150, HorizontalAlignment.Left);
            lvwBarcode.Columns.Add("ITEM NAME", 120, HorizontalAlignment.Left);
            lvwBarcode.Columns.Add("CATEGORY", 100, HorizontalAlignment.Left);
            lvwBarcode.Columns.Add("SIZE", 60, HorizontalAlignment.Left);
            lvwBarcode.Columns.Add("TAX PERCENT", 90, HorizontalAlignment.Right);
            lvwBarcode.Columns.Add("QTY", 80, HorizontalAlignment.Right);
            lvwBarcode.Columns.Add("MRP", 120, HorizontalAlignment.Right);

            txtBarcode.Text = "SEARCH BARCODE";
            txtBarcode.ForeColor = Color.Gray;

            ResetForm();
            btnEdit.Enabled = false;
        }

        private void Resetfields()
        {
            txtItem.Clear();
            txtCategory.Clear();
            txtSize.Clear();
            txtTaxPer.Clear();
            txtQty.Clear();
            txtMrp.Clear();
            txtItem.Focus();
            txtBarcode.Clear();
            //txtBatch.Clear();
        }

        private void ResetForm()
        {
            txtItem.Enabled = false;
            txtCategory.Enabled = false;
            txtSize.Enabled = false;
            txtTaxPer.Enabled = false;
            txtQty.Enabled = false;
            txtMrp.Enabled = false;
        }

        private void NewReset()
        {
            txtItem.Clear();
            txtCategory.Clear();
            txtSize.Clear();
            txtTaxPer.Clear();

            txtBarcode.Text = "SEARCH BARCODE";
            txtBarcode.ForeColor = Color.Gray;

            lvwBarcode.Items.Clear();
            txtQty.Text = "";
            txtMrp.Text = "";
            txtBatch.Text = "";
            chkSelectAll.Checked = false;
            dtpDate.Value = System.DateTime.Today;
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                using (ItemName frm = new ItemName())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        txtItem.Text = frm.SelectedItem;
                        txtCategory.Focus();
                    }
                }
            }
        }

        private void txtCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                using (CategoryName frm = new CategoryName())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        txtCategory.Text = frm.SelectedCategory;
                        txtSize.Focus();
                    }
                }
            }
        }

        private void txtSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                using (SizeName frm = new SizeName())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        txtSize.Text = frm.SelectedSize;
                        txtTaxPer.Focus();
                    }
                }
            }
        }

        private void txtTaxPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                using (TaxName frm = new TaxName())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        txtTaxPer.Text = frm.SelectedTaxPer;
                        txtQty.Focus();
                    }
                }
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
                txtMrp.Focus();
            }
        }

        private void txtMrp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMrp.Text == "" || txtMrp.Text == "0")
                {
                    MessageBox.Show("Please enter MRP/ MRP can't be zero", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMrp.Focus();
                    return;
                }
                btnAdd.Focus();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Resetfields();
            txtBatch.Clear();
            lvwBarcode.Items.Clear();
            txtBarcode.Text = "SEARCH BARCODE";
            txtBarcode.ForeColor = Color.Gray;
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            dtpDate.Value = System.DateTime.Today;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Check if all required fields are filled properly
            if (string.IsNullOrWhiteSpace(txtItem.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtSize.Text) ||
                string.IsNullOrWhiteSpace(txtTaxPer.Text) ||
                string.IsNullOrWhiteSpace(txtQty.Text) ||
                string.IsNullOrWhiteSpace(txtMrp.Text))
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
            if (lvwBarcode.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBarcode.SelectedItems[0]; // Get the selected row

                // Update the selected row with new values
                item.SubItems[1].Text = txtItem.Text;
                item.SubItems[2].Text = txtCategory.Text;
                item.SubItems[3].Text = txtSize.Text;
                item.SubItems[4].Text = txtTaxPer.Text;

                item.SubItems[5].Text = txtQty.Text;
                item.SubItems[6].Text = Convert.ToDecimal(txtMrp.Text).ToString("0.00");
            }
            else
            {
                // Add multiple rows based on quantity
                for (int i = 0; i < quantity; i++)
                {
                    ListViewItem item = new ListViewItem(""); // Empty for the checkbox column
                    item.Checked = false;

                    item.SubItems.Add(txtItem.Text);
                    item.SubItems.Add(txtCategory.Text);
                    item.SubItems.Add(txtSize.Text);
                    item.SubItems.Add(txtTaxPer.Text);
                    item.SubItems.Add("1"); // Each row is treated as 1 quantity
                    item.SubItems.Add(Convert.ToDecimal(txtMrp.Text).ToString("0.00"));

                    lvwBarcode.Items.Add(item);
                }
            }

            Resetfields();
            txtItem.Focus();
        }

        private void lvwBarcode_DoubleClick(object sender, EventArgs e)
        {
            if (lvwBarcode.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBarcode.SelectedItems[0]; // Get selected row

                if (!string.IsNullOrWhiteSpace(item.SubItems[0].Text)) // ✅ if first column has value
                {
                    // Populate form fields with the selected row data
                    txtItem.Text = item.SubItems[1].Text;
                    txtCategory.Text = item.SubItems[2].Text;
                    txtSize.Text = item.SubItems[3].Text;
                    txtTaxPer.Text = item.SubItems[4].Text;
                    txtQty.Text = item.SubItems[5].Text;
                    txtMrp.Text = item.SubItems[6].Text;

                    if (txtBarcode.Text != "SEARCH BARCODE")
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
                    txtItem.Text = item.SubItems[1].Text;
                    txtCategory.Text = item.SubItems[2].Text;
                    txtSize.Text = item.SubItems[3].Text;
                    txtTaxPer.Text = item.SubItems[4].Text;
                    txtQty.Text = item.SubItems[5].Text;
                    txtMrp.Text = item.SubItems[6].Text;
                }
            }
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem li in lvwBarcode.Items)
            {
                li.Checked = chkSelectAll.Checked;
            }
        }

        private string GenerateBatchId()
        {
            string datePart = DateTime.Now.ToString("yyMMdd"); // e.g., 250704
            string prefix = "B" + datePart;
            int nextBatchNumber = 1;

            string query = "SELECT MAX(BAR_BATCHID) FROM GP_BARCODE WHERE BAR_BATCHID LIKE @prefix + '%'";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != DBNull.Value && result != null)
                {
                    string lastBatchId = result.ToString();
                    string lastNumberStr = lastBatchId.Substring(prefix.Length); // get the NNN part

                    int lastNumber;
                    if (int.TryParse(lastNumberStr, out lastNumber))
                    {
                        nextBatchNumber = lastNumber + 1;
                    }
                }
            }

            return prefix + nextBatchNumber.ToString("D3"); // e.g., B250704001
        }

        private int GetNextBarcodeSerial(string category)
        {
            string prefix = category.Substring(0, 1).ToUpper() + DateTime.Now.ToString("MM"); // e.g., M07

            string query = "SELECT MAX(BAR_CODE) FROM GP_BARCODE WHERE BAR_CODE LIKE @prefix + '%'";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != DBNull.Value && result != null)
                {
                    string lastCode = result.ToString();
                    int lastSerial = int.Parse(lastCode.Substring(3)); // Skip prefix
                    return lastSerial + 1;
                }
            }

            return 1; // Start from 1
        }

        private string GenerateBarcode(string category, int serial)
        {
            string prefix = category.Substring(0, 1).ToUpper() + DateTime.Now.ToString("MM"); // e.g., M07
            return prefix + serial.ToString("D6"); // e.g., M07000001
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //// ✅ Check if ListView is empty
            //if (lvwBarcode.Items.Count == 0)
            //{
            //    MessageBox.Show("No data available to save. Please add item to list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return; // Exit the method
            //}

            //string batchId = GenerateBatchId();
            //txtBatch.Text = batchId;

            //// 2. Set common values
            //DateTime barDate = dtpDate.Value;
            //string status = "Available";

            //// 3. Loop through ListView and insert or update
            //foreach (ListViewItem item in lvwBarcode.Items)
            //{
            //    string existingBarcode = item.SubItems[0].Text.Trim();
            //    string itemName = item.SubItems[1].Text;
            //    string category = item.SubItems[2].Text;
            //    string size = item.SubItems[3].Text;
            //    decimal tax = Convert.ToDecimal(item.SubItems[4].Text);
            //    int qty = Convert.ToInt32(item.SubItems[5].Text);
            //    decimal mrp = Convert.ToDecimal(item.SubItems[6].Text);

            //    string barcode;

            //    using (SqlConnection con = new SqlConnection(connectionString))
            //    using (SqlCommand cmd = new SqlCommand())
            //    {
            //        cmd.Connection = con;
            //        cmd.CommandType = CommandType.StoredProcedure;

            //        // If barcode is empty, treat as new and insert
            //        if (string.IsNullOrEmpty(existingBarcode))
            //        {
            //            // Generate new barcode
            //            int serial = GetNextBarcodeSerial(category);
            //            barcode = GenerateBarcode(category, serial);

            //            item.SubItems[0].Text = barcode; // Update ListView

            //            cmd.CommandText = "sp_Insert_BARCODE";
            //        }
            //        else
            //        {
            //            // Existing barcode - update record
            //            barcode = existingBarcode;
            //            cmd.CommandText = "sp_Update_BARCODE"; // Ensure this SP exists in DB
            //        }

            //        // Common parameters for both insert and update
            //        cmd.Parameters.AddWithValue("@BAR_CODE", barcode);
            //        cmd.Parameters.AddWithValue("@BAR_DATE", barDate);
            //        cmd.Parameters.AddWithValue("@BAR_BATCHID", batchId);
            //        cmd.Parameters.AddWithValue("@BAR_ITEM", itemName);
            //        cmd.Parameters.AddWithValue("@BAR_CTG", category);
            //        cmd.Parameters.AddWithValue("@BAR_SIZE", size);
            //        cmd.Parameters.AddWithValue("@BAR_TAX", tax);
            //        cmd.Parameters.AddWithValue("@BAR_QTY", qty);
            //        cmd.Parameters.AddWithValue("@BAR_MRP", mrp);
            //        cmd.Parameters.AddWithValue("@BAR_STATUS", status);

            //        con.Open();
            //        cmd.ExecuteNonQuery();
            //        con.Close();
            //    }
            //}

            //MessageBox.Show("All items saved successfully with Batch ID: " + batchId, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (lvwBarcode.Items.Count == 0)
            {
                MessageBox.Show("No data available to save. Please add item to list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime barDate = dtpDate.Value;
            string status = "Available";
            string batchId = txtBatch.Text.Trim(); // Get existing Batch ID if any

            foreach (ListViewItem item in lvwBarcode.Items)
            {
                string existingBarcode = item.SubItems[0].Text.Trim();
                string itemName = item.SubItems[1].Text;
                string category = item.SubItems[2].Text;
                string size = item.SubItems[3].Text;
                decimal tax = Convert.ToDecimal(item.SubItems[4].Text);
                int qty = Convert.ToInt32(item.SubItems[5].Text);
                decimal mrp = Convert.ToDecimal(item.SubItems[6].Text);

                string barcode;

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (string.IsNullOrEmpty(existingBarcode))
                    {
                        // INSERT MODE
                        int serial = GetNextBarcodeSerial(category);
                        barcode = GenerateBarcode(category, serial);
                        item.SubItems[0].Text = barcode;

                        // Generate new batch ID only once
                        if (string.IsNullOrEmpty(batchId))
                        {
                            batchId = GenerateBatchId();
                            txtBatch.Text = batchId; // Show generated Batch ID in form
                        }

                        cmd.CommandText = "sp_Insert_BARCODE";
                    }
                    else
                    {
                        // UPDATE MODE
                        barcode = existingBarcode;
                        batchId = txtBatch.Text;
                        cmd.CommandText = "sp_Update_BARCODE";
                    }

                    // Common parameters
                    cmd.Parameters.AddWithValue("@BAR_CODE", barcode);
                    cmd.Parameters.AddWithValue("@BAR_DATE", barDate);
                    cmd.Parameters.AddWithValue("@BAR_BATCHID", batchId);
                    cmd.Parameters.AddWithValue("@BAR_ITEM", itemName);
                    cmd.Parameters.AddWithValue("@BAR_CTG", category);
                    cmd.Parameters.AddWithValue("@BAR_SIZE", size);
                    cmd.Parameters.AddWithValue("@BAR_TAX", tax);
                    cmd.Parameters.AddWithValue("@BAR_QTY", qty);
                    cmd.Parameters.AddWithValue("@BAR_MRP", mrp);
                    cmd.Parameters.AddWithValue("@BAR_STATUS", status);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            MessageBox.Show("All items saved successfully.\nBatch ID: " + batchId, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void txtBatch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevent the beep sound
                OpenBatchIDForm();
                chkSelectAll.Checked = false;
                ResetForm();

                txtItem.Clear();
                txtCategory.Clear();
                txtSize.Clear();
                txtTaxPer.Clear();

                txtQty.Text = "";
                txtMrp.Text = "";
            }
        }

        private void OpenBatchIDForm()
        {
            ShowBatchID batchIdForm = new ShowBatchID();

            if (batchIdForm.ShowDialog() == DialogResult.OK) // Wait for user to select a Batch ID
            {
                txtBatch.Text = batchIdForm.SelectedBatchID; // Set selected Batch ID in main form
                LoadBarcodeDetails(batchIdForm.SelectedBatchID); // Load barcodes
            }
        }

        private void LoadBarcodeDetail(string barcode)
        {
            if (string.IsNullOrEmpty(barcode))
            {
                MessageBox.Show("Please enter a barcode!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT BAR_CODE, BAR_DATE, BAR_ITEM, BAR_CTG, BAR_SIZE, BAR_TAX, BAR_QTY, BAR_MRP, BAR_BATCHID FROM GP_BARCODE WHERE BAR_CODE = @Barcode";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", barcode);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Check if barcode exists in database
                            {
                                ListViewItem item = new ListViewItem(reader["BAR_CODE"].ToString());
                                item.SubItems.Add(reader["BAR_ITEM"].ToString());
                                item.SubItems.Add(reader["BAR_CTG"].ToString());
                                item.SubItems.Add(reader["BAR_SIZE"].ToString());
                                item.SubItems.Add(reader["BAR_TAX"].ToString());
                                item.SubItems.Add(reader["BAR_QTY"].ToString());
                                item.SubItems.Add(reader["BAR_MRP"].ToString());
                                item.SubItems.Add(reader["BAR_BATCHID"].ToString());
                                item.SubItems.Add(reader["BAR_DATE"].ToString());

                                lvwBarcode.Items.Add(item); // Add to ListView

                                // Update the Pack ID field with the retrieved Pack ID
                                txtBatch.Text = reader["BAR_BATCHID"].ToString();
                                dtpDate.Text = reader["BAR_DATE"].ToString();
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

        private void LoadBarcodeDetails(string batchID)
        {
            string query = "SELECT BAR_DATE, BAR_CODE, BAR_ITEM, BAR_CTG, BAR_SIZE, BAR_TAX, BAR_QTY, BAR_MRP FROM GP_BARCODE WHERE BAR_BATCHID = @BAR_BATCHID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BAR_BATCHID", batchID);

                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        chkSelectAll.Checked = false;
                        lvwBarcode.Items.Clear(); // Clear old data
                        lvwBarcode.Columns.Clear();

                        // Add columns to ListView
                        lvwBarcode.Columns.Add("BARCODE", 150);
                        lvwBarcode.Columns.Add("ITEM NAME", 120);
                        lvwBarcode.Columns.Add("CATEGORY", 100);
                        lvwBarcode.Columns.Add("SIZE", 60);
                        lvwBarcode.Columns.Add("TAX", 60);
                        lvwBarcode.Columns.Add("QTY", 80);
                        lvwBarcode.Columns.Add("MRP", 120);

                        //while (reader.Read())
                        //{
                        //    ListViewItem item = new ListViewItem(reader["BAR_CODE"].ToString()); // Barcode
                        //    item.SubItems.Add(reader["BAR_ITEM"].ToString()); // Item
                        //    item.SubItems.Add(reader["BAR_CTG"].ToString()); // Category
                        //    item.SubItems.Add(reader["BAR_SIZE"].ToString()); // Size
                        //    item.SubItems.Add(reader["BAR_TAX"].ToString()); // Tax
                        //    item.SubItems.Add(reader["BAR_QTY"].ToString()); // Qty
                        //    item.SubItems.Add(reader["BAR_MRP"].ToString()); // MRP

                        //    lvwBarcode.Items.Add(item);
                        //}
                        bool isDateSet = false;

                        while (reader.Read())
                        {
                            if (!isDateSet && !reader.IsDBNull(reader.GetOrdinal("BAR_DATE")))
                            {
                                dtpDate.Value = Convert.ToDateTime(reader["BAR_DATE"]);
                                isDateSet = true;
                            }

                            ListViewItem item = new ListViewItem(reader["BAR_CODE"].ToString());
                            item.SubItems.Add(reader["BAR_ITEM"].ToString());
                            item.SubItems.Add(reader["BAR_CTG"].ToString());
                            item.SubItems.Add(reader["BAR_SIZE"].ToString());
                            item.SubItems.Add(reader["BAR_TAX"].ToString());
                            item.SubItems.Add(reader["BAR_QTY"].ToString());
                            item.SubItems.Add(reader["BAR_MRP"].ToString());

                            lvwBarcode.Items.Add(item);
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

        private string GetBarStatus(string barcode)
        {
            // Implement your database query or data table lookup here
            // Example of using SQL query
            string query = "SELECT BAR_STATUS FROM GP_BARCODE WHERE BAR_CODE = @barcode";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@barcode", barcode);

                var result = command.ExecuteScalar(); // Assuming bar_status is a string field
                return result != null ? result.ToString() : string.Empty;
            }
        }

        private void CheckBarcodeStatus(string barcode)
        {
            // Assuming you have a method to get data from a database or data table
            string barStatus = GetBarStatus(barcode);

            if (barStatus == "SALE")
            {
                // Show alert if status is "sale"
                MessageBox.Show("This barcode is already sale. Cannot edit.", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //return;
                txtBarcode.Clear();
                lvwBarcode.Items.Clear();
                Resetfields();
                txtBarcode.Text = "SEARCH BARCODE";
                txtBarcode.ForeColor = Color.Gray;
                txtBatch.Clear();
                dtpDate.Value = System.DateTime.Today;
            }
            //else
            //{
            //    // Proceed with your edit logic
            //    ExecuteEdit(barcode);
            //}
        }

        private void SetFieldsEditable(bool isEditable)
        {
            // These fields should remain non-editable even when editing
            txtCategory.Enabled = true;
            txtItem.Enabled = true;
            txtSize.Enabled = true;
            txtTaxPer.Enabled = true;

            // These fields will be editable when clicking "Edit"
            txtQty.Enabled = true;
            txtMrp.Enabled = true;
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) // Check if Enter key is pressed
            {
                txtBarcode.Text = txtBarcode.Text.ToUpper();
                e.Handled = true; // Prevent the beep sound
                LoadBarcodeDetail(txtBarcode.Text.Trim()); // Call function to load barcode details
                txtBarcode.SelectAll();
            }
        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txtBarcode.SelectionStart;
            txtBarcode.Text = txtBarcode.Text.ToUpper();
            txtBarcode.SelectionStart = selectionStart; // Preserve cursor position
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;

            string barcode = txtBarcode.Text.Trim(); // Assuming txtBarcode is the textbox for entering barcode

            // Check if barcode is entered
            if (string.IsNullOrEmpty(barcode))
            {
                MessageBox.Show("Please enter a valid barcode.");
                return;
            }

            // Call the method to check barcode status
            CheckBarcodeStatus(barcode);

            SetFieldsEditable(true);
        }

        private void txtMrp_KeyPress(object sender, KeyPressEventArgs e)
        {
            //TextBox txt = sender as TextBox;

            //// Allow control keys like Backspace, Delete, etc.
            //if (char.IsControl(e.KeyChar))
            //{
            //    return;
            //}

            //// Allow only digits and one dot
            //if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            //{
            //    e.Handled = true; // Block other characters
            //    MessageBox.Show("Only digits and a single dot (.) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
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

        private List<BarcodePrintService.BarcodeLabel> GetSelectedBarcodes()
        {
            List<BarcodePrintService.BarcodeLabel> list = new List<BarcodePrintService.BarcodeLabel>();

            foreach (ListViewItem item in lvwBarcode.Items)
            {
                if (item.Checked)
                {
                    list.Add(new BarcodePrintService.BarcodeLabel
                    {
                        Barcode = item.SubItems[0].Text,
                        ItemName = item.SubItems[1].Text,
                        Size = item.SubItems[3].Text,
                        Mrp = item.SubItems[6].Text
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

        private void txtMrp_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (!string.IsNullOrWhiteSpace(txtMrp.Text))           
            {
                if (decimal.TryParse(txtMrp.Text, out value))
                {
                    txtMrp.Text = value.ToString("0.00"); // Always format to 2 decimals
                }
                else
                {
                    MessageBox.Show("Invalid number format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMrp.Clear();
                }
            }
        }

        private void txtBarcode_Enter(object sender, EventArgs e)
        {
            if (txtBarcode.Text == "SEARCH BARCODE")
            {
                txtBarcode.Text = "";
                txtBarcode.ForeColor = Color.Black;
            }
        }

        private void txtBarcode_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                txtBarcode.Text = "SEARCH BARCODE";
                txtBarcode.ForeColor = Color.Gray;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewReset();
            FieldEnable();
            btnEdit.Enabled = false;
            txtItem.Focus();
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] {txtItem, txtCategory, txtSize, txtTaxPer, txtMrp, txtQty, txtBatch, txtBarcode, btnAdd, btnReset, btnSave  }, true);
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

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
