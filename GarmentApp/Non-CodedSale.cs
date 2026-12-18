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
    public partial class Non_CodedSale : Form
    {
        public Non_CodedSale()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        public ListViewItem EditItem { get; set; } // to hold selected row

        private void Non_CodedSale_Load(object sender, EventArgs e)
        {
            cmbNoncoded.Items.Insert(0, "Non-Coded");
            cmbNoncoded.SelectedIndex = 0;

            LoadItemName();
            LoadCategoryName();
            LoadSizeName();

            // ✅ Now set values AFTER loading
            if (!string.IsNullOrEmpty(Barcode))
                cmbNoncoded.Text = Barcode;

            if (!string.IsNullOrEmpty(ItemName))
            {
                int itemIndex = cmbItem.FindStringExact(ItemName);
                if (itemIndex >= 0) cmbItem.SelectedIndex = itemIndex;
            }

            if (!string.IsNullOrEmpty(Category))
            {
                int catIndex = cmbCategory.FindStringExact(Category);
                if (catIndex >= 0) cmbCategory.SelectedIndex = catIndex;
            }

            if (!string.IsNullOrEmpty(Size))
            {
                int sizeIndex = cmbSize.FindStringExact(Size);
                if (sizeIndex >= 0) cmbSize.SelectedIndex = sizeIndex;
            }

            txtQty.Text = Qty;
            txtRate.Text = Rate;
            txtAmt.Text = Amount;
            txtDiscPer.Text = DiscPer;
            txtDiscAmt.Text = DiscAmt;
            txtTaxable.Text = Taxable;
            txtTaxPer.Text = TaxPer;
            txtTaxAmt.Text = TaxAmt;
            txtPayable.Text = Payable;

            this.ActiveControl = cmbItem;
        }

        public string Barcode { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Size { get; set; }
        public string Qty { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string DiscPer { get; set; }
        public string DiscAmt { get; set; }
        public string Taxable { get; set; }
        public string TaxPer { get; set; }
        public string TaxAmt { get; set; }
        public string Payable { get; set; }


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
                    cmbItem.Items.Add("-- SELECT ITEM --");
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
                    cmbCategory.Items.Add("-- SELECT CATEGORY --");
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

        private void LoadSizeName()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT SIZE_NAME FROM GP_SIZE WHERE SIZE_NAME IS NOT NULL AND SIZE_NAME <> '' ORDER BY SIZE_NAME";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbSize.Items.Clear(); // Clear existing Category if any
                    cmbSize.Items.Add("-- SELECT SIZE --");
                    while (reader.Read())
                    {
                        string categoryName = reader["SIZE_NAME"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(categoryName))
                        {
                            cmbSize.Items.Add(categoryName);
                        }
                    }

                    if (cmbSize.Items.Count > 0)
                    {
                        cmbSize.SelectedIndex = 0; // Optionally select the first Category
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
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
                txtRate.Focus();
            }
        }

        private void txtRate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtRate.Text == "" || txtRate.Text == "0")
                {
                    MessageBox.Show("Please enter Rate/ Rate can't be zero", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                txtTaxPer.Focus();
            }
        }

        private void txtTaxPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdd.Focus();
            }
        }

        private void CalculateValues()
        {
            // Variables
            decimal qty = 0, rate = 0, amount = 0, discPer = 0, discAmt = 0;
            decimal taxableAmt = 0, taxPer = 0, taxAmt = 0, payable = 0;

            // Parse Qty and Rate
            decimal.TryParse(txtQty.Text, out qty);
            decimal.TryParse(txtRate.Text, out rate);

            // Amount = Qty * Rate
            amount = qty * rate;
            txtAmt.Text = amount.ToString("0.00");

            // Discount
            decimal.TryParse(txtDiscPer.Text, out discPer);
            discAmt = (amount * discPer) / 100;
            txtDiscAmt.Text = discAmt.ToString("0.00");

            // Taxable = Amount - Discount
            taxableAmt = amount - discAmt;
            txtTaxable.Text = taxableAmt.ToString("0.00");

            // Tax
            decimal.TryParse(txtTaxPer.Text, out taxPer);
            taxAmt = (taxableAmt * taxPer) / 100;
            txtTaxAmt.Text = taxAmt.ToString("0.00");

            // Payable = Taxable + Tax
            payable = taxableAmt + taxAmt;
            txtPayable.Text = payable.ToString("0.00");
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            CalculateValues();
        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {
            CalculateValues();
        }

        private void txtDiscPer_TextChanged(object sender, EventArgs e)
        {
            CalculateValues();
        }

        private void txtTaxPer_TextChanged(object sender, EventArgs e)
        {
            CalculateValues();
        }

        private void txtDiscPer_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDiscPer.Text))
                txtDiscPer.Text = "0.00";

            decimal discount;
            if (!string.IsNullOrWhiteSpace(txtDiscPer.Text))
            {
                if (decimal.TryParse(txtDiscPer.Text, out discount))
                {
                    if (discount < 0 || discount > 100)
                    {
                        MessageBox.Show("Discount Percent must be between 0 and 100.", "Invalid Discount percent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDiscPer.Focus();  // keep focus on discount textbox
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric discount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiscPer.Clear();
                    txtDiscPer.Focus();
                }
            }
        }

        private void txtTaxPer_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaxPer.Text))
                txtTaxPer.Text = "0.00";

            decimal gstPer;
            if (!string.IsNullOrWhiteSpace(txtTaxPer.Text))
            {
                if (decimal.TryParse(txtTaxPer.Text, out gstPer))
                {
                    if (gstPer > 100)
                    {
                        MessageBox.Show("GST cannot exceeds 100.", "Invalid GST", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTaxPer.Focus();  // keep focus on discount textbox
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric GST Percent.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTaxPer.Clear();
                    txtTaxPer.Focus();
                }
            }
        }

        private RetailSale FindRetailSalePage()
        {
            Form1 mainForm = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (mainForm != null)
            {
                RetailSale page = mainForm.GetOpenPage<RetailSale>("Retail Sale");
                if (page != null && !page.IsDisposed)
                {
                    return page;
                }
            }

            return Application.OpenForms.OfType<RetailSale>().FirstOrDefault();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //if (cmbItem.SelectedIndex == -1 || cmbItem.Text == "-- SELECT ITEM --" ||
            //    cmbCategory.SelectedIndex == -1 || cmbCategory.Text == "-- SELECT CATEGORY --" ||
            //    cmbSize.SelectedIndex == -1 || cmbSize.Text == "-- SELECT SIZE --" ||
            //    string.IsNullOrWhiteSpace(txtQty.Text) ||
            //    string.IsNullOrWhiteSpace(txtRate.Text) ||
            //    string.IsNullOrWhiteSpace(txtAmt.Text) ||
            //    string.IsNullOrWhiteSpace(txtDiscPer.Text) ||
            //    string.IsNullOrWhiteSpace(txtDiscAmt.Text) ||
            //    string.IsNullOrWhiteSpace(txtTaxable.Text) ||
            //    string.IsNullOrWhiteSpace(txtTaxPer.Text) ||
            //    string.IsNullOrWhiteSpace(txtTaxAmt.Text) ||
            //    string.IsNullOrWhiteSpace(txtPayable.Text))
            //{
            //    MessageBox.Show("Please fill in all required fields before adding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //// Pass data to RetailSale form
            //RetailSale parentForm = (RetailSale)Application.OpenForms["RetailSale"];
            //if (parentForm != null)
            //{
            //    parentForm.AddItemToListView(
            //        cmbNoncoded.Text,
            //        cmbItem.Text,
            //        cmbCategory.Text,
            //        cmbSize.Text,
            //        txtQty.Text,
            //        txtRate.Text,
            //        txtAmt.Text,
            //        txtDiscPer.Text,
            //        txtDiscAmt.Text,
            //        txtTaxable.Text,
            //        txtTaxPer.Text,
            //        txtTaxAmt.Text,
            //        txtPayable.Text,
            //        "Sale"
            //    );
            //}

            //// ✅ Close the Non_CodedSale form after adding
            //this.Close();
            if (cmbItem.SelectedIndex == -1 || cmbItem.Text == "-- SELECT ITEM --" ||
        cmbCategory.SelectedIndex == -1 || cmbCategory.Text == "-- SELECT CATEGORY --" ||
        cmbSize.SelectedIndex == -1 || cmbSize.Text == "-- SELECT SIZE --" ||
        string.IsNullOrWhiteSpace(txtQty.Text) ||
        string.IsNullOrWhiteSpace(txtRate.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RetailSale parentForm = FindRetailSalePage();

            if (parentForm != null)
            {
                // ✅ EDIT MODE
                if (EditItem != null)
                {
                    EditItem.SubItems[1].Text = cmbNoncoded.Text;
                    EditItem.SubItems[2].Text = cmbItem.Text;
                    EditItem.SubItems[3].Text = cmbCategory.Text;
                    EditItem.SubItems[4].Text = cmbSize.Text;
                    EditItem.SubItems[5].Text = txtQty.Text;
                    EditItem.SubItems[6].Text = txtRate.Text;
                    EditItem.SubItems[7].Text = txtAmt.Text;
                    EditItem.SubItems[8].Text = txtDiscPer.Text;
                    EditItem.SubItems[9].Text = txtDiscAmt.Text;
                    EditItem.SubItems[10].Text = txtTaxable.Text;
                    EditItem.SubItems[11].Text = txtTaxPer.Text;
                    EditItem.SubItems[12].Text = txtTaxAmt.Text;
                    EditItem.SubItems[13].Text = txtPayable.Text;

                    // ✅ IMPORTANT: Recalculate totals
                    parentForm.CalculateTotals();
                }
                else
                {
                    // ✅ ADD MODE
                    parentForm.AddItemToListView(
                        cmbNoncoded.Text,
                        cmbItem.Text,
                        cmbCategory.Text,
                        cmbSize.Text,
                        txtQty.Text,
                        txtRate.Text,
                        txtAmt.Text,
                        txtDiscPer.Text,
                        txtDiscAmt.Text,
                        txtTaxable.Text,
                        txtTaxPer.Text,
                        txtTaxAmt.Text,
                        txtPayable.Text,
                        "Sale"
                    );
                }
            }

            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbItem.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            cmbSize.SelectedIndex = 0;
            txtQty.Clear();
            txtRate.Clear();
            txtAmt.Clear();
            txtDiscPer.Clear();
            txtDiscAmt.Clear();
            txtTaxable.Clear();
            txtTaxPer.Clear();
            txtTaxAmt.Clear();
            txtPayable.Clear();
            cmbItem.Focus();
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

    }
}
