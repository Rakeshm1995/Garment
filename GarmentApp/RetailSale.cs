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
    public partial class RetailSale : Form
    {
        private bool isBarcodeHandled = false;
        private bool isLoadingSale = false;

        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        public RetailSale()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void RetailSale_Load(object sender, EventArgs e)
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
            lvwBarcode.Columns.Add("BARCODE", 100, HorizontalAlignment.Left);//2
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
            lvwBarcode.Columns.Add("STATUS", 120, HorizontalAlignment.Right);//15

            cmbPaymentMode.Items.Add(" CASH "); // Default option
            cmbPaymentMode.SelectedIndex = 0; // Display first item

            cmbCard.Enabled = false;
            cmbUPI.Enabled = false;

            txtUPI.Enabled = false;
            txtCard.Enabled = false;
            txtCash.Enabled = false;

            chkCash.Checked = true;

            LoadPaymentTypeCombos();
        }

        private void LoadPaymentTypeCombos()
        {
            try
            {
                LoadPaymentTypeCombo(cmbUPI, "UPI");
                LoadPaymentTypeCombo(cmbCard, "CARD");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment types: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaymentTypeCombo(ComboBox combo, string paymentType)
        {
            combo.Items.Clear();

            string query = "SELECT PYT_NAME FROM GP_PAYMENTTYPE WHERE PYT_TYPE = @PYT_TYPE AND PYT_ACTIVE = 1 ORDER BY PYT_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PYT_TYPE", paymentType);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string paymentName = reader["PYT_NAME"].ToString().Trim();

                        if (!string.IsNullOrWhiteSpace(paymentName) && !combo.Items.Contains(paymentName))
                        {
                            combo.Items.Add(paymentName);
                        }
                    }
                }
            }
        }

        private void EnsureComboValue(ComboBox combo, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedIndex = -1;
                return;
            }

            int index = combo.FindStringExact(value);

            if (index < 0)
            {
                combo.Items.Add(value);
                index = combo.Items.Count - 1;
            }

            combo.SelectedIndex = index;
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
                txtBarcode.Focus();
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

        private void txtBarcode_Leave(object sender, EventArgs e)
        {
            if (isBarcodeHandled) return; // prevent re-entrance

            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT BAR_ITEM, BAR_CTG, BAR_SIZE, BAR_QTY, BAR_MRP, BAR_TAX, BAR_STATUS " +
                               "FROM GP_BARCODE WHERE BAR_CODE = @barcode";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string status = reader["BAR_STATUS"].ToString();

                        if (status.Equals("Available", StringComparison.OrdinalIgnoreCase))
                        {
                            //SetFieldsEditable(true); // enable input fields
                            txtItem.Text = reader["BAR_ITEM"].ToString();
                            txtCategory.Text = reader["BAR_CTG"].ToString();
                            txtSize.Text = reader["BAR_SIZE"].ToString();
                            txtQty.Text = reader["BAR_QTY"].ToString();
                            txtRate.Text = Convert.ToDecimal(reader["BAR_MRP"]).ToString("0.00");
                            txtTaxPer.Text = Convert.ToDecimal(reader["BAR_TAX"]).ToString("0.00");
                            CalculateAmounts();
                        }
                        else if (status.Equals("Sale", StringComparison.OrdinalIgnoreCase))
                        {
                            isBarcodeHandled = true; // set flag to avoid re-entry

                            DialogResult result = MessageBox.Show("This barcode has already been sold. Do you want to view the details?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (result == DialogResult.Yes)
                            {
                                reader.Close();

                                string saleQuery = "SELECT SLD_ITEM, SLD_CTG, SLD_SIZE, SLD_QTY, SLD_RATE, SLD_AMT, SLD_DISPER, SLD_DISAMT, SLD_TAXABLE, SLD_TAXPER, SLD_TAXAMT, SLD_PAYABLE " +
                                                   "FROM GP_SALEDETAILS WHERE SLD_BARCODE = @barcode";

                                using (SqlCommand saleCmd = new SqlCommand(saleQuery, con))
                                {
                                    saleCmd.Parameters.AddWithValue("@barcode", barcode);
                                    SqlDataReader saleReader = saleCmd.ExecuteReader();

                                    if (saleReader.Read())
                                    {
                                        txtItem.Text = saleReader["SLD_ITEM"].ToString();
                                        txtCategory.Text = saleReader["SLD_CTG"].ToString();
                                        txtSize.Text = saleReader["SLD_SIZE"].ToString();
                                        txtQty.Text = saleReader["SLD_QTY"].ToString();
                                        txtRate.Text = Convert.ToDecimal(saleReader["SLD_RATE"]).ToString("0.00");
                                        txtAmt.Text = Convert.ToDecimal(saleReader["SLD_AMT"]).ToString("0.00");
                                        txtDiscPer.Text = Convert.ToDecimal(saleReader["SLD_DISPER"]).ToString("0.00");
                                        txtDiscAmt.Text = Convert.ToDecimal(saleReader["SLD_DISAMT"]).ToString("0.00");
                                        txtTaxable.Text = Convert.ToDecimal(saleReader["SLD_TAXABLE"]).ToString("0.00");
                                        txtTaxPer.Text = Convert.ToDecimal(saleReader["SLD_TAXPER"]).ToString("0.00");
                                        txtTaxAmt.Text = Convert.ToDecimal(saleReader["SLD_TAXAMT"]).ToString("0.00");
                                        txtPayable.Text = Convert.ToDecimal(saleReader["SLD_PAYABLE"]).ToString("0.00");

                                        SetFieldsEditable(false); // disable fields for sold items

                                        // 🔄 Recalculate all fields in negative mode
                                        //CalculateAmounts1();
                                    }
                                    else
                                    {
                                        MessageBox.Show("No sale details found for this barcode.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }

                                    saleReader.Close();
                                }
                            }

                            btnAdd.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Invalid status for barcode.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtBarcode.Clear();
                            txtBarcode.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Barcode not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtBarcode.Clear();
                        txtBarcode.Focus();
                    }

                    con.Close();
                }
            }

            isBarcodeHandled = false; // reset the flag
        }

        //Add tax after rate

        //private void CalculateAmounts()
        //{
        //    // Parse values with default 0.00 if blank
        //    decimal qty = 0, rate = 0, discPer = 0, discAmt = 0, taxPer = 0;

        //    decimal.TryParse(string.IsNullOrWhiteSpace(txtQty.Text) ? "0" : txtQty.Text, out qty);
        //    decimal.TryParse(string.IsNullOrWhiteSpace(txtRate.Text) ? "0" : txtRate.Text, out rate);
        //    decimal.TryParse(string.IsNullOrWhiteSpace(txtDiscPer.Text) ? "0" : txtDiscPer.Text, out discPer);
        //    decimal.TryParse(string.IsNullOrWhiteSpace(txtTaxPer.Text) ? "0" : txtTaxPer.Text, out taxPer);

        //    // Base amount
        //    decimal amount = qty * rate;
        //    txtAmt.Text = amount.ToString("0.00");

        //    // Conditional discount handling
        //    if (discPer >= 0)
        //    {
        //        discAmt = (amount * discPer) / 100;
        //        txtDiscAmt.Text = discAmt.ToString("0.00");
        //        txtDiscAmt.ReadOnly = true;
        //    }
        //    else
        //    {
        //        txtDiscAmt.ReadOnly = false;

        //        // If user entered nothing in DiscAmt, default to 0
        //        if (string.IsNullOrWhiteSpace(txtDiscAmt.Text))
        //        {
        //            discAmt = 0;
        //            txtDiscAmt.Text = "0.00";
        //        }
        //        else
        //        {
        //            decimal.TryParse(txtDiscAmt.Text, out discAmt);
        //        }
        //    }

        //    // Taxable = amount - discount
        //    decimal taxable = amount - discAmt;
        //    txtTaxable.Text = taxable.ToString("0.00");

        //    // Tax amount
        //    decimal taxAmt = (taxable * taxPer) / 100;
        //    txtTaxAmt.Text = taxAmt.ToString("0.00");

        //    // Payable = taxable + tax
        //    decimal payable = taxable + taxAmt;
        //    txtPayable.Text = payable.ToString("0.00");

        //}

        private void CalculateAmounts()
        {
            // Parse values with default 0.00 if blank
            decimal qty = 0, rate = 0, discPer = 0, discAmt = 0, taxPer = 0;

            decimal.TryParse(string.IsNullOrWhiteSpace(txtQty.Text) ? "0" : txtQty.Text, out qty);
            decimal.TryParse(string.IsNullOrWhiteSpace(txtRate.Text) ? "0" : txtRate.Text, out rate);
            decimal.TryParse(string.IsNullOrWhiteSpace(txtDiscPer.Text) ? "0" : txtDiscPer.Text, out discPer);
            decimal.TryParse(string.IsNullOrWhiteSpace(txtTaxPer.Text) ? "0" : txtTaxPer.Text, out taxPer);
            decimal discAmtInput = string.IsNullOrWhiteSpace(txtDiscAmt.Text) ? 0 : Convert.ToDecimal(txtDiscAmt.Text);

            // Step 1: Calculate gross amount
            decimal grossAmount = qty * rate;
            txtAmt.Text = grossAmount.ToString("0.00");

            // Step 2: Discount Calculation (only if disc% > 0)
            if (discPer > 0)
            {
                discAmt = (grossAmount * discPer) / 100;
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

            // Step 3: Calculate payable after discount
            decimal payable = grossAmount - discAmt;
            txtPayable.Text = payable.ToString("0.00");

            // Step 4: Taxable = Payable / (1 + tax%)
            decimal taxable = taxPer > 0 ? payable / (1 + (taxPer / 100)) : payable;
            txtTaxable.Text = taxable.ToString("0.00");

            // Step 5: Tax amount = Payable - Taxable
            decimal taxAmt = payable - taxable;
            txtTaxAmt.Text = taxAmt.ToString("0.00");
        }

        //private void CalculateTotals()
        //{
        //    decimal totalAmount = 0;
        //    decimal totalTaxAmt = 0;
        //    decimal totalDiscAmt = 0;
        //    decimal totalTaxable = 0;
        //    decimal totalPayable = 0;

        //    decimal amt = 0, taxAmt = 0, discAmt = 0, taxable = 0, payable = 0;

        //    foreach (ListViewItem item in lvwBarcode.Items)
        //    {
        //        // Parse values
        //        decimal.TryParse(item.SubItems[7].Text, out amt);        // Amount
        //        decimal.TryParse(item.SubItems[9].Text, out discAmt);    // Discount Amount
        //        decimal.TryParse(item.SubItems[10].Text, out taxable);   // Taxable
        //        decimal.TryParse(item.SubItems[12].Text, out taxAmt);    // Tax Amount
        //        decimal.TryParse(item.SubItems[13].Text, out payable);   // Payable

        //        string status = item.SubItems[14].Text.Trim().ToLower(); // Get status (e.g., "sale" or "return")

        //        if (status == "return")
        //        {
        //            // Make values negative for returns
        //            amt *= -1;
        //            discAmt *= -1;
        //            taxable *= -1;
        //            taxAmt *= -1;
        //            payable *= -1;
        //        }

        //        // Accumulate
        //        totalAmount += amt;
        //        totalDiscAmt += discAmt;
        //        totalTaxable += taxable;
        //        totalTaxAmt += taxAmt;
        //        totalPayable += payable;
        //    }

        //    // Assign to the corresponding textbox controls
        //    txtTotAmt.Text = totalAmount.ToString("0.00");
        //    txtTotDiscount.Text = totalDiscAmt.ToString("0.00");
        //    txtTotTaxable.Text = totalTaxable.ToString("0.00");
        //    txtTotTax.Text = totalTaxAmt.ToString("0.00");
        //    txtTotPayable.Text = totalPayable.ToString("0.00");

        //    txtTotNetAmt.Enabled = true;
        //    txtTotNetAmt.ReadOnly = false;
        //    txtTotNetAmt.Text = totalPayable.ToString("0.00");
        //    txtTotNetAmt.ForeColor = Color.Red;
        //    txtTotNetAmt.BackColor = Color.White;

        //    txtCash.Text = totalPayable.ToString("0.00");
        //}

        private static decimal ParseDecimal(string value)
        {
            decimal result;
            return decimal.TryParse(value, out result) ? result : 0;
        }

        private bool BarcodeAlreadyInList(string barcode, ListViewItem excludedItem = null)
        {
            string value = barcode == null ? string.Empty : barcode.Trim();

            if (value.Length == 0 || string.Equals(value, "NON-CODED", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            foreach (ListViewItem item in lvwBarcode.Items)
            {
                if (item == excludedItem)
                {
                    continue;
                }

                if (string.Equals(SubItemText(item, 1).Trim(), value, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void ShowDuplicateBarcodeWarning()
        {
            MessageBox.Show("This barcode has already been added.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static string SubItemText(ListViewItem item, int index)
        {
            return item != null && item.SubItems.Count > index ? item.SubItems[index].Text : "0";
        }

        private static decimal LineSign(ListViewItem item)
        {
            return string.Equals(SubItemText(item, 14).Trim(), "return", StringComparison.OrdinalIgnoreCase) ? -1 : 1;
        }

        public void CalculateTotals()
        {
            if (isLoadingSale)
            {
                return;
            }

            decimal totalAmount = 0;
            decimal totalItemDiscount = 0;
            decimal subTotal = 0;
            decimal totalTaxable = 0;
            decimal totalTax = 0;
            decimal totalPayable = 0;

            List<decimal> lineSubTotals = new List<decimal>();

            foreach (ListViewItem item in lvwBarcode.Items)
            {
                decimal amount = ParseDecimal(SubItemText(item, 7));
                decimal itemDiscount = ParseDecimal(SubItemText(item, 9));
                decimal sign = LineSign(item);
                decimal lineSubTotal = (amount - itemDiscount) * sign;

                lineSubTotals.Add(lineSubTotal);

                totalAmount += amount * sign;
                totalItemDiscount += itemDiscount * sign;
                subTotal += lineSubTotal;
            }

            decimal billDiscountPercent = ParseDecimal(txtBillDiscPer.Text);
            if (billDiscountPercent < 0 || billDiscountPercent > 100 || subTotal <= 0)
            {
                billDiscountPercent = 0;
            }

            decimal billDiscountAmount = Math.Round(subTotal * billDiscountPercent / 100, 2, MidpointRounding.AwayFromZero);
            decimal allocatedBillDiscount = 0;
            int rowIndex = 0;

            foreach (ListViewItem item in lvwBarcode.Items)
            {
                decimal lineBillDiscount = 0;
                if (billDiscountAmount != 0 && subTotal != 0)
                {
                    if (rowIndex == lvwBarcode.Items.Count - 1)
                    {
                        lineBillDiscount = billDiscountAmount - allocatedBillDiscount;
                    }
                    else
                    {
                        lineBillDiscount = Math.Round(billDiscountAmount * lineSubTotals[rowIndex] / subTotal, 2, MidpointRounding.AwayFromZero);
                    }
                }

                allocatedBillDiscount += lineBillDiscount;

                decimal lineNetInclusive = lineSubTotals[rowIndex] - lineBillDiscount;
                decimal taxPercent = ParseDecimal(SubItemText(item, 11));
                decimal lineTaxable = taxPercent > 0 ? lineNetInclusive / (1 + (taxPercent / 100)) : lineNetInclusive;
                decimal lineTax = lineNetInclusive - lineTaxable;

                item.SubItems[10].Text = Math.Abs(lineTaxable).ToString("0.00");
                item.SubItems[12].Text = Math.Abs(lineTax).ToString("0.00");
                item.SubItems[13].Text = Math.Abs(lineNetInclusive).ToString("0.00");

                totalTaxable += lineTaxable;
                totalTax += lineTax;
                totalPayable += lineNetInclusive;
                rowIndex++;
            }

            decimal roundedValue = Math.Round(totalPayable, 0, MidpointRounding.AwayFromZero);
            decimal roundOff = roundedValue - totalPayable;
            decimal finalNet = totalPayable + roundOff;

            txtTotAmt.Text = totalAmount.ToString("0.00");
            txtTotDiscount.Text = totalItemDiscount.ToString("0.00");
            txtSubTotal.Text = subTotal.ToString("0.00");
            txtBillDiscAmt.Text = billDiscountAmount.ToString("0.00");
            txtTotalDiscAmt.Text = (totalItemDiscount + billDiscountAmount).ToString("0.00");
            txtTotTaxable.Text = totalTaxable.ToString("0.00");
            txtTotTax.Text = totalTax.ToString("0.00");
            txtRoundOff.Text = roundOff.ToString("+0.00;-0.00");
            txtTotPayable.Text = finalNet.ToString("0.00");
            txtTotNetAmt.Text = finalNet.ToString("0.00");
            txtTotNetAmt.ForeColor = Color.Red;
            txtTotNetAmt.BackColor = Color.White;
            txtTotNetAmt.ReadOnly = true;
            txtCash.Text = finalNet.ToString("0.00");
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
            txtBarcode.Text = "";
            txtItem.Text = "";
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
            txtSubTotal.Text = "";
            txtBillDiscPer.Text = "0.00";
            txtBillDiscAmt.Text = "";
            txtTotalDiscAmt.Text = "";
            txtTotNetAmt.Text = "";
            txtTotTax.Text = "";
            txtTotTaxable.Text = "";
            txtTotPayable.Text = "";
            txtRoundOff.Text = "";
            txtCash.Clear();
        }

        private void Resetfields()
        {
            txtQty.Clear();
            txtRate.Clear();
            txtAmt.Clear();         // Instead of 0.00
            txtDiscPer.Text = "";
            txtDiscAmt.Text = "";
            txtBarcode.Text = "";
            txtItem.Text = "";
            txtCategory.Text = "";
            txtSize.Text = "";
            txtTaxable.Text = "";
            txtTaxPer.Text = "";
            txtTaxAmt.Text = "";
            txtPayable.Text = "";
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

        private void SetFieldsEditable(bool isEditable)
        {
            txtItem.ReadOnly = !isEditable;
            txtCategory.ReadOnly = !isEditable;
            txtSize.ReadOnly = !isEditable;
            txtQty.ReadOnly = !isEditable;
            txtRate.ReadOnly = !isEditable;
            txtAmt.ReadOnly = !isEditable;
            txtDiscPer.ReadOnly = !isEditable;
            txtDiscAmt.ReadOnly = !isEditable;
            txtTaxable.ReadOnly = !isEditable;
            txtTaxPer.ReadOnly = !isEditable;
            txtPayable.ReadOnly = !isEditable;

            //btnAdd.Enabled = isEditable; // disable "Add" if sold
        }


        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarcode.Text == "")
                {
                    MessageBox.Show("Please enter or scan the barcode", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarcode.Focus();
                    return;
                }
                txtDiscPer.Focus();
            }
        }

        private void txtDiscPer_TextChanged(object sender, EventArgs e)
        {
            CalculateAmounts();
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
                btnAdd.Focus();
            }
        }

        private void txtDiscAmt_TextChanged(object sender, EventArgs e)
        {
            CalculateAmounts();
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

        private void txtBillDiscPer_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtDiscPer_KeyPress(sender, e);
        }

        private void txtBillDiscPer_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt == null)
            {
                return;
            }

            decimal discount;
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = "0.00";
            }
            else if (decimal.TryParse(txt.Text, out discount))
            {
                if (discount < 0 || discount > 100)
                {
                    MessageBox.Show("Bill discount must be between 0 and 100.", "Invalid Discount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt.Text = "0.00";
                    txt.Focus();
                }
                else
                {
                    txt.Text = discount.ToString("0.00");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric bill discount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Text = "0.00";
                txt.Focus();
            }
        }

        private void txtBillDiscPer_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingSale)
            {
                return;
            }

            CalculateTotals();
            UpdateCashAmount();
        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txtBarcode.SelectionStart;
            txtBarcode.Text = txtBarcode.Text.ToUpper();
            txtBarcode.SelectionStart = selectionStart; // Preserve cursor position
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) ||
        string.IsNullOrWhiteSpace(txtItem.Text) ||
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

            // Step 1: Fetch BAR_STATUS from DB based on Barcode
            string barStatus = "";
            string statusDisplay = ""; // This will be Sale or Return

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT BAR_STATUS FROM GP_BARCODE WHERE BAR_CODE = @barcode";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text.Trim());
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            barStatus = reader["BAR_STATUS"].ToString().ToLower();

                            if (barStatus == "available")
                                statusDisplay = "Sale";
                            else if (barStatus == "sale")
                                statusDisplay = "Return";
                            else
                                statusDisplay = "Unknown";
                        }
                    }
                }
            }

            if (lvwBarcode.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwBarcode.SelectedItems[0];

                // Update existing row
                item.SubItems[1].Text = txtBarcode.Text;
                item.SubItems[2].Text = txtItem.Text;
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

                if (item.SubItems.Count > 14)
                    item.SubItems[14].Text = statusDisplay;
                else
                    item.SubItems.Add(statusDisplay); // Add if missing
            }
            else
            {
                if (BarcodeAlreadyInList(txtBarcode.Text))
                {
                    ShowDuplicateBarcodeWarning();
                    txtBarcode.Focus();
                    txtBarcode.SelectAll();
                    return;
                }

                // New entry
                int serialNo = lvwBarcode.Items.Count + 1;

                ListViewItem item = new ListViewItem(serialNo.ToString()); // 0
                item.SubItems.Add(txtBarcode.Text);     // 1
                item.SubItems.Add(txtItem.Text);        // 2
                item.SubItems.Add(txtCategory.Text);    // 3
                item.SubItems.Add(txtSize.Text);        // 4
                item.SubItems.Add(txtQty.Text);         // 5
                item.SubItems.Add(txtRate.Text);        // 6
                item.SubItems.Add(txtAmt.Text);         // 7
                item.SubItems.Add(txtDiscPer.Text);     // 8
                item.SubItems.Add(txtDiscAmt.Text);     // 9
                item.SubItems.Add(txtTaxable.Text);     // 10
                item.SubItems.Add(txtTaxPer.Text);      // 11
                item.SubItems.Add(txtTaxAmt.Text);      // 12
                item.SubItems.Add(txtPayable.Text);     // 13
                item.SubItems.Add(statusDisplay);       // 14 (Status)

                lvwBarcode.Items.Add(item);
            }

            Resetfields();
            CalculateTotals();
            txtBarcode.Focus();
            txtUPI.Clear();
            txtCard.Clear();
            txtUPI.Text = "0.00";
            txtCard.Text = "0.00";
            cmbUPI.SelectedIndex = -1;
            cmbCard.SelectedIndex = -1;
            chkUPI.Checked = false;
            chkCard.Checked = false;
        }

        private void lvwBarcode_DoubleClick(object sender, EventArgs e)
        {
            if (lvwBarcode.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lvwBarcode.SelectedItems[0];

                //// Check if the row is Non-Coded
                //if (selectedItem.SubItems[1].Text == "--Non-Coded--")
                //{
                //    // Open Non_CodedSale form
                //    Non_CodedSale nonCodedForm = new Non_CodedSale();

                //    // Pass data to the form (populate fields via properties)
                //    nonCodedForm.Barcode = selectedItem.SubItems[1].Text;
                //    nonCodedForm.ItemName = selectedItem.SubItems[2].Text;
                //    nonCodedForm.Category = selectedItem.SubItems[3].Text;
                //    nonCodedForm.Size = selectedItem.SubItems[4].Text;
                //    nonCodedForm.Qty = selectedItem.SubItems[5].Text;
                //    nonCodedForm.Rate = selectedItem.SubItems[6].Text;
                //    nonCodedForm.Amount = selectedItem.SubItems[7].Text;
                //    nonCodedForm.DiscPer = selectedItem.SubItems[8].Text;
                //    nonCodedForm.DiscAmt = selectedItem.SubItems[9].Text;
                //    nonCodedForm.Taxable = selectedItem.SubItems[10].Text;
                //    nonCodedForm.TaxPer = selectedItem.SubItems[11].Text;
                //    nonCodedForm.TaxAmt = selectedItem.SubItems[12].Text;
                //    nonCodedForm.Payable = selectedItem.SubItems[13].Text;

                //    nonCodedForm.ShowDialog(); // Open as modal
                //}
                if (selectedItem.SubItems[1].Text == "Non-Coded")
                {
                    Non_CodedSale nonCodedForm = new Non_CodedSale();

                    // ✅ Pass the selected item
                    nonCodedForm.EditItem = selectedItem;

                    // Pass values
                    nonCodedForm.Barcode = selectedItem.SubItems[1].Text;
                    nonCodedForm.ItemName = selectedItem.SubItems[2].Text;
                    nonCodedForm.Category = selectedItem.SubItems[3].Text;
                    nonCodedForm.Size = selectedItem.SubItems[4].Text;
                    nonCodedForm.Qty = selectedItem.SubItems[5].Text;
                    nonCodedForm.Rate = selectedItem.SubItems[6].Text;
                    nonCodedForm.Amount = selectedItem.SubItems[7].Text;
                    nonCodedForm.DiscPer = selectedItem.SubItems[8].Text;
                    nonCodedForm.DiscAmt = selectedItem.SubItems[9].Text;
                    nonCodedForm.Taxable = selectedItem.SubItems[10].Text;
                    nonCodedForm.TaxPer = selectedItem.SubItems[11].Text;
                    nonCodedForm.TaxAmt = selectedItem.SubItems[12].Text;
                    nonCodedForm.Payable = selectedItem.SubItems[13].Text;

                    nonCodedForm.ShowDialog();
                }
                else
                {
                    // For coded items → Just populate main form fields
                    txtBarcode.Text = selectedItem.SubItems[1].Text;
                    txtItem.Text = selectedItem.SubItems[2].Text;
                    txtCategory.Text = selectedItem.SubItems[3].Text;
                    txtSize.Text = selectedItem.SubItems[4].Text;
                    txtQty.Text = selectedItem.SubItems[5].Text;
                    txtRate.Text = selectedItem.SubItems[6].Text;
                    txtAmt.Text = selectedItem.SubItems[7].Text;
                    txtDiscPer.Text = selectedItem.SubItems[8].Text;
                    txtDiscAmt.Text = selectedItem.SubItems[9].Text;
                    txtTaxable.Text = selectedItem.SubItems[10].Text;
                    txtTaxPer.Text = selectedItem.SubItems[11].Text;
                    txtTaxAmt.Text = selectedItem.SubItems[12].Text;
                    txtPayable.Text = selectedItem.SubItems[13].Text;
                }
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

        private string GenerateVoucherNumber()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string activeFyr = "";
            string prefix = "RSL/";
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
                        MAX(CAST(SUBSTRING(SL_VHR, LEN(@prefix) + 1, LEN(SL_VHR)) AS INT)), 0
                    )
                    FROM GP_SALE
                    WHERE SL_VHR LIKE @prefix + '%'";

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

            if (txtMob.Text=="")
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
WHERE FYR_ID = @FYR_ID
AND @SaleDate BETWEEN FYR_START AND FYR_END 
AND FYR_STATUS = 'active'", conn);

                checkFyCmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);
                checkFyCmd.Parameters.AddWithValue("@SaleDate", dtpDate.Value);

                int count = (int)checkFyCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("The selected sale date does not fall within the active financial year.\nPlease check the date or update the financial year settings.",
                                    "Date Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string voucherNumber = txtVhr.Text.Trim();
                int slId = 0;

                SqlCommand checkCmd = new SqlCommand("SELECT SL_ID FROM GP_SALE WHERE SL_VHR = @SL_VHR", conn);
                checkCmd.Parameters.AddWithValue("@SL_VHR", voucherNumber);
                object result = checkCmd.ExecuteScalar();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        if (result != null)
                        {
                            slId = Convert.ToInt32(result);

                            DataTable oldDetails = new DataTable();
                            using (SqlCommand oldDetailsCmd = new SqlCommand("SELECT SLD_BARCODE, SLD_SALETYPE FROM GP_SALEDETAILS WHERE SL_ID = @SL_ID", conn, transaction))
                            {
                                oldDetailsCmd.Parameters.AddWithValue("@SL_ID", slId);
                                using (SqlDataAdapter oldDetailsAdapter = new SqlDataAdapter(oldDetailsCmd))
                                {
                                    oldDetailsAdapter.Fill(oldDetails);
                                }
                            }

                            using (SqlCommand updateCmd = new SqlCommand(@"
                UPDATE GP_SALE
                SET SL_DATE = @SL_DATE,
                    SL_MOB = @SL_MOB,
                    SL_CUSTNAME = @SL_CUSTNAME,
                    SL_ADDRESS = @SL_ADDRESS,
                    SL_TOTAMT = @SL_TOTAMT,
                    SL_TOTDISC = @SL_TOTDISC,
                    SL_BILL_DISCPER = @SL_BILL_DISCPER,
                    SL_BILL_DISAMT = @SL_BILL_DISAMT,
                    SL_TOTTAXABLE = @SL_TOTTAXABLE,
                    SL_TOTTAX = @SL_TOTTAX,
                    SL_TOTPAYABLE = @SL_TOTPAYABLE,
                    SL_ROUNDOFF = @SL_ROUNDOFF,
                    SL_CASH = @SL_CASH,
                    SL_UPI = @SL_UPI,
                    SL_CARD = @SL_CARD,
                    SL_UPI_SPCFN = @SL_UPI_SPCFN,
                    SL_CARD_SPCFN = @SL_CARD_SPCFN,
                    FYR_ID = @FYR_ID
                    WHERE SL_ID = @SL_ID", conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@SL_DATE", dtpDate.Value);
                                updateCmd.Parameters.AddWithValue("@SL_MOB", txtMob.Text);
                                updateCmd.Parameters.AddWithValue("@SL_CUSTNAME", txtName.Text);
                                updateCmd.Parameters.AddWithValue("@SL_ADDRESS", txtAddress.Text);
                                updateCmd.Parameters.AddWithValue("@SL_TOTAMT", ParseDecimal(txtTotAmt.Text));
                                updateCmd.Parameters.AddWithValue("@SL_TOTDISC", ParseDecimal(txtTotDiscount.Text));
                                updateCmd.Parameters.AddWithValue("@SL_BILL_DISCPER", ParseDecimal(txtBillDiscPer.Text));
                                updateCmd.Parameters.AddWithValue("@SL_BILL_DISAMT", ParseDecimal(txtBillDiscAmt.Text));
                                updateCmd.Parameters.AddWithValue("@SL_TOTTAXABLE", ParseDecimal(txtTotTaxable.Text));
                                updateCmd.Parameters.AddWithValue("@SL_TOTTAX", ParseDecimal(txtTotTax.Text));
                                updateCmd.Parameters.AddWithValue("@SL_TOTPAYABLE", ParseDecimal(txtTotPayable.Text));
                                updateCmd.Parameters.AddWithValue("@SL_ROUNDOFF", ParseDecimal(txtRoundOff.Text));
                                updateCmd.Parameters.AddWithValue("@SL_CASH", ParseDecimal(txtCash.Text));
                                updateCmd.Parameters.AddWithValue("@SL_UPI", ParseDecimal(txtUPI.Text));
                                updateCmd.Parameters.AddWithValue("@SL_CARD", ParseDecimal(txtCard.Text));
                                updateCmd.Parameters.AddWithValue("@SL_UPI_SPCFN", cmbUPI.Text);
                                updateCmd.Parameters.AddWithValue("@SL_CARD_SPCFN", cmbCard.Text);
                                updateCmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);
                                updateCmd.Parameters.AddWithValue("@SL_ID", slId);
                                updateCmd.ExecuteNonQuery();
                            }

                            using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM GP_SALEDETAILS WHERE SL_ID = @SL_ID", conn, transaction))
                            {
                                deleteCmd.Parameters.AddWithValue("@SL_ID", slId);
                                deleteCmd.ExecuteNonQuery();
                            }

                            foreach (DataRow oldRow in oldDetails.Rows)
                            {
                                string barcode = oldRow["SLD_BARCODE"].ToString();
                                string oldSaleType = oldRow["SLD_SALETYPE"].ToString().Trim().ToUpper();
                                string restoredStatus = oldSaleType == "RETURN" ? "SALE" : "Available";

                                using (SqlCommand restoreCmd = new SqlCommand("UPDATE GP_BARCODE SET BAR_STATUS = @BAR_STATUS WHERE BAR_CODE = @BARCODE", conn, transaction))
                                {
                                    restoreCmd.Parameters.AddWithValue("@BAR_STATUS", restoredStatus);
                                    restoreCmd.Parameters.AddWithValue("@BARCODE", barcode);
                                    restoreCmd.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            voucherNumber = GenerateVoucherNumber();

                            using (SqlCommand cmd = new SqlCommand("sp_InsertSale", conn, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.AddWithValue("@SL_VHR", voucherNumber);
                                cmd.Parameters.AddWithValue("@SL_DATE", dtpDate.Value);
                                cmd.Parameters.AddWithValue("@SL_MOB", txtMob.Text);
                                cmd.Parameters.AddWithValue("@SL_CUSTNAME", txtName.Text);
                                cmd.Parameters.AddWithValue("@SL_ADDRESS", txtAddress.Text);
                                cmd.Parameters.AddWithValue("@SL_TOTAMT", ParseDecimal(txtTotAmt.Text));
                                cmd.Parameters.AddWithValue("@SL_TOTDISC", ParseDecimal(txtTotDiscount.Text));
                                cmd.Parameters.AddWithValue("@SL_BILL_DISCPER", ParseDecimal(txtBillDiscPer.Text));
                                cmd.Parameters.AddWithValue("@SL_BILL_DISAMT", ParseDecimal(txtBillDiscAmt.Text));
                                cmd.Parameters.AddWithValue("@SL_TOTTAXABLE", ParseDecimal(txtTotTaxable.Text));
                                cmd.Parameters.AddWithValue("@SL_TOTTAX", ParseDecimal(txtTotTax.Text));
                                cmd.Parameters.AddWithValue("@SL_TOTPAYABLE", ParseDecimal(txtTotPayable.Text));
                                cmd.Parameters.AddWithValue("@SL_ROUNDOFF", ParseDecimal(txtRoundOff.Text));
                                cmd.Parameters.AddWithValue("@SL_CASH", ParseDecimal(txtCash.Text));
                                cmd.Parameters.AddWithValue("@SL_UPI", ParseDecimal(txtUPI.Text));
                                cmd.Parameters.AddWithValue("@SL_CARD", ParseDecimal(txtCard.Text));
                                cmd.Parameters.AddWithValue("@SL_UPI_SPCFN", cmbUPI.Text);
                                cmd.Parameters.AddWithValue("@SL_CARD_SPCFN", cmbCard.Text);
                                cmd.Parameters.AddWithValue("@SL_STATUS", "SALE");
                                cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                                SqlParameter purIdParam = new SqlParameter("@NEW_SL_ID", SqlDbType.Int);
                                purIdParam.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(purIdParam);

                                cmd.ExecuteNonQuery();
                                slId = Convert.ToInt32(purIdParam.Value);
                            }
                        }

                        foreach (ListViewItem item in lvwBarcode.Items)
                        {
                            string barcode = item.SubItems[1].Text;
                            string saletype = item.SubItems[14].Text.Trim().ToUpper();

                            using (SqlCommand detailCmd = new SqlCommand("sp_Insert_SaleDetails", conn, transaction))
                            {
                                detailCmd.CommandType = CommandType.StoredProcedure;

                                detailCmd.Parameters.AddWithValue("@SL_ID", slId);
                                detailCmd.Parameters.AddWithValue("@SLD_BARCODE", barcode);
                                detailCmd.Parameters.AddWithValue("@SLD_ITEM", item.SubItems[2].Text);
                                detailCmd.Parameters.AddWithValue("@SLD_CTG", item.SubItems[3].Text);
                                detailCmd.Parameters.AddWithValue("@SLD_SIZE", item.SubItems[4].Text);
                                detailCmd.Parameters.AddWithValue("@SLD_QTY", item.SubItems[5].Text);
                                detailCmd.Parameters.AddWithValue("@SLD_RATE", Convert.ToDecimal(item.SubItems[6].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_AMT", Convert.ToDecimal(item.SubItems[7].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_DISPER", Convert.ToDecimal(item.SubItems[8].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_DISAMT", Convert.ToDecimal(item.SubItems[9].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_TAXABLE", Convert.ToDecimal(item.SubItems[10].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_TAXPER", Convert.ToDecimal(item.SubItems[11].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_TAXAMT", Convert.ToDecimal(item.SubItems[12].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_PAYABLE", Convert.ToDecimal(item.SubItems[13].Text));
                                detailCmd.Parameters.AddWithValue("@SLD_SALETYPE", saletype);

                                detailCmd.ExecuteNonQuery();
                            }

                            string barStatus = (saletype == "RETURN") ? "Available" : "SALE";

                            using (SqlCommand updateCmd = new SqlCommand("UPDATE GP_BARCODE SET BAR_STATUS = @BAR_STATUS WHERE BAR_CODE = @BARCODE", conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@BAR_STATUS", barStatus);
                                updateCmd.Parameters.AddWithValue("@BARCODE", barcode);
                                updateCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        if (transaction.Connection != null)
                        {
                            transaction.Rollback();
                        }
                        MessageBox.Show("Error while saving sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                txtVhr.Text = voucherNumber;
                LoadSaleDetails(voucherNumber);

                MessageBox.Show("Sale " + (result != null ? "Updated" : "Saved") + " with Voucher No: " + voucherNumber,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnSave.Enabled = false;
                btnEdit.Enabled = true;
                Fielddisable();
            }
        }

        private void Fielddisable()
        {
            Common.EnableControl(new Control[] { txtMob, txtName, txtAddress, txtBarcode, txtItem, txtCategory, txtQty, txtRate, txtAmt, txtDiscPer, txtDiscAmt, txtSize, txtTaxPer, txtTaxAmt,
            txtTaxable, txtPayable, txtCard, txtUPI, chkCard, chkUPI, cmbCard, cmbUPI, txtTotNetAmt, txtBillDiscPer, lvwBarcode, btnAdd, btnReset, btnSave }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] {txtMob, txtName, txtAddress, txtBarcode, txtItem, txtCategory, txtQty, txtRate, txtAmt, txtDiscPer, txtDiscAmt, txtSize, txtTaxPer, txtTaxAmt,
            txtTaxable, txtPayable, txtCard, txtUPI, chkCard, chkUPI, cmbCard, cmbUPI, txtTotNetAmt, txtBillDiscPer, lvwBarcode, btnAdd, btnReset, btnSave}, true);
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
            SalePopUp saleForm = new SalePopUp();
            if (saleForm.ShowDialog() == DialogResult.OK)
            {
                LoadSaleDetails(saleForm.SelectedSaleVhr);
                btnPrint.Enabled = true;
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
                //btnNew.Enabled = true;
                Fielddisable();
            }
        }

        private void LoadSaleDetails(string saleVhr)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string headerQuery = @"
SELECT * 
FROM GP_SALE 
WHERE SL_VHR = @vhrno 
AND FYR_ID = @FYR_ID";

            isLoadingSale = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(headerQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@vhrno", saleVhr);
                    cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    int slId = 0;

                    if (reader.Read())
                    {
                        decimal grossAmount = ParseDecimal(reader["SL_TOTAMT"].ToString());
                        decimal itemDiscount = ParseDecimal(reader["SL_TOTDISC"].ToString());
                        decimal billDiscountAmount = ParseDecimal(reader["SL_BILL_DISAMT"].ToString());

                        txtMob.Text = reader["SL_MOB"].ToString();
                        txtName.Text = reader["SL_CUSTNAME"].ToString();
                        txtAddress.Text = reader["SL_ADDRESS"].ToString();
                        txtVhr.Text = reader["SL_VHR"].ToString();
                        dtpDate.Value = Convert.ToDateTime(reader["SL_DATE"]);
                        txtTotAmt.Text = grossAmount.ToString("0.00");
                        txtTotDiscount.Text = itemDiscount.ToString("0.00");
                        txtSubTotal.Text = (grossAmount - itemDiscount).ToString("0.00");
                        txtBillDiscPer.Text = ParseDecimal(reader["SL_BILL_DISCPER"].ToString()).ToString("0.00");
                        txtBillDiscAmt.Text = billDiscountAmount.ToString("0.00");
                        txtTotalDiscAmt.Text = (itemDiscount + billDiscountAmount).ToString("0.00");
                        txtTotTaxable.Text = reader["SL_TOTTAXABLE"].ToString();
                        txtTotTax.Text = reader["SL_TOTTAX"].ToString();
                        txtTotPayable.Text = reader["SL_TOTPAYABLE"].ToString();
                        txtTotNetAmt.Text = reader["SL_TOTPAYABLE"].ToString();
                        txtRoundOff.Text = reader["SL_ROUNDOFF"].ToString();
                        txtCash.Text = reader["SL_CASH"].ToString();
                        txtCard.Text = reader["SL_CARD"].ToString();
                        txtUPI.Text = reader["SL_UPI"].ToString();

                        chkCash.Checked = Convert.ToDecimal(reader["SL_CASH"]) > 0;
                        chkUPI.Checked = Convert.ToDecimal(reader["SL_UPI"]) > 0;
                        chkCard.Checked = Convert.ToDecimal(reader["SL_CARD"]) > 0;

                        EnsureComboValue(cmbUPI, reader["SL_UPI_SPCFN"].ToString());
                        EnsureComboValue(cmbCard, reader["SL_CARD_SPCFN"].ToString());

                        txtTotNetAmt.ForeColor = Color.Red;
                        txtTotNetAmt.BackColor = Color.White;

                        slId = Convert.ToInt32(reader["SL_ID"]);
                    }
                    else
                    {
                        MessageBox.Show("Sale record not found.");
                        return;
                    }

                    reader.Close();

                    string detailQuery = "SELECT * FROM GP_SALEDETAILS WHERE SL_ID = @slid";
                    SqlCommand cmdDetails = new SqlCommand(detailQuery, conn);
                    cmdDetails.Parameters.AddWithValue("@slid", slId);

                    SqlDataAdapter da = new SqlDataAdapter(cmdDetails);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    lvwBarcode.Items.Clear();

                    int sn = 1;

                    foreach (DataRow row in dt.Rows)
                    {
                        ListViewItem item = new ListViewItem(sn.ToString());
                        item.SubItems.Add(row["SLD_BARCODE"].ToString());
                        item.SubItems.Add(row["SLD_ITEM"].ToString());
                        item.SubItems.Add(row["SLD_CTG"].ToString());
                        item.SubItems.Add(row["SLD_SIZE"].ToString());
                        item.SubItems.Add(row["SLD_QTY"].ToString());
                        item.SubItems.Add(row["SLD_RATE"].ToString());
                        item.SubItems.Add(row["SLD_AMT"].ToString());
                        item.SubItems.Add(row["SLD_DISPER"].ToString());
                        item.SubItems.Add(row["SLD_DISAMT"].ToString());
                        item.SubItems.Add(row["SLD_TAXABLE"].ToString());
                        item.SubItems.Add(row["SLD_TAXPER"].ToString());
                        item.SubItems.Add(row["SLD_TAXAMT"].ToString());
                        item.SubItems.Add(row["SLD_PAYABLE"].ToString());
                        item.SubItems.Add(row["SLD_SALETYPE"].ToString());

                        lvwBarcode.Items.Add(item);
                        sn++;
                    }
                }
            }
            finally
            {
                isLoadingSale = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Resetfields();
            txtBarcode.Focus();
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
                MessageBox.Show("Please select a voucher number for printing", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cmp.Name))
            {
                MessageBox.Show("Company details not configured. Please update configuration module.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string filePath = Path.Combine(Path.GetTempPath(), "RetailInvoice.html");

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
                    writer.WriteLine("</div>");

                    writer.WriteLine("<h4 style='margin:2px;'>Tax Invoice</h4>");
                    writer.WriteLine("</div>");

                    writer.WriteLine("<table>");
                    writer.WriteLine("<tr><td><b>Customer:</b> " + txtName.Text + "</td><td><b>Invoice:</b> " + txtVhr.Text + "</td></tr>");
                    writer.WriteLine("<tr><td><b>Mobile No:</b> " + txtMob.Text + "</td><td><b>Date:</b> " + dtpDate.Text + "</td></tr>");
                    writer.WriteLine("</table>");

                    // Items
                    writer.WriteLine("<hr>");
                    writer.WriteLine("<table>");
                    writer.WriteLine("<tr><td><b>Barcode</b></td><td><b>Item</b></td><td><b>Qty</b></td><td><b>Disc(%)</b></td><td><b>Rate</b></td></tr>");

                    foreach (ListViewItem row in lvwBarcode.Items)
                    {
                        if (row == null) continue;

                        string barcode = row.SubItems.Count > 1 ? row.SubItems[1].Text : "0";
                        string item = row.SubItems.Count > 2 ? row.SubItems[2].Text : "";
                        string saleType = row.SubItems.Count > 14 ? row.SubItems[14].Text.Trim().ToUpper() : "";

                        if (saleType == "RETURN")
                        {
                            item += " (Rtn)";
                        }

                        string qty = row.SubItems.Count > 5 ? row.SubItems[5].Text : "0";
                        string disc = row.SubItems.Count > 8 ? row.SubItems[8].Text : "0";
                        string amt = row.SubItems.Count > 6 ? row.SubItems[6].Text : "0";

                        decimal a;
                        decimal amtValue = decimal.TryParse(amt, out a) ? a : 0;

                        writer.WriteLine("<tr>");
                        writer.WriteLine("<td>" + barcode + "</td>");
                        writer.WriteLine("<td>" + item + "</td>");
                        writer.WriteLine("<td>" + qty + "</td>");
                        writer.WriteLine("<td>" + disc + "</td>");
                        writer.WriteLine("<td>" + amtValue.ToString("0.00") + "</td>");
                        writer.WriteLine("</tr>");
                    }

                    writer.WriteLine("</table>");
                    writer.WriteLine("<hr>");

                    decimal grossAmount = ParseDecimal(txtTotAmt.Text);
                    decimal totalDiscount = ParseDecimal(txtTotalDiscAmt.Text);
                    decimal taxable = ParseDecimal(txtTotTaxable.Text);
                    decimal tax = ParseDecimal(txtTotTax.Text);
                    decimal roundOff = ParseDecimal(txtRoundOff.Text);
                    decimal netPayable = ParseDecimal(txtTotPayable.Text);

                    writer.WriteLine("<table style='width:100%; table-layout:fixed; margin-top:6px; font-size:12px;'>");
                    writer.WriteLine("<colgroup><col style='width:33.33%;'><col style='width:33.33%;'><col style='width:33.34%;'></colgroup>");
                    writer.WriteLine("<tr>");
                    writer.WriteLine("<td style='text-align:center;'><b>Gross Amt</b></td>");
                    writer.WriteLine("<td style='text-align:center;'><b>Total Dis.</b></td>");
                    writer.WriteLine("<td style='text-align:center;'><b>Taxable</b></td>");
                    writer.WriteLine("</tr>");
                    writer.WriteLine("<tr>");
                    writer.WriteLine("<td style='text-align:center;'>" + grossAmount.ToString("0.00") + "</td>");
                    writer.WriteLine("<td style='text-align:center;'>" + totalDiscount.ToString("0.00") + "</td>");
                    writer.WriteLine("<td style='text-align:center;'>" + taxable.ToString("0.00") + "</td>");
                    writer.WriteLine("</tr>");
                    writer.WriteLine("<tr>");
                    writer.WriteLine("<td style='text-align:center;'><b>Gst Amt</b></td>");
                    writer.WriteLine("<td style='text-align:center;'><b>Round-Off</b></td>");
                    writer.WriteLine("<td style='text-align:center;'><b>Net Payable</b></td>");
                    writer.WriteLine("</tr>");
                    writer.WriteLine("<tr>");
                    writer.WriteLine("<td style='text-align:center;'>" + tax.ToString("0.00") + "</td>");
                    writer.WriteLine("<td style='text-align:center;'>" + roundOff.ToString("0.00") + "</td>");
                    writer.WriteLine("<td style='text-align:center;'>" + netPayable.ToString("0.00") + "</td>");
                    writer.WriteLine("</tr>");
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

        private void btnNonCoded_Click(object sender, EventArgs e)
        {
            // Create an instance of Non_CodedSale form
            Non_CodedSale nonCodedForm = new Non_CodedSale();

            // Show the Non_CodedSale form
            nonCodedForm.ShowDialog();  // Use ShowDialog() for modal window (user must close it before returning)
            // Or use nonCodedForm.Show(); if you want it non-modal
        }

        public void AddItemToListView(string barcode, string itemName, string category, string size,
                              string qty, string rate, string amount, string discPer,
                              string discAmt, string taxable, string taxPer,
                              string taxAmt, string payable, string status = "Sale")
        {
            if (BarcodeAlreadyInList(barcode))
            {
                ShowDuplicateBarcodeWarning();
                return;
            }

            int serialNo = lvwBarcode.Items.Count + 1;

            ListViewItem item = new ListViewItem(serialNo.ToString()); // Serial No.

            item.SubItems.Add(barcode);
            item.SubItems.Add(itemName);
            item.SubItems.Add(category);
            item.SubItems.Add(size);
            item.SubItems.Add(qty);
            item.SubItems.Add(rate);
            item.SubItems.Add(amount);
            item.SubItems.Add(discPer);
            item.SubItems.Add(discAmt);
            item.SubItems.Add(taxable);
            item.SubItems.Add(taxPer);
            item.SubItems.Add(taxAmt);
            item.SubItems.Add(payable);
            item.SubItems.Add(status);    // ✅ New Status Column

            lvwBarcode.Items.Add(item);

            // 🔽 After adding item, recalculate totals and reset payment fields
            CalculateTotals();
            txtBarcode.Focus();
            txtUPI.Clear();
            txtCard.Clear();
            txtUPI.Text = "0.00";
            txtCard.Text = "0.00";
            cmbUPI.SelectedIndex = -1;
            cmbCard.SelectedIndex = -1;
            chkUPI.Checked = false;
            chkCard.Checked = false;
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
