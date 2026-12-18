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
    public partial class StockReport : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        public StockReport()
        {
            InitializeComponent();
        }

        private void StockReport_Load(object sender, EventArgs e)
        {
            // Set current date in both DateTimePicker controls
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            rtnGroup.Checked = true;
            rtnAvailable.Checked = true;

            LoadItemFilter();

            //ListView columns
            lvwStock.View = View.Details;
            lvwStock.FullRowSelect = true;
            lvwStock.GridLines = true;
        }

        private void LoadItemFilter()
        {
            cmbItemFilter.Items.Clear();
            cmbItemFilter.Items.Add("ALL");

            string query = "SELECT ITEM_NAME FROM GP_ITEM WHERE ITEM_NAME IS NOT NULL AND LTRIM(RTRIM(ITEM_NAME)) <> '' ORDER BY ITEM_NAME";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string itemName = reader["ITEM_NAME"].ToString().Trim();

                            if (!string.IsNullOrWhiteSpace(itemName) &&
                                !string.Equals(itemName, "ALL", StringComparison.OrdinalIgnoreCase) &&
                                !cmbItemFilter.Items.Contains(itemName))
                            {
                                cmbItemFilter.Items.Add(itemName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbItemFilter.SelectedIndex = 0;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtpFromDate.Value;
            DateTime toDate = dtpToDate.Value;
            bool isGrouped = rtnGroup.Checked; // Check if "Group" is selected
            bool isSale = rtnSale.Checked;
            string itemFilter = cmbItemFilter.SelectedItem == null ? "ALL" : cmbItemFilter.SelectedItem.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (rtnBarcode.Checked)
                    {
                        string query = isGrouped
                            ? "SELECT BAR_DATE, BAR_ITEM, SUM(BAR_QTY) AS PIECES, SUM(BAR_MRP) AS MRP FROM GP_BARCODE WHERE CAST(BAR_DATE AS DATE) BETWEEN @FromDate AND @ToDate AND (@ItemName = 'ALL' OR BAR_ITEM = @ItemName) GROUP BY BAR_DATE, BAR_ITEM ORDER BY BAR_DATE, BAR_ITEM"
                            : "SELECT BAR_CODE, BAR_ITEM, BAR_DATE, BAR_QTY, BAR_MRP FROM GP_BARCODE WHERE CAST(BAR_DATE AS DATE) BETWEEN @FromDate AND @ToDate AND (@ItemName = 'ALL' OR BAR_ITEM = @ItemName) ORDER BY BAR_DATE, BAR_ITEM";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                            cmd.Parameters.AddWithValue("@ToDate", toDate.Date);
                            cmd.Parameters.AddWithValue("@ItemName", itemFilter);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                lvwStock.Items.Clear();
                                lvwStock.Columns.Clear();

                                if (!isGrouped)
                                {
                                    lvwStock.Columns.Add("BARCODE", 120);
                                    lvwStock.Columns.Add("ITEM NAME", 180);
                                    lvwStock.Columns.Add("DATE", 100);
                                }
                                else
                                {
                                    lvwStock.Columns.Add("DATE", 100);
                                    lvwStock.Columns.Add("ITEM NAME", 180);
                                }
                                lvwStock.Columns.Add("PIECES", 80);
                                lvwStock.Columns.Add("MRP", 100);

                                int totalPieces = 0;
                                decimal totalMRP = 0;

                                while (reader.Read())
                                {
                                    ListViewItem item = new ListViewItem();

                                    if (!isGrouped)
                                    {
                                        item.Text = reader["BAR_CODE"].ToString();
                                        item.SubItems.Add(reader["BAR_ITEM"].ToString());
                                        item.SubItems.Add(Convert.ToDateTime(reader["BAR_DATE"]).ToString("dd/MM/yyyy"));
                                        item.SubItems.Add(reader["BAR_QTY"].ToString());
                                        item.SubItems.Add(reader["BAR_MRP"].ToString());

                                        totalPieces += Convert.ToInt32(reader["BAR_QTY"]);
                                        totalMRP += Convert.ToDecimal(reader["BAR_MRP"]);
                                    }
                                    else
                                    {
                                        item.Text = Convert.ToDateTime(reader["BAR_DATE"]).ToString("dd/MM/yyyy");
                                        item.SubItems.Add(reader["BAR_ITEM"].ToString());
                                        item.SubItems.Add(reader["PIECES"].ToString());
                                        item.SubItems.Add(reader["MRP"].ToString());

                                        totalPieces += Convert.ToInt32(reader["PIECES"]);
                                        totalMRP += Convert.ToDecimal(reader["MRP"]);
                                    }
                                    lvwStock.Items.Add(item);
                                }

                                ListViewItem totalRow = new ListViewItem("TOTAL");
                                totalRow.SubItems.Add(""); // Empty ITEM NAME / second column
                                if (!isGrouped) totalRow.SubItems.Add(""); // Empty DATE column (Detail mode has an extra column)
                                totalRow.SubItems.Add(totalPieces.ToString());
                                totalRow.SubItems.Add(totalMRP.ToString("0.00"));

                                totalRow.Font = new Font(lvwStock.Font, FontStyle.Bold);
                                totalRow.ForeColor = Color.Blue;
                                lvwStock.Items.Add(totalRow);
                            }
                        }
                    }
                    else if (rtnSale.Checked == false)
                    {
                        string query = isGrouped
                            ? "SELECT BAR_ITEM, SUM(BAR_QTY) AS PIECES, SUM(BAR_MRP) AS MRP FROM GP_BARCODE WHERE BAR_STATUS NOT IN ('SALE', 'REJECTED') AND (@ItemName = 'ALL' OR BAR_ITEM = @ItemName) GROUP BY BAR_ITEM"
                            // SQL Query for Details Mode
                            : "SELECT BAR_CODE, BAR_ITEM, BAR_QTY, BAR_MRP FROM GP_BARCODE WHERE BAR_STATUS NOT IN ('SALE', 'REJECTED') AND (@ItemName = 'ALL' OR BAR_ITEM = @ItemName)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@FromDate", fromDate);
                            cmd.Parameters.AddWithValue("@ToDate", toDate);
                            cmd.Parameters.AddWithValue("@ItemName", itemFilter);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                lvwStock.Items.Clear(); // Clear previous data
                                lvwStock.Columns.Clear(); // Reset columns

                                // Configure ListView columns dynamically
                                if (!isGrouped)
                                {
                                    lvwStock.Columns.Add("BARCODE", 120);
                                }
                                lvwStock.Columns.Add("ITEM NAME", 180);
                                lvwStock.Columns.Add("PIECES", 80);
                                lvwStock.Columns.Add("MRP", 100);

                                // Variables to hold total values
                                int totalPieces = 0;
                                decimal totalMRP = 0;

                                while (reader.Read())
                                {
                                    ListViewItem item = new ListViewItem();

                                    if (!isGrouped) // Add Barcode column in Details mode
                                    {
                                        item.Text = reader["BAR_CODE"].ToString();
                                        item.SubItems.Add(reader["BAR_ITEM"].ToString());
                                        item.SubItems.Add(reader["BAR_QTY"].ToString());
                                        item.SubItems.Add(reader["BAR_MRP"].ToString());

                                        // Accumulate totals
                                        totalPieces += Convert.ToInt32(reader["BAR_QTY"]);
                                        totalMRP += Convert.ToDecimal(reader["BAR_MRP"]);
                                    }
                                    else // Group mode: No Barcode column
                                    {
                                        item.Text = reader["BAR_ITEM"].ToString();
                                        item.SubItems.Add(reader["PIECES"].ToString());
                                        item.SubItems.Add(reader["MRP"].ToString());

                                        // Accumulate totals
                                        totalPieces += Convert.ToInt32(reader["PIECES"]);
                                        totalMRP += Convert.ToDecimal(reader["MRP"]);
                                    }
                                    lvwStock.Items.Add(item);
                                }

                                // Add total row
                                ListViewItem totalRow = new ListViewItem("TOTAL");
                                if (!isGrouped) totalRow.SubItems.Add(""); // Empty barcode column
                                totalRow.SubItems.Add(totalPieces.ToString());
                                totalRow.SubItems.Add(totalMRP.ToString("0.00"));

                                // Make total row bold
                                totalRow.Font = new Font(lvwStock.Font, FontStyle.Bold);
                                totalRow.ForeColor = Color.Blue; // Set text color to blue
                                lvwStock.Items.Add(totalRow);
                            }
                        }
                    }
                    else
                    {
                        // SQL Query for Group Mode
                        string query = isGrouped
                            ? "SELECT SLD_ITEM, SUM(SLD_QTY) AS SLD_QTY, SUM(SLD_RATE) AS SLD_RATE FROM vw_GP_SALEBARCODE WHERE SLD_SALETYPE = 'SALE' AND SL_DATE BETWEEN @FromDate AND @ToDate AND (@ItemName = 'ALL' OR SLD_ITEM = @ItemName) GROUP BY SLD_ITEM"
                            // SQL Query for Details Mode
                            : "SELECT SLD_BARCODE, SLD_ITEM, SLD_QTY, SLD_RATE FROM vw_GP_SALEBARCODE WHERE SLD_SALETYPE = 'SALE' AND SL_DATE BETWEEN @FromDate AND @ToDate AND (@ItemName = 'ALL' OR SLD_ITEM = @ItemName)";


                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@FromDate", fromDate);
                            cmd.Parameters.AddWithValue("@ToDate", toDate);
                            cmd.Parameters.AddWithValue("@ItemName", itemFilter);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                lvwStock.Items.Clear(); // Clear previous data
                                lvwStock.Columns.Clear(); // Reset columns

                                // Configure ListView columns dynamically
                                if (!isGrouped)
                                {
                                    lvwStock.Columns.Add("BARCODE", 120);
                                }
                                lvwStock.Columns.Add("ITEM NAME", 180);
                                lvwStock.Columns.Add("PIECES", 80);
                                lvwStock.Columns.Add("MRP", 100);

                                // Variables to hold total values
                                int totalPieces = 0;
                                decimal totalMRP = 0;

                                while (reader.Read())
                                {
                                    ListViewItem item = new ListViewItem();

                                    if (!isGrouped) // Add Barcode column in Details mode
                                    {
                                        item.Text = reader["SLD_BARCODE"].ToString();
                                        item.SubItems.Add(reader["SLD_ITEM"].ToString());
                                        item.SubItems.Add(reader["SLD_QTY"].ToString());
                                        item.SubItems.Add(reader["SLD_RATE"].ToString());

                                        // Accumulate totals
                                        totalPieces += Convert.ToInt32(reader["SLD_QTY"]);
                                        totalMRP += Convert.ToDecimal(reader["SLD_RATE"]);
                                    }
                                    else // Group mode: No Barcode column
                                    {
                                        item.Text = reader["SLD_ITEM"].ToString();
                                        item.SubItems.Add(reader["SLD_QTY"].ToString());
                                        item.SubItems.Add(reader["SLD_RATE"].ToString());

                                        // Accumulate totals
                                        totalPieces += Convert.ToInt32(reader["SLD_QTY"]);
                                        totalMRP += Convert.ToDecimal(reader["SLD_RATE"]);
                                    }
                                    lvwStock.Items.Add(item);
                                }

                                // Add total row
                                ListViewItem totalRow = new ListViewItem("TOTAL");
                                if (!isGrouped) totalRow.SubItems.Add(""); // Empty barcode column
                                totalRow.SubItems.Add(totalPieces.ToString());
                                totalRow.SubItems.Add(totalMRP.ToString("0.00"));

                                // Make total row bold
                                totalRow.Font = new Font(lvwStock.Font, FontStyle.Bold);
                                totalRow.ForeColor = Color.Blue; // Set text color to blue
                                lvwStock.Items.Add(totalRow);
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

        private void lvwStock_MouseClick(object sender, MouseEventArgs e)
        {
            if (lvwStock.SelectedItems.Count > 0)
            {
                string selectedBarcode = lvwStock.SelectedItems[0].SubItems[0].Text; // Assuming barcode is in the first column
                Clipboard.SetText(selectedBarcode);
                //MessageBox.Show("Barcode copied: " + selectedBarcode);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve date range
                string fromDate = dtpFromDate.Value.ToString("dd/MM/yyyy");
                string toDate = dtpToDate.Value.ToString("dd/MM/yyyy");

                // Define file path
                string filePath = Path.Combine(Path.GetTempPath(), "StockReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Stock Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");

                    // **Title**
                    streamWriter.WriteLine("<h2 style='text-align: center;'>Stock Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>From " + fromDate + " TO " + toDate + "</h4>");

                    if (rtnBarcode.Checked)
                    {
                        bool isGrouped = !rtnDetails.Checked;

                        streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                        streamWriter.WriteLine("<tr>");
                        if (!isGrouped)
                        {
                            streamWriter.WriteLine("<th>BARCODE</th>");
                        }
                        streamWriter.WriteLine(isGrouped ? "<th>DATE</th>" : "<th>ITEM NAME</th>");
                        streamWriter.WriteLine(isGrouped ? "<th>ITEM NAME</th>" : "<th>DATE</th>");
                        streamWriter.WriteLine("<th>PIECES</th>");
                        streamWriter.WriteLine("<th>MRP</th>");
                        streamWriter.WriteLine("</tr>");

                        decimal totalPieces = 0, totalMRP = 0;

                        foreach (ListViewItem item in lvwStock.Items)
                        {
                            if (item.Text == "TOTAL") continue;

                            int pieceIndex = isGrouped ? 2 : 3;
                            int mrpIndex = isGrouped ? 3 : 4;

                            streamWriter.WriteLine("<tr>");
                            if (!isGrouped)
                            {
                                streamWriter.WriteLine("<td>" + item.Text + "</td>"); // Barcode
                                streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Item Name
                                streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>"); // Date
                            }
                            else
                            {
                                streamWriter.WriteLine("<td>" + item.Text + "</td>"); // Date
                                streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Item Name
                            }
                            streamWriter.WriteLine("<td>" + item.SubItems[pieceIndex].Text + "</td>");
                            streamWriter.WriteLine("<td>" + item.SubItems[mrpIndex].Text + "</td>");
                            streamWriter.WriteLine("</tr>");

                            totalPieces += Convert.ToDecimal(item.SubItems[pieceIndex].Text);
                            totalMRP += Convert.ToDecimal(item.SubItems[mrpIndex].Text);
                        }

                        streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                        streamWriter.WriteLine("<td colspan='" + (isGrouped ? "2" : "3") + "' style='color: blue;'>TOTAL</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalPieces.ToString() + "</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalMRP.ToString("N3") + "</td>");
                        streamWriter.WriteLine("</tr>");

                        streamWriter.WriteLine("</table>");
                    }
                    else if (rtnDetails.Checked == false)
                    {
                        // **Table Header**
                        streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<th>ITEM NAME</th>");
                        streamWriter.WriteLine("<th>PIECES</th>");
                        streamWriter.WriteLine("<th>MRP</th>");
                        streamWriter.WriteLine("</tr>");

                        // **ListView Data**
                        decimal totalPieces = 0, totalMRP = 0;

                        foreach (ListViewItem item in lvwStock.Items)
                        {
                            if (item.Text == "TOTAL") continue; // Skip total row

                            streamWriter.WriteLine("<tr>");
                            streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>"); // Date
                            streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Invoice No
                            streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>"); // Customer Name
                            streamWriter.WriteLine("</tr>");

                            // Sum up totals
                            totalPieces += Convert.ToDecimal(item.SubItems[1].Text);
                            totalMRP += Convert.ToDecimal(item.SubItems[2].Text);
                        }

                        // **Total Row**
                        streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                        streamWriter.WriteLine("<td style='color: blue;'>TOTAL</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalPieces.ToString() + "</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalMRP.ToString("N3") + "</td>");
                        streamWriter.WriteLine("</tr>");

                        streamWriter.WriteLine("</table>");

                    }
                    else
                    {
                        // **Table Header**
                        streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<th>BARCODE</th>");
                        streamWriter.WriteLine("<th>ITEM NAME</th>");
                        streamWriter.WriteLine("<th>PIECES</th>");
                        streamWriter.WriteLine("<th>MRP</th>");
                        streamWriter.WriteLine("</tr>");

                        // **ListView Data**
                        decimal totalPieces = 0, totalMRP = 0;

                        foreach (ListViewItem item in lvwStock.Items)
                        {
                            if (item.Text == "TOTAL") continue; // Skip total row

                            streamWriter.WriteLine("<tr>");
                            streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>"); // Date
                            streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Invoice No
                            streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>"); // Customer Name
                            streamWriter.WriteLine("<td>" + item.SubItems[3].Text + "</td>"); // Contact No
                            streamWriter.WriteLine("</tr>");

                            // Sum up totals
                            totalPieces += Convert.ToDecimal(item.SubItems[2].Text);
                            totalMRP += Convert.ToDecimal(item.SubItems[3].Text);
                        }

                        // **Total Row**
                        streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                        streamWriter.WriteLine("<td colspan='2'  style='color: blue;'>TOTAL</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalPieces.ToString() + "</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalMRP.ToString("N3") + "</td>");
                        streamWriter.WriteLine("</tr>");

                        streamWriter.WriteLine("</table>");
                    }
                    // **Auto Print Script**
                    streamWriter.WriteLine("<script>window.onload = function() { window.print(); }</script>");

                    streamWriter.WriteLine("</body></html>");
                }

                // Open in Google Chrome
                Process.Start("chrome.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
