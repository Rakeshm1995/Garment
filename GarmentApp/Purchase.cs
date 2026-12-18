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
using System.Globalization;

namespace GarmentApp
{
    public partial class Purchase : Form
    {
        public Purchase()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        int financialYearId = GlobalSession.FinancialYearId;

        private void Purchase_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            cmbPartyName.Focus();
            LoadPartyName();
            LoadItemName();

            //ListView columns
            lvwPurDtls.View = View.Details;
            lvwPurDtls.FullRowSelect = true;
            lvwPurDtls.GridLines = true;

            //Add Columns
            lvwPurDtls.Columns.Add("SN", 40, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("ITEM NAME", 110, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("QTY", 50, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("RATE", 80, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("ITEM COST", 100, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("DISC(%)", 60, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("DISC AMT", 100, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("TAXABLE", 100, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("GST(%)", 50, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("GST AMT", 90, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("PUR AMT", 100, HorizontalAlignment.Right);

            cmbItem.Items.Insert(0, "-- SELECT ITEM --");
            cmbItem.SelectedIndex = 0;


            btnEdit.Enabled = false;
        }

        private void cmbPartyName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbPartyName.Text == "" || cmbPartyName.Text == "-- SELECT PARTY --")
                {
                    MessageBox.Show("Please select party name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbPartyName.Focus();
                    return;
                }
                txtPurVhr.Focus();
            }
        }

        private void txtPurVhr_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtPurVhr.Text == "")
                {
                    MessageBox.Show("Please enter party voucher number", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPurVhr.Focus();
                    return;
                }
                txtItem.Focus();
            }
        }

        private void cmbItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbItem.Text == "" || cmbItem.Text == "-- SELECT ITEM --")
                {
                    MessageBox.Show("Please select item name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbItem.Focus();
                    return;
                }
                txtQty.Focus();
            }
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtQty.Text == "")
                {
                    MessageBox.Show("Please enter quantity", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtQty.Focus();
                    return;
                }
                txtRate.Focus();
            }
        }

        private void txtRate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtRate.Text == "")
                {
                    MessageBox.Show("Please enter rate", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtRate.Focus();
                    return;
                }
                txtDiscPer.Focus();
            }
        }

