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
    public partial class PurchaseReport : Form
    {
        public PurchaseReport()
        {
            InitializeComponent();
        }

        private void PurchaseReport_Load(object sender, EventArgs e)
        {
            // Set current date in both DateTimePicker controls
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            //ListView columns
            lvwPurDtls.View = View.Details;
            lvwPurDtls.FullRowSelect = true;
            lvwPurDtls.GridLines = true;

            //lvSalesReport.Columns.Add("S.N", 50, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("DATE", 100, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("VOUCHER NO", 100, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("PARTY NAME", 170, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("PARTY VHR", 90, HorizontalAlignment.Left);
            lvwPurDtls.Columns.Add("QTY", 80, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("AMOUNT", 120, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("DIS AMOUNT", 120, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("GST AMOUNT", 120, HorizontalAlignment.Right);
            lvwPurDtls.Columns.Add("PUR AMOUNT", 120, HorizontalAlignment.Right);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear existing items in ListView
                lvwPurDtls.Items.Clear();

                // Initialize total variables
                decimal totalQty = 0, totalAmount = 0, totalDisAmonut = 0, totalGstAmount = 0, totalPurAmomunt = 0;

                // Get selected date range
                DateTime fromDate = dtpFromDate.Value.Date;
                DateTime toDate = dtpToDate.Value.Date;

                // Database connection string
                string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT PUR_VHR, PUR_DATE, PUR_PARTY, PUR_PTYVHR, PUR_TOTQTY, PUR_TOTAMT, PUR_TOTDISCOUNT, PUR_TOTGST, PUR_TOTPURAMT FROM GP_PURCHASE WHERE PUR_DATE BETWEEN @FromDate AND @ToDate AND FYR_ID = @FYR_ID ORDER BY PUR_DATE ASC", con))
                    {
                        // Add parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);
                        cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Format date (Remove Time)
                                string formattedDate = Convert.ToDateTime(reader["PUR_DATE"]).ToString("dd/MM/yyyy");

                                // Convert values safely
                                decimal qty = Convert.ToDecimal(reader["PUR_TOTQTY"]);
                                decimal amt = Convert.ToDecimal(reader["PUR_TOTAMT"]);
                                decimal disAmt = Convert.ToDecimal(reader["PUR_TOTDISCOUNT"]);
                                decimal gstAmt = Convert.ToDecimal(reader["PUR_TOTGST"]);
                                decimal purAmt = Convert.ToDecimal(reader["PUR_TOTPURAMT"]);

                                // Add to totals
                                totalQty += qty;
                                totalAmount += amt;
                                totalDisAmonut += disAmt;
                                totalGstAmount += gstAmt;
                                totalPurAmomunt += purAmt;

                                // Create ListView item
                                ListViewItem item = new ListViewItem(formattedDate); // Date
                                item.SubItems.Add(reader["PUR_VHR"].ToString()); // Voucher No
                                item.SubItems.Add(reader["PUR_PARTY"].ToString()); // Party Name
                                item.SubItems.Add(reader["PUR_PTYVHR"].ToString()); // Party VHR
                                item.SubItems.Add(qty.ToString()); // Total Amount
                                item.SubItems.Add(amt.ToString("F2")); // CGST
                                item.SubItems.Add(disAmt.ToString("F2")); // SGST
                                item.SubItems.Add(gstAmt.ToString("F2")); // Total Bill Amount
                                item.SubItems.Add(purAmt.ToString("F2")); // Total Bill Amount

                                // Add item to ListView
                                lvwPurDtls.Items.Add(item);
                            }
                        }
                    }
                }

                // Add total row at the end
                ListViewItem totalRow = new ListViewItem("TOTAL");
                totalRow.SubItems.Add(""); // Voucher No (empty)
                totalRow.SubItems.Add(""); // Party Name (empty)
                totalRow.SubItems.Add(""); // Party VHR (empty)
                totalRow.SubItems.Add(totalQty.ToString()); // Total Amount
                totalRow.SubItems.Add(totalAmount.ToString("F2")); // Total CGST
                totalRow.SubItems.Add(totalDisAmonut.ToString("F2")); // Total SGST
                totalRow.SubItems.Add(totalGstAmount.ToString("F2")); // Total Bill Amount
                totalRow.SubItems.Add(totalPurAmomunt.ToString("F2")); // Total Bill Amount
                totalRow.Font = new Font(lvwPurDtls.Font, FontStyle.Bold); // Make total row bold

                // Make total row bold
                totalRow.Font = new Font(lvwPurDtls.Font, FontStyle.Bold);
                totalRow.ForeColor = Color.Blue; // Set text color to blue
                lvwPurDtls.Items.Add(totalRow); // Add total row to ListView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                string filePath = Path.Combine(Path.GetTempPath(), "PurchaseReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Purchase Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");

                    // **Title**
                    streamWriter.WriteLine("<h2 style='text-align: center;'>Purchase Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>From " + fromDate + " TO " + toDate + "</h4>");

                    // **Table Header**
                    streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                    streamWriter.WriteLine("<tr>");
                    streamWriter.WriteLine("<th>Date</th>");
                    streamWriter.WriteLine("<th>Voucher No</th>");
                    streamWriter.WriteLine("<th>Party Name</th>");
                    streamWriter.WriteLine("<th>Party Vhr</th>");
                    streamWriter.WriteLine("<th>Quantity</th>");
                    streamWriter.WriteLine("<th>Amount</th>");
                    streamWriter.WriteLine("<th>Dis Amount</th>");
                    streamWriter.WriteLine("<th>Gst Amount</th>");
                    streamWriter.WriteLine("<th>Pur Amount</th>");
                    streamWriter.WriteLine("</tr>");

                    // **ListView Data**
                    decimal totalAmt = 0, totalQty = 0, totalDisAmt = 0, totalGstAmt = 0, totalPurAmt = 0;

                    foreach (ListViewItem item in lvwPurDtls.Items)
                    {
                        if (item.Text == "TOTAL") continue; // Skip total row

                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>"); // Date
                        streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Invoice No
                        streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>"); // Party Name
                        streamWriter.WriteLine("<td>" + item.SubItems[3].Text + "</td>"); // Party Vhr
                        streamWriter.WriteLine("<td>" + item.SubItems[4].Text + "</td>"); // Quantity
                        streamWriter.WriteLine("<td>" + item.SubItems[5].Text + "</td>"); // Amount
                        streamWriter.WriteLine("<td>" + item.SubItems[6].Text + "</td>"); // Dis Amount
                        streamWriter.WriteLine("<td>" + item.SubItems[7].Text + "</td>"); // Gst Amount
                        streamWriter.WriteLine("<td>" + item.SubItems[8].Text + "</td>"); // Pur Amount
                        streamWriter.WriteLine("</tr>");

                        // Sum up totals
                        totalQty += Convert.ToDecimal(item.SubItems[4].Text);
                        totalAmt += Convert.ToDecimal(item.SubItems[5].Text);
                        totalDisAmt += Convert.ToDecimal(item.SubItems[6].Text);
                        totalGstAmt += Convert.ToDecimal(item.SubItems[7].Text);
                        totalPurAmt += Convert.ToDecimal(item.SubItems[8].Text);
                    }

                    // **Total Row**
                    streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                    streamWriter.WriteLine("<td colspan='4'  style='color: blue;'>TOTAL</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalQty.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalAmt.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalDisAmt.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalGstAmt.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalPurAmt.ToString("N2") + "</td>");
                    streamWriter.WriteLine("</tr>");

                    streamWriter.WriteLine("</table>");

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
    }
}
