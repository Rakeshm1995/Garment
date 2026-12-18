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
    public partial class SaleReport : Form
    {
        public SaleReport()
        {
            InitializeComponent();
        }

        private void SaleReport_Load(object sender, EventArgs e)
        {
            // Set current date in both DateTimePicker controls
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            //ListView columns
            lvwSaleDtls.View = View.Details;
            lvwSaleDtls.FullRowSelect = true;
            lvwSaleDtls.GridLines = true;
            cmbSaleType.SelectedItem = "Retail Sale";

            lvwSaleDtls.Columns.Add("DATE", 90, HorizontalAlignment.Left);//1
            lvwSaleDtls.Columns.Add("INVOICE NO", 90, HorizontalAlignment.Left);//2
            lvwSaleDtls.Columns.Add("CUSTOMER NAME", 170, HorizontalAlignment.Left);//3
            lvwSaleDtls.Columns.Add("AMOUNT", 100, HorizontalAlignment.Right);//4
            lvwSaleDtls.Columns.Add("DISCOUNT AMT", 100, HorizontalAlignment.Right);//5
            lvwSaleDtls.Columns.Add("TAXABLE", 100, HorizontalAlignment.Right);//6
            lvwSaleDtls.Columns.Add("TAX", 100, HorizontalAlignment.Right);//7
            lvwSaleDtls.Columns.Add("PAYABLE", 100, HorizontalAlignment.Right);//8
            lvwSaleDtls.Columns.Add("CASH", 100, HorizontalAlignment.Right);//9
            lvwSaleDtls.Columns.Add("UPI", 100, HorizontalAlignment.Right);//10
            lvwSaleDtls.Columns.Add("CARD", 100, HorizontalAlignment.Right);//11
        }

        private void LoadSaleData(DateTime fromDate, DateTime toDate)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            // Initialize total variables
            decimal totalAmount = 0, totalDisAmount = 0, totalTaxable = 0, totalTax = 0, totalCard = 0, totalUPI = 0, totalPayable = 0, totCash = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query;

                if (cmbSaleType.Text == "Retail Sale")
                {
                    query = @"SELECT SL_DATE, SL_VHR, SL_CUSTNAME, SL_TOTAMT, SL_TOTDISC, SL_TOTTAXABLE, SL_TOTTAX, SL_TOTPAYABLE, SL_CASH, SL_UPI, SL_CARD
                                FROM GP_SALE WHERE SL_DATE BETWEEN @FromDate AND @ToDate AND FYR_ID = @FYR_ID
                         ORDER BY SL_DATE;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);
                        cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        // Clear previous data
                        lvwSaleDtls.Items.Clear();

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(Convert.ToDateTime(reader["SL_DATE"]).ToString("dd/MM/yyyy")); // Date
                            item.SubItems.Add(reader["SL_VHR"].ToString());  // Invoice No
                            item.SubItems.Add(reader["SL_CUSTNAME"].ToString()); // Customer Name

                            decimal amt = Convert.ToDecimal(reader["SL_TOTAMT"]);
                            decimal discAmt = Convert.ToDecimal(reader["SL_TOTDISC"]);
                            decimal taxable = Convert.ToDecimal(reader["SL_TOTTAXABLE"]);
                            decimal tax = Convert.ToDecimal(reader["SL_TOTTAX"]);
                            decimal payable = Convert.ToDecimal(reader["SL_TOTPAYABLE"]);
                            decimal cash = Convert.ToDecimal(reader["SL_CASH"]);
                            decimal upi = Convert.ToDecimal(reader["SL_UPI"]);
                            decimal card = Convert.ToDecimal(reader["SL_CARD"]);

                            // Sum up totals
                            totalAmount += amt;
                            totalDisAmount += discAmt;
                            totalTaxable += taxable;
                            totalTax += tax;
                            totalPayable += payable;
                            totCash += cash;
                            totalUPI += upi;
                            totalCard += card;

                            item.SubItems.Add(amt.ToString("N2")); // Gold Wt
                            item.SubItems.Add(discAmt.ToString("N2")); // Silver Wt
                            item.SubItems.Add(taxable.ToString("N2")); // Stone Wt
                            item.SubItems.Add(tax.ToString("N2")); // MC
                            item.SubItems.Add(payable.ToString("N2")); // Amount
                            item.SubItems.Add(cash.ToString("N2")); // discount
                            item.SubItems.Add(upi.ToString("N2"));
                            item.SubItems.Add(card.ToString("N2"));

                            lvwSaleDtls.Items.Add(item);
                        }
                    }
                }

                else
                {
                    query = @"SELECT BSL_DATE, BSL_VHR, BSL_CUSTNAME, BSL_TOTAMT, BSL_TOTDISC, BSL_TOTTAXABLE, BSL_TOTTAX, BSL_TOTPAYABLE, BSL_CASH, BSL_UPI, BSL_CARD
                                FROM GP_BULK_SALE WHERE BSL_DATE BETWEEN @FromDate AND @ToDate
                         ORDER BY BSL_DATE;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);

                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        // Clear previous data
                        lvwSaleDtls.Items.Clear();

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(Convert.ToDateTime(reader["BSL_DATE"]).ToString("dd/MM/yyyy")); // Date
                            item.SubItems.Add(reader["BSL_VHR"].ToString());  // Invoice No
                            item.SubItems.Add(reader["BSL_CUSTNAME"].ToString()); // Customer Name

                            decimal amt = Convert.ToDecimal(reader["BSL_TOTAMT"]);
                            decimal discAmt = Convert.ToDecimal(reader["BSL_TOTDISC"]);
                            decimal taxable = Convert.ToDecimal(reader["BSL_TOTTAXABLE"]);
                            decimal tax = Convert.ToDecimal(reader["BSL_TOTTAX"]);
                            decimal payable = Convert.ToDecimal(reader["BSL_TOTPAYABLE"]);
                            decimal cash = Convert.ToDecimal(reader["BSL_CASH"]);
                            decimal upi = Convert.ToDecimal(reader["BSL_UPI"]);
                            decimal card = Convert.ToDecimal(reader["BSL_CARD"]);

                            // Sum up totals
                            totalAmount += amt;
                            totalDisAmount += discAmt;
                            totalTaxable += taxable;
                            totalTax += tax;
                            totalPayable += payable;
                            totCash += cash;
                            totalUPI += upi;
                            totalCard += card;

                            item.SubItems.Add(amt.ToString("N2")); // Gold Wt
                            item.SubItems.Add(discAmt.ToString("N2")); // Silver Wt
                            item.SubItems.Add(taxable.ToString("N2")); // Stone Wt
                            item.SubItems.Add(tax.ToString("N2")); // MC
                            item.SubItems.Add(payable.ToString("N2")); // Amount
                            item.SubItems.Add(cash.ToString("N2")); // discount
                            item.SubItems.Add(upi.ToString("N2"));
                            item.SubItems.Add(card.ToString("N2"));

                            lvwSaleDtls.Items.Add(item);
                        }
                    }
                }
            }

            // **Add Total Row**
            ListViewItem totalRow = new ListViewItem("TOTAL");
            totalRow.SubItems.Add("");  // Invoice No (empty)
            totalRow.SubItems.Add("");  // Customer Name (empty)
            totalRow.SubItems.Add(totalAmount.ToString("N2")); // Total Gold Wt
            totalRow.SubItems.Add(totalDisAmount.ToString("N2")); // Total Silver Wt
            totalRow.SubItems.Add(totalTaxable.ToString("N2")); // Total Stone WT
            totalRow.SubItems.Add(totalTax.ToString("N2")); // Total MC
            totalRow.SubItems.Add(totalPayable.ToString("N2")); // Total Amount
            totalRow.SubItems.Add(totCash.ToString("N2")); // Total Dis
            totalRow.SubItems.Add(totalUPI.ToString("N2")); // Total Dis
            totalRow.SubItems.Add(totalCard.ToString("N2"));

            // **Style the Total Row (Bold and Highlight)**
            totalRow.ForeColor = Color.Blue;
            totalRow.Font = new Font(lvwSaleDtls.Font, FontStyle.Bold);

            lvwSaleDtls.Items.Add(totalRow);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            LoadSaleData(dtpFromDate.Value.Date, dtpToDate.Value.Date);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve date range
                string fromDate = dtpFromDate.Value.ToString("dd/MM/yyyy");
                string toDate = dtpToDate.Value.ToString("dd/MM/yyyy");

                // Define file path
                string filePath = Path.Combine(Path.GetTempPath(), "SaleReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Sale Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");

                    // **Title**
                    streamWriter.WriteLine("<h2 style='text-align: center;'>Sale Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>From " + fromDate + " TO " + toDate + "</h4>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>SaleType : " + cmbSaleType.SelectedItem.ToString() + "</h4>");

                    // **Table Header**
                    streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                    streamWriter.WriteLine("<tr>");
                    streamWriter.WriteLine("<th>Date</th>");
                    streamWriter.WriteLine("<th>Voucher No</th>");
                    streamWriter.WriteLine("<th>Customer Name</th>");
                    streamWriter.WriteLine("<th>Amount</th>");
                    streamWriter.WriteLine("<th>Discount Amt</th>");
                    streamWriter.WriteLine("<th>Taxable</th>");
                    streamWriter.WriteLine("<th>Tax</th>");
                    streamWriter.WriteLine("<th>Payable</th>");
                    streamWriter.WriteLine("<th>Cash</th>");
                    streamWriter.WriteLine("<th>Upi</th>");
                    streamWriter.WriteLine("<th>Card</th>");
                    streamWriter.WriteLine("</tr>");

                    // **ListView Data**
                    decimal totalAmount = 0, totalDisAmount = 0, totalTaxable = 0, totalTax = 0, totalCard = 0, totalUPI = 0, totalPayable = 0, totCash = 0;

                    foreach (ListViewItem item in lvwSaleDtls.Items)
                    {
                        if (item.Text == "TOTAL") continue; // Skip total row

                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>"); // Date
                        streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Voucher No                        
                        streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>"); // Customer Name
                        streamWriter.WriteLine("<td>" + item.SubItems[3].Text + "</td>"); // Date
                        streamWriter.WriteLine("<td>" + item.SubItems[4].Text + "</td>"); // Voucher No                        
                        streamWriter.WriteLine("<td>" + item.SubItems[5].Text + "</td>"); // Customer Name
                        streamWriter.WriteLine("<td>" + item.SubItems[6].Text + "</td>"); // Grs Wt
                        streamWriter.WriteLine("<td>" + item.SubItems[7].Text + "</td>"); // Net Wt
                        streamWriter.WriteLine("<td>" + item.SubItems[8].Text + "</td>"); // Net Pure Wt
                        streamWriter.WriteLine("<td>" + item.SubItems[9].Text + "</td>"); // Metal Amt
                        streamWriter.WriteLine("<td>" + item.SubItems[10].Text + "</td>"); // Metal Amt
                        streamWriter.WriteLine("</tr>");

                        // Sum up totals
                        totalAmount += Convert.ToDecimal(item.SubItems[3].Text);
                        totalDisAmount += Convert.ToDecimal(item.SubItems[4].Text);
                        totalTaxable += Convert.ToDecimal(item.SubItems[5].Text);
                        totalTax += Convert.ToDecimal(item.SubItems[6].Text);
                        totalPayable += Convert.ToDecimal(item.SubItems[7].Text);
                        totCash += Convert.ToDecimal(item.SubItems[8].Text);
                        totalUPI += Convert.ToDecimal(item.SubItems[9].Text);
                        totalCard += Convert.ToDecimal(item.SubItems[10].Text);
                    }

                    // **Total Row**
                    streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                    streamWriter.WriteLine("<td colspan='3' style='color: blue;'>Total</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalAmount.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalDisAmount.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalTaxable.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalTax.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalPayable.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totCash.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalUPI.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalCard.ToString("N2") + "</td>");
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
