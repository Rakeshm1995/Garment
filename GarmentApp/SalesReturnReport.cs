using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class SalesReturnReport : Form
    {
        public SalesReturnReport()
        {
            InitializeComponent();
        }

        private void SalesReturnReport_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            lvwReturnDtls.View = View.Details;
            lvwReturnDtls.FullRowSelect = true;
            lvwReturnDtls.GridLines = true;
            lvwReturnDtls.Columns.Clear();

            lvwReturnDtls.Columns.Add("DATE", 90, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("RETURN VOUCHER NO", 120, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("CUSTOMER NAME", 170, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("BARCODE", 130, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("ITEM", 160, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("CATEGORY", 120, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("SIZE", 90, HorizontalAlignment.Left);
            lvwReturnDtls.Columns.Add("QTY", 70, HorizontalAlignment.Right);
            lvwReturnDtls.Columns.Add("RATE", 90, HorizontalAlignment.Right);
            lvwReturnDtls.Columns.Add("AMOUNT", 100, HorizontalAlignment.Right);
            lvwReturnDtls.Columns.Add("DISC AMT", 100, HorizontalAlignment.Right);
            lvwReturnDtls.Columns.Add("TAXABLE", 100, HorizontalAlignment.Right);
            lvwReturnDtls.Columns.Add("TAX AMT", 100, HorizontalAlignment.Right);
            lvwReturnDtls.Columns.Add("PAYABLE", 100, HorizontalAlignment.Right);
        }

        private static decimal ParseDisplayDecimal(string value)
        {
            decimal result;
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out result) ? result : 0;
        }

        private void LoadReturnData(DateTime fromDate, DateTime toDate)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            decimal totalQty = 0, totalAmount = 0, totalDiscount = 0, totalTaxable = 0, totalTax = 0, totalPayable = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT s.SL_DATE, s.SL_VHR, s.SL_CUSTNAME,
       d.SLD_BARCODE, d.SLD_ITEM, d.SLD_CTG, d.SLD_SIZE,
       d.SLD_QTY, d.SLD_RATE, d.SLD_AMT, d.SLD_DISAMT,
       d.SLD_TAXABLE, d.SLD_TAXAMT, d.SLD_PAYABLE
FROM GP_SALE s
INNER JOIN GP_SALEDETAILS d ON d.SL_ID = s.SL_ID
WHERE d.SLD_SALETYPE = 'RETURN'
  AND s.SL_DATE >= @FromDate
  AND s.SL_DATE < @ToDate
  AND s.FYR_ID = @FYR_ID
  AND d.SLD_BARCODE IS NOT NULL
  AND LTRIM(RTRIM(d.SLD_BARCODE)) <> ''
  AND UPPER(LTRIM(RTRIM(d.SLD_BARCODE))) <> 'NON-CODED'
ORDER BY s.SL_DATE, s.SL_VHR;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Date.AddDays(1));
                    cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        lvwReturnDtls.Items.Clear();

                        while (reader.Read())
                        {
                            decimal qty = Math.Abs(Convert.ToDecimal(reader["SLD_QTY"]));
                            decimal rate = Math.Abs(Convert.ToDecimal(reader["SLD_RATE"]));
                            decimal amount = Math.Abs(Convert.ToDecimal(reader["SLD_AMT"]));
                            decimal discount = Math.Abs(Convert.ToDecimal(reader["SLD_DISAMT"]));
                            decimal taxable = Math.Abs(Convert.ToDecimal(reader["SLD_TAXABLE"]));
                            decimal tax = Math.Abs(Convert.ToDecimal(reader["SLD_TAXAMT"]));
                            decimal payable = Math.Abs(Convert.ToDecimal(reader["SLD_PAYABLE"]));

                            ListViewItem item = new ListViewItem(Convert.ToDateTime(reader["SL_DATE"]).ToString("dd/MM/yyyy"));
                            item.SubItems.Add(reader["SL_VHR"].ToString());
                            item.SubItems.Add(reader["SL_CUSTNAME"].ToString());
                            item.SubItems.Add(reader["SLD_BARCODE"].ToString());
                            item.SubItems.Add(reader["SLD_ITEM"].ToString());
                            item.SubItems.Add(reader["SLD_CTG"].ToString());
                            item.SubItems.Add(reader["SLD_SIZE"].ToString());
                            item.SubItems.Add(qty.ToString("0"));
                            item.SubItems.Add(rate.ToString("N2"));
                            item.SubItems.Add(amount.ToString("N2"));
                            item.SubItems.Add(discount.ToString("N2"));
                            item.SubItems.Add(taxable.ToString("N2"));
                            item.SubItems.Add(tax.ToString("N2"));
                            item.SubItems.Add(payable.ToString("N2"));

                            lvwReturnDtls.Items.Add(item);

                            totalQty += qty;
                            totalAmount += amount;
                            totalDiscount += discount;
                            totalTaxable += taxable;
                            totalTax += tax;
                            totalPayable += payable;
                        }
                    }
                }
            }

            ListViewItem totalRow = new ListViewItem("TOTAL");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add(totalQty.ToString("0"));
            totalRow.SubItems.Add("");
            totalRow.SubItems.Add(totalAmount.ToString("N2"));
            totalRow.SubItems.Add(totalDiscount.ToString("N2"));
            totalRow.SubItems.Add(totalTaxable.ToString("N2"));
            totalRow.SubItems.Add(totalTax.ToString("N2"));
            totalRow.SubItems.Add(totalPayable.ToString("N2"));
            totalRow.Font = new Font(lvwReturnDtls.Font, FontStyle.Bold);
            totalRow.ForeColor = Color.Blue;
            lvwReturnDtls.Items.Add(totalRow);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                LoadReturnData(dtpFromDate.Value.Date, dtpToDate.Value.Date);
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
                string fromDate = dtpFromDate.Value.ToString("dd/MM/yyyy");
                string toDate = dtpToDate.Value.ToString("dd/MM/yyyy");
                string filePath = Path.Combine(Path.GetTempPath(), "SalesReturnReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    decimal totalQty = 0, totalAmount = 0, totalDiscount = 0, totalTaxable = 0, totalTax = 0, totalPayable = 0;

                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Sales Return Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");
                    streamWriter.WriteLine("<h2 style='text-align: center;'>Sales Return Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>From " + fromDate + " TO " + toDate + "</h4>");
                    streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                    streamWriter.WriteLine("<tr>");
                    streamWriter.WriteLine("<th>DATE</th>");
                    streamWriter.WriteLine("<th>RETURN VOUCHER NO</th>");
                    streamWriter.WriteLine("<th>CUSTOMER NAME</th>");
                    streamWriter.WriteLine("<th>BARCODE</th>");
                    streamWriter.WriteLine("<th>ITEM</th>");
                    streamWriter.WriteLine("<th>CATEGORY</th>");
                    streamWriter.WriteLine("<th>SIZE</th>");
                    streamWriter.WriteLine("<th>QTY</th>");
                    streamWriter.WriteLine("<th>RATE</th>");
                    streamWriter.WriteLine("<th>AMOUNT</th>");
                    streamWriter.WriteLine("<th>DISC AMT</th>");
                    streamWriter.WriteLine("<th>TAXABLE</th>");
                    streamWriter.WriteLine("<th>TAX AMT</th>");
                    streamWriter.WriteLine("<th>PAYABLE</th>");
                    streamWriter.WriteLine("</tr>");

                    foreach (ListViewItem item in lvwReturnDtls.Items)
                    {
                        if (item.Text == "TOTAL")
                        {
                            continue;
                        }

                        streamWriter.WriteLine("<tr>");
                        for (int i = 0; i < item.SubItems.Count; i++)
                        {
                            streamWriter.WriteLine("<td>" + item.SubItems[i].Text + "</td>");
                        }
                        streamWriter.WriteLine("</tr>");

                        totalQty += ParseDisplayDecimal(item.SubItems[7].Text);
                        totalAmount += ParseDisplayDecimal(item.SubItems[9].Text);
                        totalDiscount += ParseDisplayDecimal(item.SubItems[10].Text);
                        totalTaxable += ParseDisplayDecimal(item.SubItems[11].Text);
                        totalTax += ParseDisplayDecimal(item.SubItems[12].Text);
                        totalPayable += ParseDisplayDecimal(item.SubItems[13].Text);
                    }

                    streamWriter.WriteLine("<tr style='font-weight: bold; color: blue;'>");
                    streamWriter.WriteLine("<td colspan='7'>TOTAL</td>");
                    streamWriter.WriteLine("<td>" + totalQty.ToString("0") + "</td>");
                    streamWriter.WriteLine("<td></td>");
                    streamWriter.WriteLine("<td>" + totalAmount.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td>" + totalDiscount.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td>" + totalTaxable.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td>" + totalTax.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td>" + totalPayable.ToString("N2") + "</td>");
                    streamWriter.WriteLine("</tr>");
                    streamWriter.WriteLine("</table>");
                    streamWriter.WriteLine("<script>window.onload = function() { window.print(); }</script>");
                    streamWriter.WriteLine("</body></html>");
                }

                Process.Start("chrome.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
