using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Diagnostics;
using System.Globalization;

namespace GarmentApp
{
    public partial class BulkSale : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        public BulkSale()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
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
                txtName.Focus();
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtName.Text == "")
                {
                    MessageBox.Show("Please enter customer name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtName.Focus();
                    return;
                }
                txtAddress.Focus();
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
                txtBulkPacket.Focus();
            }
        }

        private void txtBulkPacket_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBulkPacket.Text == "")
                {
                    MessageBox.Show("Please enter or scan the bulkpacket", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBulkPacket.Focus();
                    return;
                }
                txtQty.Focus();
            }
        }

        private void txtDiscPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDiscAmt.Focus();
            }
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    if (txtQty.Text == "")
            //    {
            //        MessageBox.Show("Please enter Pieces or Quantity", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        txtQty.Focus();
            //        return;
            //    }
            //    txtDiscPer.Focus();
            //}
            if (e.KeyCode == Keys.Enter)
            {
                if (txtQty.Text == "")
                {
                    MessageBox.Show("Please enter Pieces or Quantity", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQty.Focus();
                    return;
                }
                int enteredQty;
                if (!int.TryParse(txtQty.Text.Trim(), out enteredQty))
                {
                    MessageBox.Show("Invalid quantity entered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtQty.Focus();
                    return;
                }

                string selectedPacket = txtBulkPacket.Text;
                int difference = GetBulkPacketDifference(selectedPacket);

                if (difference <= 0)
                {
                    MessageBox.Show("No remaining stock for this packet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (enteredQty > difference)
                {
                    MessageBox.Show(string.Format("Only {0} pcs available for this packet.", difference),
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //MessageBox.Show($"You entered {enteredQty}, but only {difference} pcs are available for this packet.", 
                    //"Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnAdd.Enabled = false;
                    txtQty.Focus();
                    return;
                }

                txtDiscPer.Focus();
            }

        }

        private int GetBulkPacketDifference(string packetNo)
        {
            int bulkPcs = 0;
            int soldQty = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // 1. Get total available quantity (BULK_PCS)
                string pcsQuery = "SELECT BULK_PCS FROM GP_BULKPACKET WHERE BULK_PACKET = @PacketNo";
                using (SqlCommand pcsCmd = new SqlCommand(pcsQuery, con))
                {
                    pcsCmd.Parameters.AddWithValue("@PacketNo", packetNo);
                    var result = pcsCmd.ExecuteScalar();
                    int pcs;
                    if (result != null && int.TryParse(result.ToString(), out pcs))
                    {
                        bulkPcs = pcs;
                    }
                }

                // 2. Get total sold quantity (SUM(BSLD_QTY))
                string soldQuery = "SELECT ISNULL(SUM(BSLD_QTY), 0) FROM GP_BULK_SALEDETAILS WHERE BSLD_BULKPACKET = @PacketNo";
                using (SqlCommand soldCmd = new SqlCommand(soldQuery, con))
                {
                    soldCmd.Parameters.AddWithValue("@PacketNo", packetNo);
                    var result = soldCmd.ExecuteScalar();
                    int qty;
                    if (result != null && int.TryParse(result.ToString(), out qty))
                    {
                        soldQty = qty;
                    }
                }
            }

            // Return the difference
            return bulkPcs - soldQty;
        }

        private void txtDiscAmt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdd.Focus();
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

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the key

                // Show alert message
                MessageBox.Show("Only numeric values (0-9) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtDiscPer_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtUPI_KeyPress(object sender, KeyPressEventArgs e)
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
        }

        private void txtCard_KeyPress(object sender, KeyPressEventArgs e)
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
        }

        private void txtUPI_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtTotPayable.Focus();
            }
        }

        private void txtCard_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtTotPayable.Focus();
            }
        }

        private void txtDiscPer_Leave(object sender, EventArgs e)
        {
            decimal discount;

            if (string.IsNullOrWhiteSpace(txtDiscPer.Text))
            {
                // If empty → default to 0.00
                txtDiscPer.Text = "0.00";
            }
            else if (decimal.TryParse(txtDiscPer.Text, out discount))
            {
                if (discount < 0 || discount > 100)
                {
                    MessageBox.Show("Discount must be between 0 and 100.", "Invalid Discount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiscPer.Text = "0.00";   // Reset to 0.00 if invalid
                    txtDiscPer.Focus();
                }
                else
                {
                    // Format always to 2 decimal places
                    txtDiscPer.Text = discount.ToString("0.00");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric discount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscPer.Text = "0.00";  // Reset invalid input to 0.00
                txtDiscPer.Focus();
            }
        }

        private void txtUPI_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (decimal.TryParse(txtUPI.Text, out value))
            {
                txtUPI.Text = value.ToString("0.00"); // Display with 3 decimal places
            }
        }

        private void txtCard_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (decimal.TryParse(txtCard.Text, out value))
            {
                txtCard.Text = value.ToString("0.00"); // Display with 3 decimal places
            }
        }

        private void txtBulkPacket_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txtBulkPacket.SelectionStart;
            txtBulkPacket.Text = txtBulkPacket.Text.ToUpper();
            txtBulkPacket.SelectionStart = selectionStart; // Preserve cursor position
        }

        private void txtBulkPacket_Leave(object sender, EventArgs e)
        {
            string barcode = txtBulkPacket.Text.Trim();

            if (string.IsNullOrEmpty(barcode)) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT  BULK_ITEM, BULK_CATEGORY, BULK_SIZE, BULK_TAXPER, BULK_MRPPERPCS " +
                               "FROM GP_BULKPACKET WHERE BULK_PACKET = @bulkpacket";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@bulkpacket", barcode);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtItemName.Text = reader["BULK_ITEM"].ToString();
                        txtCategory.Text = reader["BULK_CATEGORY"].ToString();
                        txtSize.Text = reader["BULK_SIZE"].ToString();
                        //txtQty.Text = reader["BAR_QTY"].ToString();
                        txtRate.Text = Convert.ToDecimal(reader["BULK_MRPPERPCS"]).ToString("0.00");
                        txtTaxPer.Text = Convert.ToDecimal(reader["BULK_TAXPER"]).ToString("0.00");

                        //CalculateAmounts(); // call method to calculate
                    }
                    else
                    {
                        MessageBox.Show("Barcode not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtBulkPacket.SelectAll();
                    }

                    con.Close();
                }
            }
        }

        //private void CalculateValues()
        //{
        //    try
        //    {
        //        // 1. Get values
        //        int qty = string.IsNullOrWhiteSpace(txtQty.Text) ? 0 : Convert.ToInt32(txtQty.Text);
        //        decimal rate = string.IsNullOrWhiteSpace(txtRate.Text) ? 0 : Convert.ToDecimal(txtRate.Text);
        //        decimal taxPer = string.IsNullOrWhiteSpace(txtTaxPer.Text) ? 0 : Convert.ToDecimal(txtTaxPer.Text);
        //        decimal discPer = string.IsNullOrWhiteSpace(txtDiscPer.Text) ? 0 : Convert.ToDecimal(txtDiscPer.Text);
        //        decimal discAmtInput = string.IsNullOrWhiteSpace(txtDiscAmt.Text) ? 0 : Convert.ToDecimal(txtDiscAmt.Text);

        //        // 2. Calculate amount
        //        decimal amount = qty * rate;
        //        txtAmt.Text = amount.ToString("0.00");

        //        decimal discAmt = 0;

        //        // 3. If discount % is given, calculate discount amount
        //        if (discPer >= 0)
        //        {
        //            discAmt = (amount * discPer) / 100;
        //            txtDiscAmt.Text = discAmt.ToString("0.00");
        //        }
        //        else if (discAmtInput > 0)
        //        {
        //            discAmt = discAmtInput;
        //        }
        //        else
        //        {
        //            txtDiscAmt.Text = "0.00";
        //        }

        //        // 4. Taxable = Amount - Discount
        //        decimal taxable = amount - discAmt;
        //        txtTaxable.Text = taxable.ToString("0.00");

        //        // 5. Tax Amount
        //        decimal taxAmt = (taxable * taxPer) / 100;
        //        txtTaxAmt.Text = taxAmt.ToString("0.00");

        //        // 6. Payable = Taxable + Tax
        //        decimal payable = taxable + taxAmt;

        //        txtPayable.Text = payable.ToString("0.00");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Calculation Error: " + ex.Message);
        //    }
        //}

        private void CalculateValues()
        {
            try
            {
                // Parse inputs safely
                int qty = string.IsNullOrWhiteSpace(txtQty.Text) ? 0 : Convert.ToInt32(txtQty.Text);
                decimal rate = string.IsNullOrWhiteSpace(txtRate.Text) ? 0 : Convert.ToDecimal(txtRate.Text);
                decimal taxPer = string.IsNullOrWhiteSpace(txtTaxPer.Text) ? 0 : Convert.ToDecimal(txtTaxPer.Text);
                decimal discPer = string.IsNullOrWhiteSpace(txtDiscPer.Text) ? 0 : Convert.ToDecimal(txtDiscPer.Text);
                decimal discAmtInput = string.IsNullOrWhiteSpace(txtDiscAmt.Text) ? 0 : Convert.ToDecimal(txtDiscAmt.Text);

                // 1. Calculate amount = qty * rate
                decimal amount = qty * rate;
                txtAmt.Text = amount.ToString("0.00");

                decimal discAmt = 0;

                // 2. Calculate discount amount from amount if disc% is given
                if (discPer > 0)
                {
                    discAmt = (amount * discPer) / 100;
                    txtDiscAmt.Text = discAmt.ToString("0.00");
                    txtDiscAmt.ReadOnly = true;
                }
                else
                {
                    // No discount
                    discAmt = 0;
                    txtDiscAmt.Text = "0.00";
                    txtDiscAmt.ReadOnly = false;
                }

                // 3. Calculate payable = amount - discount
                decimal payable = amount - discAmt;
                txtPayable.Text = payable.ToString("0.00");

                // 4. Reverse calculate taxable from payable
                decimal taxable = taxPer > 0 ? payable / (1 + (taxPer / 100)) : payable;
                txtTaxable.Text = taxable.ToString("0.00");

                // 5. Tax = Payable - Taxable
                decimal taxAmt = payable - taxable;
                txtTaxAmt.Text = taxAmt.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Calculation Error: " + ex.Message);
            }
        }

        private void Resetfields()
        {
            txtQty.Clear();
            txtRate.Clear();
            txtAmt.Text = "";         // Instead of 0.00
            txtDiscPer.Text = "";
            txtDiscAmt.Text = "";
            txtBulkPacket.Text = "";
            txtItemName.Text = "";
            txtCategory.Text = "";
            txtSize.Text = "";
            txtTaxable.Text = "";
            txtTaxPer.Text = "";
            txtTaxAmt.Text = "";
            txtPayable.Text = "";
        }

        private void NewReset()
        {
            txtMob.Text = "";
            txtName.Text = "";
            txtAddress.Text = "";
            txtVhr.Text = "";
            dtpDate.Text = "";
            lvwBarcode.Items.Clear();
            txtQty.Text = "";
            txtRate.Text = "";
            txtAmt.Text = "";
            txtDiscPer.Text = "";
            txtDiscAmt.Text = "";
            txtTaxable.Text = "";
            txtTotAmt.Text = "";
            txtBulkPacket.Text = "";
            txtItemName.Text = "";
            txtCategory.Text = "";
            txtSize.Text = "";
            txtTaxPer.Text = "";
            txtTaxAmt.Text = "";
            txtPayable.Text = "";
            txtCash.Text = "";
            txtCard.Text = "";
            txtUPI.Text = "";
            cmbCard.SelectedIndex = -1;
            cmbUPI.SelectedIndex = -1;
            chkCard.Checked = false;
            chkUPI.Checked = false;
            txtTotDiscount.Text = "";
            //txtTotNetAmt.Text = "";
            txtTotTax.Text = "";
            txtTotTaxable.Text = "";
            txtTotPayable.Text = "";
            txtCash.Clear();
        }

        private void CalculateTotals()
        {
            decimal totalAmount = 0;
            decimal totalTaxAmt = 0;
            decimal totalDiscAmt = 0;
            decimal totalTaxable = 0;
            decimal totalPayable = 0;

            decimal amt = 0, taxAmt = 0, discAmt = 0, taxable = 0, payable = 0;

            foreach (ListViewItem item in lvwBarcode.Items) // Replace listView1 with your actual ListView name
            {
                decimal.TryParse(item.SubItems[7].Text, out amt);       // AMOUNT
                decimal.TryParse(item.SubItems[9].Text, out discAmt);   // DISC AMOUNT
                decimal.TryParse(item.SubItems[10].Text, out taxable);   // TAXABLE
                decimal.TryParse(item.SubItems[12].Text, out taxAmt);   // TAX AMOUNT
                decimal.TryParse(item.SubItems[13].Text, out payable);  // PAYABLE

                totalAmount += amt;
                totalTaxAmt += taxAmt;
                totalDiscAmt += discAmt;
                totalTaxable += taxable;
                totalPayable += payable;
            }

            // Now assign to the corresponding textbox controls
            txtTotAmt.Text = totalAmount.ToString("0.00");
            txtTotDiscount.Text = totalDiscAmt.ToString("0.00");
            txtTotTaxable.Text = totalTaxable.ToString("0.00");
            txtTotTax.Text = totalTaxAmt.ToString("0.00");
            txtTotPayable.Text = totalPayable.ToString("0.00");

            //txtTotNetAmt.Enabled = true;
            //txtTotNetAmt.ReadOnly = false;
            //txtTotNetAmt.Text = totalPayable.ToString("0.00");
            //txtTotNetAmt.ForeColor = Color.Red;
            //txtTotNetAmt.BackColor = Color.White;

            txtCash.Text = totalPayable.ToString("0.00");

        }

        private void UpdateCashAmount()
        {
            // ✅ Declare netPayable before using it
            decimal netPayable = 0;

            // ✅ Check if txtPayableAmount exists before accessing it
            if (txtTotPayable != null && !string.IsNullOrWhiteSpace(txtTotPayable.Text))
            {
                if (!decimal.TryParse(txtTotPayable.Text.Trim(), out netPayable))
                {
                    MessageBox.Show("Invalid Net Payable amount. Please enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTotPayable.Text = "0.00"; // Reset to default
                    netPayable = 0;
                }
            }

            // Validate UPI Amount
            decimal upiAmount = 0;
            if (chkUPI != null && chkUPI.Checked && txtUPI != null && !string.IsNullOrWhiteSpace(txtUPI.Text))
            {
                if (!decimal.TryParse(txtUPI.Text.Trim(), out upiAmount))
                {
                    MessageBox.Show("Invalid UPI amount. Please enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUPI.Text = "0.00"; // Reset to default
                    upiAmount = 0;
                }

            }

            // Validate Card Amount
            decimal cardAmount = 0;
            if (chkCard != null && chkCard.Checked && txtCard != null && !string.IsNullOrWhiteSpace(txtCard.Text))
            {
                if (!decimal.TryParse(txtCard.Text.Trim(), out cardAmount))
                {
                    MessageBox.Show("Invalid Card amount. Please enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCard.Text = "0.00";
                    cardAmount = 0;
                }
            }
            decimal remainingCash = netPayable - (upiAmount + cardAmount);

            if (remainingCash < 0)
            {
                MessageBox.Show("Remaining cash is in negative value", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txtCash.Text = remainingCash.ToString("0.00");
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            CalculateValues();
        }

        private void txtDiscPer_TextChanged(object sender, EventArgs e)
        {
            CalculateValues();
        }

        private void BulkSale_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            txtMob.Focus();
            btnEdit.Enabled = false;

            //ListView columns
            lvwBarcode.View = View.Details;
            lvwBarcode.FullRowSelect = true;
            lvwBarcode.GridLines = true;

            //Add Columns
            lvwBarcode.Columns.Add("S N", 30, HorizontalAlignment.Left);//1
            lvwBarcode.Columns.Add("BULKPACKET", 100, HorizontalAlignment.Left);//2
            lvwBarcode.Columns.Add("ITEM", 100, HorizontalAlignment.Left);//3
            lvwBarcode.Columns.Add("CATEGORY", 100, HorizontalAlignment.Left);//4
            lvwBarcode.Columns.Add("SIZE", 60, HorizontalAlignment.Left);//5
            lvwBarcode.Columns.Add("QTY", 60, HorizontalAlignment.Right);//6
            lvwBarcode.Columns.Add("RATE", 100, HorizontalAlignment.Right);//7
            lvwBarcode.Columns.Add("AMOUNT", 100, HorizontalAlignment.Right);//8
            lvwBarcode.Columns.Add("DISC PER", 70, HorizontalAlignment.Right);//9
            lvwBarcode.Columns.Add("DISC AMT", 100, HorizontalAlignment.Right);//10
            lvwBarcode.Columns.Add("TAXABLE", 100, HorizontalAlignment.Right);//11
            lvwBarcode.Columns.Add("TAX(%)", 50, HorizontalAlignment.Right);//12
            lvwBarcode.Columns.Add("TAX AMT", 100, HorizontalAlignment.Right);//13
            lvwBarcode.Columns.Add("PAYABLE", 120, HorizontalAlignment.Right);//14

            cmbPaymentMode.Items.Add(" CASH "); // Default option
            cmbPaymentMode.SelectedIndex = 0; // Display first item

            txtUPI.Enabled = false;
            txtCard.Enabled = false;
            txtCash.Enabled = false;

            chkCash.Checked = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBulkPacket.Text) ||
                string.IsNullOrWhiteSpace(txtItemName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtSize.Text) ||
                string.IsNullOrWhiteSpace(txtQty.Text) ||
                string.IsNullOrWhiteSpace(txtRate.Text) ||
                string.IsNullOrWhiteSpace(txtAmt.Text) ||
                string.IsNullOrWhiteSpace(txtDiscPer.Text) ||
                string.IsNullOrWhiteSpace(txtDiscAmt.Text) ||
                string.IsNullOrWhiteSpace(txtTaxable.Text) ||
                string.IsNullOrWhiteSpace(txtTaxPer.Text) ||
                string.IsNullOrWhiteSpace(txtTaxAmt.Text) ||
                string.IsNullOrWhiteSpace(txtPayable.Text))
            {
                MessageBox.Show("Please fill in all required fields before adding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lvwBarcode.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBarcode.SelectedItems[0]; // Get the selected row

                // Update the selected row with new values
                item.SubItems[1].Text = txtBulkPacket.Text;
                item.SubItems[2].Text = txtItemName.Text;
                item.SubItems[3].Text = txtCategory.Text;
                item.SubItems[4].Text = txtSize.Text;
                item.SubItems[5].Text = txtQty.Text;

                item.SubItems[6].Text = txtRate.Text;
                item.SubItems[7].Text = txtAmt.Text;
                item.SubItems[8].Text = txtDiscPer.Text;
                item.SubItems[9].Text = txtDiscAmt.Text;
                item.SubItems[10].Text = txtTaxable.Text;
                item.SubItems[11].Text = txtTaxPer.Text;
                item.SubItems[12].Text = txtTaxAmt.Text;
                item.SubItems[13].Text = txtPayable.Text;
            }
            else
            {

                // Generate serial number based on ListView item count
                int serialNo = lvwBarcode.Items.Count + 1;

                ListViewItem item = new ListViewItem(serialNo.ToString());//0  // Serial Number as the first column

                item.SubItems.Add(txtBulkPacket.Text);//1
                item.SubItems.Add(txtItemName.Text);//2
                item.SubItems.Add(txtCategory.Text);//3
                item.SubItems.Add(txtSize.Text);//4
                item.SubItems.Add(txtQty.Text);//5
                item.SubItems.Add(txtRate.Text);//6
                item.SubItems.Add(txtAmt.Text);//7
                item.SubItems.Add(txtDiscPer.Text);//8
                item.SubItems.Add(txtDiscAmt.Text);//9
                item.SubItems.Add(txtTaxable.Text);//10
                item.SubItems.Add(txtTaxPer.Text);//11
                item.SubItems.Add(txtTaxAmt.Text);//12
                item.SubItems.Add(txtPayable.Text);//13

                lvwBarcode.Items.Add(item);
            }
            Resetfields();
            CalculateTotals();
            txtBulkPacket.Focus();
            txtUPI.Clear();
            txtCard.Clear();
            txtUPI.Text = "0.00";
            txtCard.Text = "0.00";
            cmbUPI.SelectedIndex = -1;
            cmbCard.SelectedIndex = -1;
            chkUPI.Checked = false;
            chkCard.Checked = false;
        }

        private void chkUPI_CheckedChanged(object sender, EventArgs e)
        {
            cmbUPI.Enabled = chkUPI.Checked;
            txtUPI.Enabled = chkUPI.Checked;
            UpdateCashAmount();

            if (!chkUPI.Checked) // If checkbox is unchecked
            {
                cmbUPI.SelectedIndex = -1; // Reset ComboBox selection
                txtUPI.Text = "0.00"; // Reset amount to 0
            }
        }

        private void chkCard_CheckedChanged(object sender, EventArgs e)
        {
            cmbCard.Enabled = chkCard.Checked;
            txtCard.Enabled = chkCard.Checked;
            UpdateCashAmount();

            if (!chkCard.Checked) // If checkbox is unchecked
            {
                cmbCard.SelectedIndex = -1; // Reset ComboBox selection
                txtCard.Text = "0.00"; // Reset amount to 0
            }
        }

        private void cmbUPI_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUPI.SelectedIndex != -1)
            {
                txtUPI.Focus();
            }
        }

        private void cmbCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCard.SelectedIndex != -1)
            {
                txtCard.Focus();
            }
        }

        private void txtUPI_TextChanged(object sender, EventArgs e)
        {
            UpdateCashAmount();

            if (txtCash.Text == "0.00")
                chkCash.Checked = false;
            else
                chkCash.Checked = true;
        }

        private void txtCard_TextChanged(object sender, EventArgs e)
        {
            UpdateCashAmount();

            if (txtCash.Text == "0.00")
                chkCash.Checked = false;
            else
                chkCash.Checked = true;
        }

        private void lvwBarcode_DoubleClick(object sender, EventArgs e)
        {
            if (lvwBarcode.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBarcode.SelectedItems[0]; // Get selected row

                // Populate form fields with the selected row data
                txtBulkPacket.Text = item.SubItems[1].Text;
                txtItemName.Text = item.SubItems[2].Text;
                txtCategory.Text = item.SubItems[3].Text;
                txtSize.Text = item.SubItems[4].Text;
                txtQty.Text = item.SubItems[5].Text;
                txtRate.Text = item.SubItems[6].Text;
                txtAmt.Text = item.SubItems[7].Text;
                txtDiscPer.Text = item.SubItems[8].Text;
                txtDiscAmt.Text = item.SubItems[9].Text;
                txtTaxable.Text = item.SubItems[10].Text;
                txtTaxPer.Text = item.SubItems[11].Text;
                txtTaxAmt.Text = item.SubItems[12].Text;
                txtPayable.Text = item.SubItems[13].Text;
            }
        }

        private void lvwBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if the Delete key is pressed
            if (e.KeyCode == Keys.Delete)
            {
                // Check if an item is selected
                if (lvwBarcode.SelectedItems.Count > 0)
                {
                    // Confirm deletion with the user
                    DialogResult result = MessageBox.Show("Are you sure you want to delete the selected row?",
                                                          "Confirm Deletion",
                                                          MessageBoxButtons.YesNo,
                                                          MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        // Remove the selected item(s)
                        foreach (ListViewItem item in lvwBarcode.SelectedItems)
                        {
                            lvwBarcode.Items.Remove(item);
                        }

                        // Refresh totals after deletion
                        CalculateTotals();
                    }
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Resetfields();
            txtBulkPacket.Focus();
            btnAdd.Enabled = true;
        }

        private string GenerateVoucherNumber()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string activeFyr = "";
            string prefix = "BSL/";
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
                        MAX(CAST(SUBSTRING(BSL_VHR, LEN(@prefix) + 1, LEN(BSL_VHR)) AS INT)), 0
                    )
                    FROM GP_BULK_SALE
                    WHERE BSL_VHR LIKE @prefix + '%'";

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

            if (txtMob.Text == "")
            {
                MessageBox.Show("Please enter mobile number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMob.Focus();
                return;
            }

            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter customer name", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                return;
            }

            if (txtAddress.Text == "")
            {
                MessageBox.Show("Please enter address", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAddress.Focus();
                return;
            }

            if (lvwBarcode.Items.Count == 0)
            {
                MessageBox.Show("No item data found in sale details list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand checkFyCmd = new SqlCommand(@"
        SELECT COUNT(*) 
        FROM GP_FYR 
        WHERE @SaleDate BETWEEN FYR_START AND FYR_END 
          AND FYR_STATUS = 'active'", conn);

                checkFyCmd.Parameters.AddWithValue("@SaleDate", dtpDate.Value);

                int count = (int)checkFyCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("The selected sale date does not fall within the active financial year.\nPlease check the date or update the financial year settings.",
                                    "Date Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Prevent saving
                }

                // Check if it's Edit (existing voucher number) or New Save
                string voucherNumber = txtVhr.Text.Trim();
                int bslId = 0;

                // Check if the voucher already exists
                SqlCommand checkCmd = new SqlCommand("SELECT BSL_ID FROM GP_BULK_SALE WHERE BSL_VHR = @BSL_VHR", conn);
                checkCmd.Parameters.AddWithValue("@BSL_VHR", voucherNumber);
                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    // 🔁 Edit Logic
                    bslId = Convert.ToInt32(result);

                    // Update GP_PURCHASE
                    SqlCommand updateCmd = new SqlCommand(@"
                UPDATE GP_BULK_SALE
                SET BSL_DATE = @BSL_DATE,
                    BSL_MOB = @BSL_MOB,
                    BSL_CUSTNAME = @BSL_CUSTNAME,
                    BSL_ADDRESS = @BSL_ADDRESS,
                    BSL_TOTAMT = @BSL_TOTAMT,
                    BSL_TOTDISC = @BSL_TOTDISC,
                    BSL_TOTTAXABLE = @BSL_TOTTAXABLE,
                    BSL_TOTTAX = @BSL_TOTTAX,
                    BSL_TOTPAYABLE = @BSL_TOTPAYABLE,
                    BSL_CASH = @BSL_CASH,
                    BSL_UPI = @BSL_UPI,
                    BSL_CARD = @BSL_CARD,
                    BSL_UPI_SPCFN = @BSL_UPI_SPCFN,
                    BSL_CARD_SPCFN = @BSL_CARD_SPCFN
                    WHERE BSL_ID = @BSL_ID", conn);

                    updateCmd.Parameters.AddWithValue("@BSL_DATE", dtpDate.Value);
                    updateCmd.Parameters.AddWithValue("@BSL_MOB", txtMob.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_CUSTNAME", txtName.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_ADDRESS", txtAddress.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_TOTAMT", Convert.ToDecimal(txtTotAmt.Text));
                    updateCmd.Parameters.AddWithValue("@BSL_TOTDISC", Convert.ToDecimal(txtTotDiscount.Text));
                    updateCmd.Parameters.AddWithValue("@BSL_TOTTAXABLE", Convert.ToDecimal(txtTotTaxable.Text));
                    updateCmd.Parameters.AddWithValue("@BSL_TOTTAX", Convert.ToDecimal(txtTotTax.Text));
                    updateCmd.Parameters.AddWithValue("@BSL_TOTPAYABLE", txtTotPayable.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_CASH", txtCash.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_UPI", txtUPI.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_CARD", txtCard.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_UPI_SPCFN", cmbUPI.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_CARD_SPCFN", cmbCard.Text);
                    updateCmd.Parameters.AddWithValue("@BSL_ID", bslId);
                    updateCmd.ExecuteNonQuery();

                    // Delete old details
                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM GP_BULK_SALEDETAILS WHERE BSL_ID = @BSL_ID", conn);
                    deleteCmd.Parameters.AddWithValue("@BSL_ID", bslId);
                    deleteCmd.ExecuteNonQuery();
                }
                else
                {
                    // ➕ New Insert Logic
                    voucherNumber = GenerateVoucherNumber();

                    SqlCommand cmd = new SqlCommand("sp_InsertBulkSale", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BSL_VHR", voucherNumber);
                    cmd.Parameters.AddWithValue("@BSL_DATE", dtpDate.Value);
                    cmd.Parameters.AddWithValue("@BSL_MOB", txtMob.Text);
                    cmd.Parameters.AddWithValue("@BSL_CUSTNAME", txtName.Text);
                    cmd.Parameters.AddWithValue("@BSL_ADDRESS", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@BSL_TOTAMT", Convert.ToDecimal(txtTotAmt.Text));
                    cmd.Parameters.AddWithValue("@BSL_TOTDISC", Convert.ToDecimal(txtTotDiscount.Text));
                    cmd.Parameters.AddWithValue("@BSL_TOTTAXABLE", Convert.ToDecimal(txtTotTaxable.Text));
                    cmd.Parameters.AddWithValue("@BSL_TOTTAX", Convert.ToDecimal(txtTotTax.Text));
                    cmd.Parameters.AddWithValue("@BSL_TOTPAYABLE", Convert.ToDecimal(txtTotPayable.Text));
                    cmd.Parameters.AddWithValue("@BSL_CASH", Convert.ToDecimal(txtCash.Text));
                    cmd.Parameters.AddWithValue("@BSL_UPI", Convert.ToDecimal(txtUPI.Text));
                    cmd.Parameters.AddWithValue("@BSL_CARD", Convert.ToDecimal(txtCard.Text));
                    cmd.Parameters.AddWithValue("@BSL_UPI_SPCFN", cmbUPI.Text);
                    cmd.Parameters.AddWithValue("@BSL_CARD_SPCFN", cmbCard.Text);
                    cmd.Parameters.AddWithValue("@BSL_STATUS", "SALE");

                    SqlParameter purIdParam = new SqlParameter("@NEW_SL_ID", SqlDbType.Int);
                    purIdParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(purIdParam);

                    cmd.ExecuteNonQuery();
                    bslId = Convert.ToInt32(purIdParam.Value);
                }

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (ListViewItem item in lvwBarcode.Items)
                        {
                            string bulkpacket = item.SubItems[1].Text;

                            // Insert SaleDetails
                            using (SqlCommand detailCmd = new SqlCommand("sp_Insert_BulkSaleDetails", conn, transaction))
                            {
                                detailCmd.CommandType = CommandType.StoredProcedure;

                                detailCmd.Parameters.AddWithValue("@BSL_ID", bslId);
                                detailCmd.Parameters.AddWithValue("@BSLD_BULKPACKET", bulkpacket);
                                detailCmd.Parameters.AddWithValue("@BSLD_ITEM", item.SubItems[2].Text);
                                detailCmd.Parameters.AddWithValue("@BSLD_CTG", item.SubItems[3].Text);
                                detailCmd.Parameters.AddWithValue("@BSLD_SIZE", item.SubItems[4].Text);
                                detailCmd.Parameters.AddWithValue("@BSLD_QTY", item.SubItems[5].Text);
                                detailCmd.Parameters.AddWithValue("@BSLD_RATE", Convert.ToDecimal(item.SubItems[6].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_AMT", Convert.ToDecimal(item.SubItems[7].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_DISPER", Convert.ToDecimal(item.SubItems[8].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_DISAMT", Convert.ToDecimal(item.SubItems[9].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_TAXABLE", Convert.ToDecimal(item.SubItems[10].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_TAXPER", Convert.ToDecimal(item.SubItems[11].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_TAXAMT", Convert.ToDecimal(item.SubItems[12].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_PAYABLE", Convert.ToDecimal(item.SubItems[13].Text));
                                detailCmd.Parameters.AddWithValue("@BSLD_SALETYPE", "SALE");

                                detailCmd.ExecuteNonQuery();
                            }

                            // Update BAR_STATUS = 'SALE'
                            using (SqlCommand updateCmd = new SqlCommand("UPDATE GP_BULKPACKET SET BULK_STATUS = 'SALE' WHERE BULK_PACKET = @BULKPACKET", conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@BULKPACKET", bulkpacket);
                                updateCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error while saving sale details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                txtVhr.Text = voucherNumber;

                MessageBox.Show("Sale " + (result != null ? "Updated" : "Saved") + " with Voucher No: " + voucherNumber,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnSave.Enabled = false;
                btnEdit.Enabled = true;
                Fielddisable();
            }
        }

        private void Fielddisable()
        {
            Common.EnableControl(new Control[] { txtMob, txtName, txtAddress, txtBulkPacket, txtItemName, txtCategory, txtQty, txtRate, txtAmt, txtDiscPer, txtDiscAmt, txtSize, txtTaxPer, txtTaxAmt,
            txtTaxable, txtPayable, txtCard, txtUPI, chkCard, chkUPI, cmbCard, cmbUPI, lvwBarcode, btnAdd, btnReset, btnSave }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] {txtMob, txtName, txtAddress, txtBulkPacket, txtItemName, txtCategory, txtQty, txtRate, txtAmt, txtDiscPer, txtDiscAmt, txtSize, txtTaxPer, txtTaxAmt,
            txtTaxable, txtPayable, txtCard, txtUPI, chkCard, chkUPI, cmbCard, cmbUPI, lvwBarcode, btnAdd, btnReset, btnSave}, true);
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            FieldEnable();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            BulkSalePopUp bulkSaleForm = new BulkSalePopUp();
            if (bulkSaleForm.ShowDialog() == DialogResult.OK)
            {
                LoadBulkSaleDetails(bulkSaleForm.SelectedBulkSaleVhr);
                btnPrint.Enabled = true;
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
                //btnNew.Enabled = true;
                Fielddisable();
            }
        }

        private void LoadBulkSaleDetails(string bulkSaleVhr)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string headerQuery = "SELECT * FROM GP_BULK_SALE WHERE BSL_VHR = @vhrno";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(headerQuery, conn))
            {
                cmd.Parameters.AddWithValue("@vhrno", bulkSaleVhr);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                int bslId = 0;

                if (reader.Read())
                {
                    txtMob.Text = reader["BSL_MOB"].ToString();
                    txtName.Text = reader["BSL_CUSTNAME"].ToString();
                    txtAddress.Text = reader["BSL_ADDRESS"].ToString();
                    txtVhr.Text = reader["BSL_VHR"].ToString();
                    dtpDate.Value = Convert.ToDateTime(reader["BSL_DATE"]);
                    txtTotAmt.Text = reader["BSL_TOTAMT"].ToString();
                    txtTotDiscount.Text = reader["BSL_TOTDISC"].ToString();
                    txtTotTaxable.Text = reader["BSL_TOTTAXABLE"].ToString();
                    txtTotTax.Text = reader["BSL_TOTTAX"].ToString();
                    txtTotPayable.Text = reader["BSL_TOTPAYABLE"].ToString();
                    txtCash.Text = reader["BSL_CASH"].ToString();
                    txtCard.Text = reader["BSL_CARD"].ToString();
                    txtUPI.Text = reader["BSL_UPI"].ToString();

                    // Check payment methods
                    chkCash.Checked = Convert.ToDecimal(reader["BSL_CASH"]) > 0;
                    chkUPI.Checked = Convert.ToDecimal(reader["BSL_UPI"]) > 0;
                    chkCard.Checked = Convert.ToDecimal(reader["BSL_CARD"]) > 0;

                    cmbUPI.Text = reader["BSL_UPI_SPCFN"].ToString();
                    cmbCard.Text = reader["BSL_CARD_SPCFN"].ToString();

                    bslId = Convert.ToInt32(reader["BSL_ID"]);
                }
                else
                {
                    MessageBox.Show("Purchase record not found.");
                    return;
                }

                reader.Close();

                // Fetch item details now
                string detailQuery = "SELECT * FROM GP_BULK_SALEDETAILS WHERE BSL_ID = @bslid";
                SqlCommand cmdDetails = new SqlCommand(detailQuery, conn);
                cmdDetails.Parameters.AddWithValue("@bslid", bslId);

                SqlDataAdapter da = new SqlDataAdapter(cmdDetails);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lvwBarcode.Items.Clear(); // Clear existing items

                int sn = 1; // Initialize serial number

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(sn.ToString()); // Add S/N as the first column
                    item.SubItems.Add(row["BSLD_BULKPACKET"].ToString());
                    item.SubItems.Add(row["BSLD_ITEM"].ToString());
                    item.SubItems.Add(row["BSLD_CTG"].ToString());
                    item.SubItems.Add(row["BSLD_SIZE"].ToString());
                    item.SubItems.Add(row["BSLD_QTY"].ToString());
                    item.SubItems.Add(row["BSLD_RATE"].ToString());
                    item.SubItems.Add(row["BSLD_AMT"].ToString());
                    item.SubItems.Add(row["BSLD_DISPER"].ToString());
                    item.SubItems.Add(row["BSLD_DISAMT"].ToString());
                    item.SubItems.Add(row["BSLD_TAXABLE"].ToString());
                    item.SubItems.Add(row["BSLD_TAXPER"].ToString());
                    item.SubItems.Add(row["BSLD_TAXAMT"].ToString());
                    item.SubItems.Add(row["BSLD_PAYABLE"].ToString());
                    item.SubItems.Add(row["BSLD_SALETYPE"].ToString());

                    lvwBarcode.Items.Add(item);
                    sn++; // Increment serial number
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewReset();
            FieldEnable();
            btnEdit.Enabled = false;
            txtMob.Focus();
        }

        public class CompanyInfo
        {
            public string Name { get; set; }
            public string GST { get; set; }
            public string Mobile { get; set; }
            public string Pan { get; set; }
            public string Address { get; set; }
            public string Terms { get; set; }
        }

        private CompanyInfo GetCompanyDetails()
        {
            CompanyInfo info = new CompanyInfo();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 CMP_NAME, CMP_GSTNO, CMP_PANNO, CMP_MOB, CMP_ADDRESS, CMP_TERMS FROM GP_COMPANY";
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
                    info.Terms = dr["CMP_TERMS"] == DBNull.Value ? "" : dr["CMP_TERMS"].ToString();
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
                string filePath = Path.Combine(Path.GetTempPath(), "BulkInvoice.html");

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
                    writer.WriteLine("<div class='center'>");
                    writer.WriteLine("<h3 style='margin:2px;'>" + cmp.Name + "</h3>");
                    writer.WriteLine("<p style='margin:2px;'>" + cmp.Address + "<br/>GSTIN: " + cmp.GST + "<br/>MOB: " + cmp.Mobile + "</p>");
                    writer.WriteLine("<h4 style='margin:2px;'>Bulk Invoice</h4>");
                    writer.WriteLine("</div>");

                    writer.WriteLine("<table>");
                    writer.WriteLine("<tr><td><b>Customer:</b> " + txtName.Text + "</td><td><b>Invoice:</b> " + txtVhr.Text + "</td></tr>");
                    writer.WriteLine("<tr><td><b>Mobile No:</b> " + txtMob.Text + "</td><td><b>Date:</b> " + dtpDate.Text + "</td></tr>");
                    writer.WriteLine("</table>");

                    // Items
                    writer.WriteLine("<hr>");
                    writer.WriteLine("<table>");
                    writer.WriteLine("<tr><td><b>Sn</b></td><td><b>Packet</b></td><td><b>Item</b></td><td><b>Qty</b></td><td><b>Disc(%)</b></td><td><b>Rate</b></td></tr>");

                    int sl = 1;
                    decimal totalAmount = 0;
                    foreach (ListViewItem row in lvwBarcode.Items)
                    {
                        if (row == null) continue;

                        string barcode = row.SubItems.Count > 1 ? row.SubItems[1].Text : "0";
                        string item = row.SubItems.Count > 2 ? row.SubItems[2].Text : "";
                        string qty = row.SubItems.Count > 5 ? row.SubItems[5].Text : "0";
                        string disc = row.SubItems.Count > 8 ? row.SubItems[8].Text : "0";
                        string amt = row.SubItems.Count > 6 ? row.SubItems[6].Text : "0";

                        decimal a;
                        decimal amtValue = decimal.TryParse(amt, out a) ? a : 0;
                        totalAmount += amtValue;

                        writer.WriteLine("<tr>");
                        writer.WriteLine("<td>" + sl++ + "</td>");
                        writer.WriteLine("<td>" + barcode + "</td>");
                        writer.WriteLine("<td>" + item + "</td>");
                        writer.WriteLine("<td>" + qty + "</td>");
                        writer.WriteLine("<td>" + disc + "</td>");
                        //writer.WriteLine("<td style='text-align:right;'>" + amtValue.ToString("0.00") + "</td>");
                        writer.WriteLine("<td>" + amtValue.ToString("0.00") + "</td>");
                        writer.WriteLine("</tr>");
                    }
                    writer.WriteLine("</table>");
                    writer.WriteLine("<hr>");

                    // Summary
                    decimal discount = Convert.ToDecimal(txtTotDiscount.Text);
                    decimal taxable = Convert.ToDecimal(txtTotTaxable.Text);
                    decimal tax = Convert.ToDecimal(txtTotTax.Text);
                    decimal netPayable = Convert.ToDecimal(txtTotPayable.Text);

                    decimal cgst = tax / 2;
                    decimal sgst = tax / 2;

                    writer.WriteLine("<table class='totals'>");
                    writer.WriteLine("<tr><td>Total</td><td style='text-align:right;'>" + totalAmount.ToString("0.00") + "</td></tr>");
                    writer.WriteLine("<tr><td>Discount</td><td style='text-align:right;'>" + discount.ToString("0.00") + "</td></tr>");
                    writer.WriteLine("<tr><td>Taxable</td><td style='text-align:right;'>" + taxable.ToString("0.00") + "</td></tr>");
                    //writer.WriteLine("<tr><td>GST</td><td style='text-align:right;'>" + tax.ToString("0.00") + "</td></tr>");

                    writer.WriteLine("<tr><td>CGST</td><td style='text-align:right;'>" + cgst.ToString("0.00") + "</td></tr>");
                    writer.WriteLine("<tr><td>SGST</td><td style='text-align:right;'>" + sgst.ToString("0.00") + "</td></tr>");

                    writer.WriteLine("<tr><td><b>Net Payable</b></td><td style='text-align:right;'><b>₹" + netPayable.ToString("0.00") + "</b></td></tr>");
                    writer.WriteLine("</table>");

                    // Payment method
                    List<string> paymentMethods = new List<string>();
                    if (chkCash.Checked) paymentMethods.Add("Cash: " + txtCash.Text);
                    if (chkUPI.Checked) paymentMethods.Add("UPI (" + cmbUPI.Text + "): " + txtUPI.Text);
                    if (chkCard.Checked) paymentMethods.Add("Card (" + cmbCard.Text + "): " + txtCard.Text);

                    if (paymentMethods.Count > 0)
                    {
                        writer.WriteLine("<p><b>Paid By:</b> " + string.Join(", ", paymentMethods) + "</p>");
                    }

                    // RUPEES IN WORDS
                    decimal payableDecimal = 0;
                    decimal.TryParse(txtTotPayable.Text, out payableDecimal);

                    long payable = (long)Math.Round(payableDecimal);

                    string words = NumberToWords(payable) + " Rupees ONLY";

                    writer.WriteLine("<hr>");
                    writer.WriteLine("<p style='font-size:11px; font-style:italic;'><b>Amount in Words:</b><br/>" + words + "</p>");

                    // Terms & Footer (configured per shop via Company Master)
                    if (!string.IsNullOrWhiteSpace(cmp.Terms))
                    {
                        writer.WriteLine("<p><b>Terms & Conditions</b><br/>");
                        foreach (string line in cmp.Terms.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            writer.WriteLine("- " + System.Net.WebUtility.HtmlEncode(line.Trim()) + "<br/>");
                        }
                        writer.WriteLine("</p>");
                    }
                    writer.WriteLine("<p class='center'>Thank you, please visit again!</p>");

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
    }
}
