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
    public partial class SaleTaxReport : Form
    {
        public SaleTaxReport()
        {
            InitializeComponent();
        }

        private void SaleTaxReport_Load(object sender, EventArgs e)
        {
            // Set current date in both DateTimePicker controls
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            //ListView columns
            lvwSaleTax.View = View.Details;
            lvwSaleTax.FullRowSelect = true;
            lvwSaleTax.GridLines = true;
            cmbSaleType.SelectedItem = "Retail Sale";

            lvwSaleTax.Columns.Add("DATE", 90, HorizontalAlignment.Left);
            lvwSaleTax.Columns.Add("VOUCHER NO", 120, HorizontalAlignment.Left);
            lvwSaleTax.Columns.Add("CUSTOMER NAME", 180, HorizontalAlignment.Left);
            lvwSaleTax.Columns.Add("TAXABLE AMOUNT", 120, HorizontalAlignment.Right);
            lvwSaleTax.Columns.Add("TAX AMOUNT", 120, HorizontalAlignment.Right);
            lvwSaleTax.Columns.Add("NET AMOUNT", 120, HorizontalAlignment.Right);
        }

        private void LoadSaleTaxData(DateTime fromDate, DateTime toDate)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            // Initialize total variables
            decimal totalAmt = 0, totalTax = 0, totalPayable = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query;

                if (cmbSaleType.Text == "Retail Sale")
                {
                    query = @"SELECT SL_DATE, SL_VHR, SL_CUSTNAME, SL_TOTTAXABLE, SL_TOTTAX, SL_TOTPAYABLE
                                FROM GP_SALE WHERE SL_DATE BETWEEN @FromDate AND @ToDate AND FYR_ID = @FYR_ID ORDER BY SL_DATE;";


                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);
                        cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        // Clear previous data
                        lvwSaleTax.Items.Clear();

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(Convert.ToDateTime(reader["SL_DATE"]).ToString("dd/MM/yyyy")); // Date
                            item.SubItems.Add(reader["SL_VHR"].ToString());  // Invoice No
                            item.SubItems.Add(reader["SL_CUSTNAME"].ToString()); // Customer Name

                            //decimal goldWt = Convert.ToDecimal(reader["GOLDWT"]);
                            //decimal silverWt = Convert.ToDecimal(reader["SILVERWT"]);                        
                            decimal amount = Convert.ToDecimal(reader["SL_TOTTAXABLE"]);
                            decimal tax = Convert.ToDecimal(reader["SL_TOTTAX"]);
                            decimal payable = Convert.ToDecimal(reader["SL_TOTPAYABLE"]);

                            // Sum up totals
                            totalAmt += amount;
                            totalTax += tax;
                            totalPayable += payable;

                            item.SubItems.Add(amount.ToString("N2")); // Amount
                            item.SubItems.Add(tax.ToString("N2")); // cgst
                            item.SubItems.Add(payable.ToString("N2")); // payable

                            lvwSaleTax.Items.Add(item);
                        }
                    }
                }

                else
                {
                    query = @"SELECT BSL_DATE, BSL_VHR, BSL_CUSTNAME, BSL_TOTTAXABLE, BSL_TOTTAX, BSL_TOTPAYABLE
                                FROM GP_BULK_SALE WHERE BSL_DATE BETWEEN @FromDate AND @ToDate ORDER BY BSL_DATE;";


                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);

                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        // Clear previous data
                        lvwSaleTax.Items.Clear();

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(Convert.ToDateTime(reader["BSL_DATE"]).ToString("dd/MM/yyyy")); // Date
                            item.SubItems.Add(reader["BSL_VHR"].ToString());  // Invoice No
                            item.SubItems.Add(reader["BSL_CUSTNAME"].ToString()); // Customer Name

                            //decimal goldWt = Convert.ToDecimal(reader["GOLDWT"]);
                            //decimal silverWt = Convert.ToDecimal(reader["SILVERWT"]);                        
                            decimal amount = Convert.ToDecimal(reader["BSL_TOTTAXABLE"]);
                            decimal tax = Convert.ToDecimal(reader["BSL_TOTTAX"]);
                            decimal payable = Convert.ToDecimal(reader["BSL_TOTPAYABLE"]);

                            // Sum up totals
                            totalAmt += amount;
                            totalTax += tax;
                            totalPayable += payable;

                            item.SubItems.Add(amount.ToString("N2")); // Amount
                            item.SubItems.Add(tax.ToString("N2")); // cgst
                            item.SubItems.Add(payable.ToString("N2")); // payable

                            lvwSaleTax.Items.Add(item);
                        }
                    }
                }
            }

            // **Add Total Row**
            ListViewItem totalRow = new ListViewItem("TOTAL");
            totalRow.SubItems.Add("");  // Invoice No (empty)
            totalRow.SubItems.Add("");  // Customer Name (empty)
            totalRow.SubItems.Add(totalAmt.ToString("N2")); // Total Amount
            totalRow.SubItems.Add(totalTax.ToString("N2")); // Total CGST
            totalRow.SubItems.Add(totalPayable.ToString("N2")); // Total Payable

            // **Style the Total Row (Bold and Highlight)**
            totalRow.ForeColor = Color.Blue;
            totalRow.Font = new Font(lvwSaleTax.Font, FontStyle.Bold);

            lvwSaleTax.Items.Add(totalRow);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            LoadSaleTaxData(dtpFromDate.Value.Date, dtpToDate.Value.Date);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve date range
                string fromDate = dtpFromDate.Value.ToString("dd/MM/yyyy");
                string toDate = dtpToDate.Value.ToString("dd/MM/yyyy");

                // Define file path
                string filePath = Path.Combine(Path.GetTempPath(), "SaleTaxReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Sale Tax Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");

                    // **Title**
                    streamWriter.WriteLine("<h2 style='text-align: center;'>Sale Tax Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>From " + fromDate + " TO " + toDate + "</h4>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>SaleType : " + cmbSaleType.SelectedItem.ToString() + "</h4>");

                    // **Table Header**
                    streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                    streamWriter.WriteLine("<tr>");
                    streamWriter.WriteLine("<th>Date</th>");
                    streamWriter.WriteLine("<th>Voucher No</th>");
                    streamWriter.WriteLine("<th>Customer Name</th>");
                    streamWriter.WriteLine("<th>Taxable Amount</th>");
                    streamWriter.WriteLine("<th>Tax Amount</th>");
                    streamWriter.WriteLine("<th>Net Payable</th>");
                    streamWriter.WriteLine("</tr>");

                    // **ListView Data**
                    decimal totalAmt = 0, totalTax = 0, totalPayable = 0;

                    foreach (ListViewItem item in lvwSaleTax.Items)
                    {
                        if (item.Text == "TOTAL") continue; // Skip total row

                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>"); // Date
                        streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>"); // Voucher No                        
                        streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>"); // Customer Name
                        streamWriter.WriteLine("<td>" + item.SubItems[3].Text + "</td>"); // Date
                        streamWriter.WriteLine("<td>" + item.SubItems[4].Text + "</td>"); // Voucher No                        
                        streamWriter.WriteLine("<td>" + item.SubItems[5].Text + "</td>"); // Customer Name
                        streamWriter.WriteLine("</tr>");

                        // Sum up totals
                        totalAmt += Convert.ToDecimal(item.SubItems[3].Text);
                        totalTax += Convert.ToDecimal(item.SubItems[4].Text);
                        totalPayable += Convert.ToDecimal(item.SubItems[5].Text);
                    }

                    // **Total Row**
                    streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                    streamWriter.WriteLine("<td colspan='3' style='color: blue;'>Total</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalAmt.ToString("N3") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalTax.ToString("N3") + "</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalPayable.ToString("N2") + "</td>");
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