        private void txtDiscPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDiscAmt.Focus();
            }
        }

        private void txtDiscAmt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGstPer.Focus();
            }
        }

        private void txtGstPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtGstPer.Text == "")
                {
                    MessageBox.Show("Please enter GST percent", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtGstPer.Focus();
                    return;
                }
                btnAdd.Focus();
            }
        }

        private void txtPurVhr_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            // Allow control characters like backspace
            if (char.IsControl(ch))
            {
                return;
            }

            // Allow letters, digits, comma, slash, and hyphen
            if (!char.IsLetterOrDigit(ch) && ch != '/' && ch != '-')
            {
                e.Handled = true; // Block the character
                MessageBox.Show("Only letters, digits, slash (/), and hyphen (-) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Allow control keys like Backspace, Delete, etc.
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow only digits and one dot
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block other characters
                MessageBox.Show("Only digits are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void txtRate_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtDiscPer_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtDiscAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Allow control keys like Backspace, Delete, etc.
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow only digits and one dot
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Block other characters
                MessageBox.Show("Only digits and a single dot (.) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Only allow one dot
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
                MessageBox.Show("Only one dot (.) is allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtGstPer_KeyPress(object sender, KeyPressEventArgs e)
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

        //private void CalculateAmount()
        //{
        //    decimal quantity, rate;

        //    if (decimal.TryParse(txtQty.Text, out quantity) &&
        //        decimal.TryParse(txtRate.Text, out rate))
        //    {
        //        decimal amount = quantity * rate;
        //        txtAmt.Text = amount.ToString("0.00");

        //        // ----- Discount Calculation -----
        //        decimal discountPercent = 0, discountAmount = 0;

        //        if (decimal.TryParse(txtDiscPer.Text, out discountPercent) && discountPercent >= 0)
        //        {
        //            discountAmount = amount * discountPercent / 100;
        //            txtDiscAmt.Text = discountAmount.ToString("0.00");
        //        }
        //        else if (decimal.TryParse(txtDiscAmt.Text, out discountAmount) && discountAmount > 0)
        //        {
        //            // Do nothing - user manually entered discount amount
        //        }
        //        else
        //        {
        //            discountAmount = 0;
        //            txtDiscAmt.Text = "0.00";
        //        }

        //        // ----- Taxable Amount -----
        //        decimal taxable = amount - discountAmount;
        //        txtTaxable.Text = taxable.ToString("0.00");

        //        // ----- GST Calculation -----
        //        decimal gstPercent = 0;
        //        decimal.TryParse(txtGstPer.Text, out gstPercent);
        //        decimal gstAmount = taxable * gstPercent / 100;
        //        txtGstAmt.Text = gstAmount.ToString("0.00");

        //        // ----- Purchase Amount -----
        //        decimal purAmt = taxable + gstAmount;
        //        txtPurAmt.Text = purAmt.ToString("0.00");
        //    }
        //    //else
        //    //{
        //    //    txtAmt.Text = txtDiscAmt.Text = txtTaxable.Text = txtGstAmt.Text = txtPurAmt.Text = "0.00";
        //    //}
        //}

        private void CalculateAmount()
        {
            decimal quantity = 0, rate = 0;

            // TryParse for quantity
            if (!decimal.TryParse(txtQty.Text, out quantity) || quantity < 0)
                quantity = 0;

            // TryParse for MRP
            if (!decimal.TryParse(txtRate.Text, out rate) || rate < 0)
                rate = 0;

            // ----- Item Cost -----
            decimal itemcost = quantity * rate;
            txtAmt.Text = itemcost.ToString("0.00");

            // ----- Discount Calculation -----
            decimal discountPercent = 0, discountAmount = 0;

            if (decimal.TryParse(txtDiscPer.Text, out discountPercent) && discountPercent >= 0)
            {
                discountAmount = itemcost * discountPercent / 100;
                txtDiscAmt.Text = discountAmount.ToString("0.00");
            }
            else if (decimal.TryParse(txtDiscAmt.Text, out discountAmount) && discountAmount > 0)
            {
                // Do nothing - user manually entered discount amount
            }
            else
            {
                discountAmount = 0;
                txtDiscAmt.Text = "0.00";
            }

            // ----- Taxable Amount -----
            decimal taxable = itemcost - discountAmount;
            txtTaxable.Text = taxable.ToString("0.00");

            // ----- GST Calculation -----
            decimal gstPercent = 0;
            decimal.TryParse(txtGstPer.Text, out gstPercent);
            decimal gstAmount = taxable * gstPercent / 100;
            txtGstAmt.Text = gstAmount.ToString("0.00");

            // ----- Purchase Amount -----
            decimal purAmt = taxable + gstAmount;
            txtPurAmt.Text = purAmt.ToString("0.00");
        }

        private void calculation3()
        {
            double totAmt = 0, totGst = 0, totQty = 0, totPurAmt = 0, totDisAmt = 0, totTaxable = 0 ;

            foreach (ListViewItem item in lvwPurDtls.Items)
            {
                totQty += Convert.ToDouble(item.SubItems[2].Text);
                totAmt += Convert.ToDouble(item.SubItems[4].Text);
                totDisAmt += Convert.ToDouble(item.SubItems[6].Text);
                totTaxable += Convert.ToDouble(item.SubItems[7].Text);
                totGst += Convert.ToDouble(item.SubItems[9].Text);
                totPurAmt += Convert.ToDouble(item.SubItems[10].Text);
            }

            txtTotQty.Text = totQty.ToString();
            txtTotAmt.Text = totAmt.ToString("F2");
            txtTotDiscAmt.Text = totDisAmt.ToString("F2");
            txtTotTaxable.Text = totTaxable.ToString("F2");
            txtTotGstAmt.Text = totGst.ToString("F2");
            txtTotPurAmt.Text = totPurAmt.ToString("F2");
        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void txtGstPer_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void txtDiscPer_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrWhiteSpace(txtDiscPer.Text) && txtDiscPer.Text != "0")
            //{
            //    txtDiscAmt.Enabled = false;
            //    txtDiscAmt.Text = "0.00"; // Clear if previously used
            //}
            //else
            //{
            //    txtDiscAmt.Enabled = true;
            //}

            CalculateAmount();
        }

        private void txtDiscAmt_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrWhiteSpace(txtDiscAmt.Text) && txtDiscAmt.Text != "0")
            //{
            //    txtDiscPer.Enabled = false;
            //    txtDiscPer.Text = "0.00"; // Clear if previously used
            //}
            //else
            //{
            //    txtDiscPer.Enabled = true;
            //}

            CalculateAmount();
        }

        private void txtDiscPer_Leave(object sender, EventArgs e)
        {
            decimal discount;

            if (string.IsNullOrWhiteSpace(txtDiscPer.Text))
            {
                // Default to 0.00 if empty
                txtDiscPer.Text = "0.00";
                return;
            }

            if (decimal.TryParse(txtDiscPer.Text, out discount))
            {
                if (discount < 0 || discount > 100)
                {
                    MessageBox.Show("Discount Percent must be between 0 and 100.",
                        "Invalid Discount Percent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiscPer.Text = "0.00";   // reset to 0.00 if invalid
                    txtDiscPer.Focus();
                }
                else
                {
                    // Format with 2 decimal places
                    txtDiscPer.Text = discount.ToString("0.00");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric discount.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscPer.Text = "0.00"; // reset if invalid
                txtDiscPer.Focus();
            }
        }

        private void txtDiscAmt_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (decimal.TryParse(txtDiscAmt.Text, out value))
            {
                txtDiscAmt.Text = value.ToString("0.00"); // Display with 3 decimal places
            }
        }

        private void LoadPartyName()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT PTY_NAME FROM GP_PARTY WHERE PTY_NAME IS NOT NULL AND PTY_NAME <> '' ORDER BY PTY_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbPartyName.Items.Clear(); // Clear existing Party name if any
                    cmbPartyName.Items.Add("-- SELECT PARTY --");
                    while (reader.Read())
                    {
                        string partyName = reader["PTY_NAME"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(partyName))
                        {
                            cmbPartyName.Items.Add(partyName);
                        }
                    }

                    if (cmbPartyName.Items.Count > 0)
                    {
                        cmbPartyName.SelectedIndex = 0; // Optionally select the first party
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
            }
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

        private void Resetfields()
        {
            cmbItem.SelectedIndex = 0;
            txtQty.Clear();
            txtRate.Clear();
            txtItem.Text = "";
            txtAmt.Text = "";         // Instead of 0.00
            txtDiscPer.Text = "";
            txtDiscAmt.Text = "";
            txtTaxable.Text = "";
            txtGstPer.Text = "";
            txtGstAmt.Text = "";
            txtPurAmt.Text = "";
            txtItem.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //if (cmbItem.SelectedIndex == -1 || cmbItem.Text == "-- SELECT ITEM --" ||
            if (string.IsNullOrWhiteSpace(txtItem.Text) ||
                string.IsNullOrWhiteSpace(txtQty.Text) ||
                string.IsNullOrWhiteSpace(txtRate.Text) ||
                string.IsNullOrWhiteSpace(txtAmt.Text) ||
                string.IsNullOrWhiteSpace(txtDiscPer.Text) ||
                string.IsNullOrWhiteSpace(txtDiscAmt.Text) ||
                string.IsNullOrWhiteSpace(txtTaxable.Text) ||
                string.IsNullOrWhiteSpace(txtGstPer.Text) ||
                string.IsNullOrWhiteSpace(txtGstAmt.Text) ||
                string.IsNullOrWhiteSpace(txtPurAmt.Text))
            {
                MessageBox.Show("Please fill in all required fields before adding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lvwPurDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwPurDtls.SelectedItems[0]; // Get the selected row

                // Update the selected row with new values
                //item.SubItems[1].Text = cmbItem.SelectedItem.ToString();
                item.SubItems[1].Text = txtItem.Text;
                item.SubItems[2].Text = txtQty.Text;
                item.SubItems[3].Text = txtRate.Text;
                item.SubItems[4].Text = txtAmt.Text;
                item.SubItems[5].Text = txtDiscPer.Text;

                item.SubItems[6].Text = txtDiscAmt.Text;
                item.SubItems[7].Text = txtTaxable.Text;
                item.SubItems[8].Text = txtGstPer.Text;
                item.SubItems[9].Text = txtGstAmt.Text;
                item.SubItems[10].Text = txtPurAmt.Text;
            }
            else
            {

                // Generate serial number based on ListView item count
                int serialNo = lvwPurDtls.Items.Count + 1;

                ListViewItem item = new ListViewItem(serialNo.ToString());//0  // Serial Number as the first column

                //item.SubItems.Add(cmbItem.SelectedItem.ToString());//1
                item.SubItems.Add(txtItem.Text);//1
                item.SubItems.Add(txtQty.Text);//2
                item.SubItems.Add(txtRate.Text);//3
                item.SubItems.Add(txtAmt.Text);//4
                item.SubItems.Add(txtDiscPer.Text);//5
                item.SubItems.Add(txtDiscAmt.Text);//6
                item.SubItems.Add(txtTaxable.Text);//7
                item.SubItems.Add(txtGstPer.Text);//8
                item.SubItems.Add(txtGstAmt.Text);//9
                item.SubItems.Add(txtPurAmt.Text);//10

                lvwPurDtls.Items.Add(item);
            }
            Resetfields();
            calculation3();
            cmbItem.Focus();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Resetfields();
        }

        private void lvwPurDtls_DoubleClick(object sender, EventArgs e)
        {
            if (lvwPurDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwPurDtls.SelectedItems[0]; // Get selected row

                // Populate form fields with the selected row data
                txtItem.Text = item.SubItems[1].Text;
                txtQty.Text = item.SubItems[2].Text;
                txtRate.Text = item.SubItems[3].Text;
                txtAmt.Text = item.SubItems[4].Text;
                txtDiscPer.Text = item.SubItems[5].Text;
                txtDiscAmt.Text = item.SubItems[6].Text;
                txtTaxable.Text = item.SubItems[7].Text;
                txtGstPer.Text = item.SubItems[8].Text;
                txtGstAmt.Text = item.SubItems[9].Text;
                txtPurAmt.Text = item.SubItems[10].Text;
            }
        }

        private string GenerateVoucherNumber()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string activeFyr = "";
            string prefix = "PUR/";
            int nextNumber = 1;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Step 1: Get active financial year
                string fyrQuery = "SELECT TOP 1 FYR_NAME FROM GP_FYR WHERE FYR_STATUS = 'Active'";
                using (SqlCommand cmdFyr = new SqlCommand(fyrQuery, conn))
                {
                    var result = cmdFyr.ExecuteScalar();
                    if (result != null)
                        activeFyr = result.ToString();
                    else
                        throw new Exception("No active financial year found.");
                }

                // Step 2: Prefix like PUR/25-26/
                prefix += activeFyr + "/";

                // Step 3: Get max number
                string maxQuery = @"
                    SELECT ISNULL(
                        MAX(CAST(SUBSTRING(PUR_VHR, LEN(@prefix) + 1, LEN(PUR_VHR)) AS INT)), 0
                    )
                    FROM GP_PURCHASE
                    WHERE PUR_VHR LIKE @prefix + '%'";

                using (SqlCommand cmdMax = new SqlCommand(maxQuery, conn))
                {
                    cmdMax.Parameters.AddWithValue("@prefix", prefix);
                    object result = cmdMax.ExecuteScalar();

                    int maxVhrNo;
                    if (result != null && int.TryParse(result.ToString(), out maxVhrNo))
                    {
                        nextNumber = maxVhrNo + 1;
                    }
                }
            }

            return prefix + nextNumber.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            if (cmbPartyName.Text == "" || cmbPartyName.Text == "-- SELECT PARTY --")
            {
                MessageBox.Show("Please select party name", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbPartyName.Focus();
                return;
            }

            if (txtPurVhr.Text == "")
            {
                MessageBox.Show("Please enter party voucher number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPurVhr.Focus();
                return;
            }

            if (lvwPurDtls.Items.Count == 0)
            {
                MessageBox.Show("No item data found in purchase details list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                
                conn.Open();

                //MessageBox.Show("FY ID: " + GlobalSession.FinancialYearId);

                //        SqlCommand checkFyCmd = new SqlCommand(@"
                //SELECT COUNT(*) 
                //FROM GP_FYR 
                //WHERE @SaleDate BETWEEN FYR_START AND FYR_END 
                //  AND FYR_STATUS = 'active'", conn);

                //        checkFyCmd.Parameters.AddWithValue("@SaleDate", dtpDate.Value);
                SqlCommand checkFyCmd = new SqlCommand(@"
SELECT COUNT(*) 
FROM GP_FYR 
WHERE FYR_ID = @FinancialYearId AND FYR_STATUS = 'Active'", conn);

                checkFyCmd.Parameters.AddWithValue("@FinancialYearId", financialYearId);

                int count = (int)checkFyCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("The selected sale date does not fall within the active financial year.\nPlease check the date or update the financial year settings.",
                                    "Date Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Prevent saving
                }

                // Check if it's Edit (existing voucher number) or New Save
                string voucherNumber = txtVhr.Text.Trim();
                int purId = 0;

                // Check if the voucher already exists
                SqlCommand checkCmd = new SqlCommand("SELECT PUR_ID FROM GP_PURCHASE WHERE PUR_VHR = @PUR_VHR", conn);
                checkCmd.Parameters.AddWithValue("@PUR_VHR", voucherNumber);
                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    // 🔁 Edit Logic
                    purId = Convert.ToInt32(result);

                    // Update GP_PURCHASE
                    SqlCommand updateCmd = new SqlCommand(@"
                UPDATE GP_PURCHASE
                SET PUR_DATE = @PUR_DATE,
                    PUR_PARTY = @PUR_PARTY,
                    PUR_PTYVHR = @PUR_PTYVHR,
                    PUR_TOTQTY = @PUR_TOTQTY,
                    PUR_TOTAMT = @PUR_TOTAMT,
                    PUR_TOTDISCOUNT = @PUR_TOTDISCOUNT,
                    PUR_TOTTAXABLE = @PUR_TOTTAXABLE,
                    PUR_TOTGST = @PUR_TOTGST,
                    PUR_TOTPURAMT = @PUR_TOTPURAMT,
                    PUR_NARRATION = @PUR_NARRATION
                WHERE PUR_ID = @PUR_ID", conn);

                    updateCmd.Parameters.AddWithValue("@PUR_DATE", dtpDate.Value);
                    updateCmd.Parameters.AddWithValue("@PUR_PARTY", cmbPartyName.Text);
                    updateCmd.Parameters.AddWithValue("@PUR_PTYVHR", txtPurVhr.Text);
                    updateCmd.Parameters.AddWithValue("@PUR_TOTQTY", Convert.ToInt32(txtTotQty.Text));
                    updateCmd.Parameters.AddWithValue("@PUR_TOTAMT", Convert.ToDecimal(txtTotAmt.Text));
                    updateCmd.Parameters.AddWithValue("@PUR_TOTDISCOUNT", Convert.ToDecimal(txtTotDiscAmt.Text));
                    updateCmd.Parameters.AddWithValue("@PUR_TOTTAXABLE", Convert.ToDecimal(txtTotTaxable.Text));
                    updateCmd.Parameters.AddWithValue("@PUR_TOTGST", Convert.ToDecimal(txtTotGstAmt.Text));
                    updateCmd.Parameters.AddWithValue("@PUR_TOTPURAMT", Convert.ToDecimal(txtTotPurAmt.Text));
                    updateCmd.Parameters.AddWithValue("@PUR_NARRATION", txtNarration.Text);
                    updateCmd.Parameters.AddWithValue("@FYR_ID", financialYearId);

                    updateCmd.Parameters.AddWithValue("@PUR_ID", purId);
                    updateCmd.ExecuteNonQuery();

                    // Delete old details
                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM GP_PURCHASEDETAILS WHERE PUR_ID = @PUR_ID", conn);
                    deleteCmd.Parameters.AddWithValue("@PUR_ID", purId);
                    deleteCmd.ExecuteNonQuery();
                }
                else
                {
                    // ➕ New Insert Logic
                    voucherNumber = GenerateVoucherNumber();

                    SqlCommand cmd = new SqlCommand("sp_Insert_Purchase", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PUR_VHR", voucherNumber);
                    cmd.Parameters.AddWithValue("@PUR_DATE", dtpDate.Value);
                    cmd.Parameters.AddWithValue("@PUR_PARTY", cmbPartyName.Text);
                    cmd.Parameters.AddWithValue("@PUR_PTYVHR", txtPurVhr.Text);
                    cmd.Parameters.AddWithValue("@PUR_TOTQTY", Convert.ToInt32(txtTotQty.Text));
                    cmd.Parameters.AddWithValue("@PUR_TOTAMT", Convert.ToDecimal(txtTotAmt.Text));
                    cmd.Parameters.AddWithValue("@PUR_TOTDISCOUNT", Convert.ToDecimal(txtTotDiscAmt.Text));
                    cmd.Parameters.AddWithValue("@PUR_TOTTAXABLE", Convert.ToDecimal(txtTotTaxable.Text));
                    cmd.Parameters.AddWithValue("@PUR_TOTGST", Convert.ToDecimal(txtTotGstAmt.Text));
                    cmd.Parameters.AddWithValue("@PUR_TOTPURAMT", Convert.ToDecimal(txtTotPurAmt.Text));
                    cmd.Parameters.AddWithValue("@PUR_NARRATION", txtNarration.Text);
                    cmd.Parameters.AddWithValue("@FYR_ID", financialYearId);

                    SqlParameter purIdParam = new SqlParameter("@NEW_PUR_ID", SqlDbType.Int);
                    purIdParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(purIdParam);

                    cmd.ExecuteNonQuery();
                    purId = Convert.ToInt32(purIdParam.Value);
                }

                // ✅ Insert purchase details
                foreach (ListViewItem item in lvwPurDtls.Items)
                {
                    SqlCommand detailCmd = new SqlCommand("sp_Insert_PurchaseDetails", conn);
                    detailCmd.CommandType = CommandType.StoredProcedure;

                    detailCmd.Parameters.AddWithValue("@PUR_ID", purId);
                    detailCmd.Parameters.AddWithValue("@PURD_ITEM", item.SubItems[1].Text);
                    detailCmd.Parameters.AddWithValue("@PURD_QTY", Convert.ToInt32(item.SubItems[2].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_RATE", Convert.ToDecimal(item.SubItems[3].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_AMOUNT", Convert.ToDecimal(item.SubItems[4].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_DISPER", Convert.ToDecimal(item.SubItems[5].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_DISAMT", Convert.ToDecimal(item.SubItems[6].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_TAXABLE", Convert.ToDecimal(item.SubItems[7].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_GSTPER", Convert.ToDecimal(item.SubItems[8].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_GSTAMT", Convert.ToDecimal(item.SubItems[9].Text));
                    detailCmd.Parameters.AddWithValue("@PURD_PURAMT", Convert.ToDecimal(item.SubItems[10].Text));

                    detailCmd.ExecuteNonQuery();
                }

                txtVhr.Text = voucherNumber;

                MessageBox.Show("Purchase " + (result != null ? "Updated" : "Saved") + " with Voucher No: " + voucherNumber,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnNew.Enabled = true;
                btnSave.Enabled = false;
                btnEdit.Enabled = true;
                Fielddisable();
            }
        }

        private void lvwPurDtls_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if the Delete key is pressed
            if (e.KeyCode == Keys.Delete)
            {
                // Check if an item is selected
                if (lvwPurDtls.SelectedItems.Count > 0)
                {
                    // Confirm deletion with the user
                    DialogResult result = MessageBox.Show("Are you sure you want to delete the selected row?",
                                                          "Confirm Deletion",
                                                          MessageBoxButtons.YesNo,
                                                          MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        // Remove the selected item(s)
                        foreach (ListViewItem item in lvwPurDtls.SelectedItems)
                        {
                            lvwPurDtls.Items.Remove(item);
                        }

                        // Refresh totals after deletion
                        calculation3();
                    }
                }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            PurchasePopUp purForm = new PurchasePopUp();
            if (purForm.ShowDialog() == DialogResult.OK)
            {
                LoadPurchaseDetails(purForm.SelectedPurVhr);
                btnPrint.Enabled = true;
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
                btnNew.Enabled = true;
                Fielddisable();
            }
        }

        private void LoadPurchaseDetails(string PurchaseVhr)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            //string headerQuery = "SELECT * FROM GP_PURCHASE WHERE PUR_VHR = @vhrno";
            string headerQuery = @"SELECT * FROM GP_PURCHASE WHERE PUR_VHR = @vhrno AND FYR_ID = @FYR_ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(headerQuery, conn))
            {
                cmd.Parameters.AddWithValue("@vhrno", PurchaseVhr);
                cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                int purId = 0;

                if (reader.Read())
                {
                    cmbPartyName.Text = reader["PUR_PARTY"].ToString();
                    txtPurVhr.Text = reader["PUR_PTYVHR"].ToString();
                    txtVhr.Text = reader["PUR_VHR"].ToString();
                    dtpDate.Value = Convert.ToDateTime(reader["PUR_DATE"]);
                    txtTotQty.Text = reader["PUR_TOTQTY"].ToString();
                    txtTotAmt.Text = reader["PUR_TOTAMT"].ToString();
                    txtTotDiscAmt.Text = reader["PUR_TOTDISCOUNT"].ToString();
                    txtTotTaxable.Text = reader["PUR_TOTTAXABLE"].ToString();
                    txtTotGstAmt.Text = reader["PUR_TOTGST"].ToString();
                    txtTotPurAmt.Text = reader["PUR_TOTPURAMT"].ToString();
                    txtNarration.Text = reader["PUR_NARRATION"].ToString();

                    purId = Convert.ToInt32(reader["PUR_ID"]);
                }
                else
                {
                    MessageBox.Show("Purchase record not found.");
                    return;
                }

                reader.Close();

                // Fetch item details now
                string detailQuery = "SELECT * FROM GP_PURCHASEDETAILS WHERE PUR_ID = @purid";
                SqlCommand cmdDetails = new SqlCommand(detailQuery, conn);
                cmdDetails.Parameters.AddWithValue("@purid", purId);

                SqlDataAdapter da = new SqlDataAdapter(cmdDetails);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lvwPurDtls.Items.Clear(); // Clear existing items

                int sn = 1; // Initialize serial number

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(sn.ToString()); // Add S/N as the first column
                    item.SubItems.Add(row["PURD_ITEM"].ToString());
                    item.SubItems.Add(row["PURD_QTY"].ToString());
                    item.SubItems.Add(row["PURD_RATE"].ToString());
                    item.SubItems.Add(row["PURD_AMOUNT"].ToString());
                    item.SubItems.Add(row["PURD_DISPER"].ToString());
                    item.SubItems.Add(row["PURD_DISAMT"].ToString());
                    item.SubItems.Add(row["PURD_TAXABLE"].ToString());
                    item.SubItems.Add(row["PURD_GSTPER"].ToString());
                    item.SubItems.Add(row["PURD_GSTAMT"].ToString());
                    item.SubItems.Add(row["PURD_PURAMT"].ToString());
                   
                    lvwPurDtls.Items.Add(item);
                    sn++; // Increment serial number
                }
            }
        }

        private void Fielddisable()
        {
            Common.EnableControl(new Control[] { cmbPartyName, txtPurVhr, cmbItem, txtItem, txtQty, txtRate, txtAmt, txtDiscPer, txtDiscAmt, txtGstPer, txtGstAmt, txtPurAmt,
            txtTaxable, txtNarration, lvwPurDtls, btnAdd, btnReset, btnSave }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] {cmbPartyName, txtPurVhr, txtItem, cmbItem, txtQty, txtRate, txtAmt, txtDiscPer, txtDiscAmt, txtGstPer, txtGstAmt, txtPurAmt,
            txtTaxable, txtNarration, lvwPurDtls, btnAdd, btnReset, btnSave  }, true);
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

        private void NewReset()
        {
            cmbPartyName.SelectedIndex = -1;
            cmbPartyName.Text = "-- SELECT PARTY --";
            txtPurVhr.Text = "";
            txtVhr.Text = "";
            dtpDate.Text = "";
            cmbItem.SelectedIndex = -1;
            cmbItem.Text = "-- SELECT ITEM --";
            lvwPurDtls.Items.Clear();
            txtQty.Text = "";
            txtRate.Text = "";
            txtAmt.Text = "";
            txtDiscPer.Text = "";
            txtDiscAmt.Text = "";
            txtTaxable.Text = "";
            txtGstPer.Text = "";
            txtGstAmt.Text = "";
            txtPurAmt.Text = "";
            txtTotAmt.Text = "";
            txtTotQty.Text = "";
            txtTotDiscAmt.Text = "";
            txtTotTaxable.Text = "";
            txtTotGstAmt.Text = "";
            txtTotPurAmt.Text = "";
            txtNarration.Text = "";
            txtItem.Text = "";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnNew.Enabled = true;
            FieldEnable();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewReset();
            FieldEnable();
            btnEdit.Enabled = false;
            cmbPartyName.Focus();
        }

        public class CompanyInfo
        {
            public string Name { get; set; }
            public string GST { get; set; }
            public string Mobile { get; set; }
            public string Pan { get; set; }
            public string Address { get; set; }
        }

        private CompanyInfo GetCompanyDetails()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            CompanyInfo info = new CompanyInfo();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 CMP_NAME, CMP_GSTNO, CMP_PANNO, CMP_MOB, CMP_ADDRESS FROM GP_COMPANY";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    info.Name = dr["CMP_NAME"].ToString();
                    info.GST = dr["CMP_GSTNO"].ToString();
                    info.Mobile = dr["CMP_MOB"].ToString();
                    info.Pan = dr["CMP_PANNO"].ToString();
                    info.Address = dr["CMP_ADDRESS"].ToString();
                }
            }

            return info;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            CompanyInfo cmp = GetCompanyDetails();

            if (txtVhr.Text == "")
            {
                MessageBox.Show("Please select a voucher number for printing","warning",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cmp.Name))
            {
                MessageBox.Show("Company details not configured. Please update configuration module.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string filePath = Path.Combine(Path.GetTempPath(), "PurchaseInvoice.html");

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head>");
                    writer.WriteLine("<style>");
                    writer.WriteLine("body { font-family: Arial, sans-serif; font-size: 10px; width: 300px; margin: 0 auto; color: DarkBlue; }");
                    writer.WriteLine(".center { text-align: center; }");
                    writer.WriteLine("table { width: 100%; margin-top: 10px; font-size: 12px; }");
                    writer.WriteLine("td { padding: 2px 0; }");
                    writer.WriteLine(".totals td { padding: 4px 0; font-weight: bold; }");
                    writer.WriteLine("</style>");
                    writer.WriteLine("</head>");
                    writer.WriteLine("<body onload='window.print()'>");

                    // Header
                    writer.WriteLine("<div class='center'>");
                    writer.WriteLine("<h3 style='margin:2px;'>" + cmp.Name + "</h3>");
                    writer.WriteLine("<p style='margin:2px;'>" + cmp.Address + "<br/>GSTIN: " + cmp.GST + "<br/>MOB: " + cmp.Mobile + "</p>");
                    writer.WriteLine("<h4 style='margin:2px;'>Purchase Invoice</h4>");
                    writer.WriteLine("</div>");

                    writer.WriteLine("<table>");
                    writer.WriteLine("<tr><td><b>Party:</b> " + cmbPartyName.Text + "</td><td><b>Invoice:</b> " + txtVhr.Text + "</td></tr>");
                    writer.WriteLine("<tr><td><b>Pur Vhr:</b> " + txtPurVhr.Text + "</td><td><b>Date:</b> " + dtpDate.Text + "</td></tr>");
                    writer.WriteLine("</table>");

                    // Items
                    writer.WriteLine("<hr>");
                    writer.WriteLine("<table>");
                    writer.WriteLine("<tr><td><b>Sn</b></td><td><b>Item</b></td><td><b>Qty</b></td><td><b>Rate</b></td><td><b>Disc</b></td><td><b>Amt</b></td></tr>");

                    int sl = 1;
                    decimal totalAmount = 0;
                    foreach (ListViewItem row in lvwPurDtls.Items)
                    {
                        if (row == null) continue;

                        string item = row.SubItems.Count > 1 ? row.SubItems[1].Text : "";
                        string qty = row.SubItems.Count > 2 ? row.SubItems[2].Text : "0";
                        string rate = row.SubItems.Count > 4 ? row.SubItems[4].Text : "0";
                        string disc = row.SubItems.Count > 6 ? row.SubItems[6].Text : "0";
                        string amt = row.SubItems.Count > 7 ? row.SubItems[7].Text : "0";

                        decimal a;
                        decimal amtValue = decimal.TryParse(amt, out a) ? a : 0;
                        totalAmount += amtValue;

                        writer.WriteLine("<tr>");
                        writer.WriteLine("<td>" + sl++ + "</td>");
                        writer.WriteLine("<td>" + item + "</td>");
                        writer.WriteLine("<td>" + qty + "</td>");
                        writer.WriteLine("<td>" + rate + "</td>");
                        writer.WriteLine("<td>" + disc + "</td>");
                        //writer.WriteLine("<td style='text-align:right;'>" + amtValue.ToString("0.00") + "</td>");
                        writer.WriteLine("<td>" + amtValue.ToString("0.00") + "</td>");
                        writer.WriteLine("</tr>");
                    }
                    writer.WriteLine("</table>");
                    writer.WriteLine("<hr>");

                    // Summary
                    decimal quantity = Convert.ToDecimal(txtTotQty.Text);
                    decimal amount = Convert.ToDecimal(txtTotAmt.Text);
                    decimal discount = Convert.ToDecimal(txtTotDiscAmt.Text);
                    decimal taxable = Convert.ToDecimal(txtTotTaxable.Text);
                    decimal gst = Convert.ToDecimal(txtTotGstAmt.Text);
                    decimal puramount = Convert.ToDecimal(txtTotPurAmt.Text);

                    decimal cgst = gst / 2;
                    decimal sgst = gst / 2;

                    writer.WriteLine("<table class='totals'>");
                    writer.WriteLine("<tr><td>Quantity</td><td style='text-align:right;'>" + quantity.ToString("0.00") + "</td></tr>");
                    writer.WriteLine("<tr><td>ItemCost</td><td style='text-align:right;'>" + amount.ToString("0.00") + "</td></tr>");

                    writer.WriteLine("<tr><td>Discount</td><td style='text-align:right;'>" + discount.ToString("0.00") + "</td></tr>");

                    writer.WriteLine("<tr><td>Taxable</td><td style='text-align:right;'>" + taxable.ToString("0.00") + "</td></tr>");


                    writer.WriteLine("<tr><td>CGST</td><td style='text-align:right;'>" + cgst.ToString("0.00") + "</td></tr>");
                    writer.WriteLine("<tr><td>SGST</td><td style='text-align:right;'>" + sgst.ToString("0.00") + "</td></tr>");

                    writer.WriteLine("<tr><td><b>Purchase Amount</b></td><td style='text-align:right;'><b>₹" + puramount.ToString("0.00") + "</b></td></tr>");
                    writer.WriteLine("</table>");

                    // RUPEES IN WORDS
                    decimal payableDecimal = 0;
                    decimal.TryParse(txtTotPurAmt.Text, out payableDecimal);

                    long payable = (long)Math.Round(payableDecimal);

                    string words = NumberToWords(payable) + " Rupees ONLY";

                    writer.WriteLine("<hr>");
                    writer.WriteLine("<p style='font-size:11px; font-style:italic;'><b>Amount in Words:</b><br/>" + words + "</p>");

                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");

                }

                // Open the HTML file in Chrome for print preview
                Process.Start("chrome.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Print error: " + ex.Message);
            }
        }

        private string NumberToWords(long number)
        {
            if (number == 0)
                return "Zero";

            if (number < 0)
                return "Minus " + NumberToWords(Math.Abs(number));

            string words = "";

            if ((number / 10000000) > 0)
            {
                words += NumberToWords(number / 10000000) + " Crore ";
                number %= 10000000;
            }

            if ((number / 100000) > 0)
            {
                words += NumberToWords(number / 100000) + " Lakh ";
                number %= 100000;
            }

            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " Hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                if (words != "")
                    words += "and ";

                string[] unitsMap = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
            "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };

                string[] tensMap = { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += " " + unitsMap[number % 10];
                }
            }

            return words.Trim();
        }


        private void txtRate_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (!string.IsNullOrWhiteSpace(txtRate.Text))
            {
                if (decimal.TryParse(txtRate.Text, out value))
                {
                    txtRate.Text = value.ToString("0.00"); // Always format to 2 decimals
                }
                else
                {
                    MessageBox.Show("Invalid number format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtRate.Clear();
                }
            }
        }

        private void txtGstPer_Leave(object sender, EventArgs e)
        {
            decimal gstPer;
            if (!string.IsNullOrWhiteSpace(txtGstPer.Text))
            {
                if (decimal.TryParse(txtGstPer.Text, out gstPer))
                {
                    if (gstPer > 100)
                    {
                        MessageBox.Show("GST cannot exceeds 100.", "Invalid GST", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtGstPer.Focus();  // keep focus on discount textbox
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric GST Percent.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGstPer.Clear();
                    txtGstPer.Focus();
                }
            }
        }

        private void txtNarration_TextChanged(object sender, EventArgs e)
        {
            if (txtNarration.Text.Length > 200)
            {
                MessageBox.Show("Maximum 100 characters are allowed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Trim the text back to 200
                txtNarration.Text = txtNarration.Text.Substring(0, 200);

                // Move cursor to the end
                txtNarration.SelectionStart = txtNarration.Text.Length;
            }
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // prevent ding sound on Enter

                using (ItemName frm = new ItemName())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        // Fill textbox with selected medicine
                        txtItem.Text = frm.SelectedItem;

                        // Move focus to Batch No if medicine name is not empty
                        if (!string.IsNullOrWhiteSpace(txtItem.Text))
                        {
                            txtQty.Focus();
                        }
                    }
                }
            }
        }
    }
}
