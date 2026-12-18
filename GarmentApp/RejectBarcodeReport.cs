using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class RejectBarcodeReport : Form
    {
        public RejectBarcodeReport()
        {
            InitializeComponent();
        }

        private void RejectBarcodeReport_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            lvwRejectDtls.View = View.Details;
            lvwRejectDtls.FullRowSelect = true;
            lvwRejectDtls.GridLines = true;

            lvwRejectDtls.Columns.Add("DATE", 90, HorizontalAlignment.Left);
            lvwRejectDtls.Columns.Add("VOUCHER NO", 100, HorizontalAlignment.Left);
            lvwRejectDtls.Columns.Add("BARCODE", 100, HorizontalAlignment.Left);
            lvwRejectDtls.Columns.Add("ITEM", 130, HorizontalAlignment.Left);
            lvwRejectDtls.Columns.Add("CATEGORY", 100, HorizontalAlignment.Left);
            lvwRejectDtls.Columns.Add("SIZE", 60, HorizontalAlignment.Left);
            lvwRejectDtls.Columns.Add("QTY", 60, HorizontalAlignment.Right);
            lvwRejectDtls.Columns.Add("TAX", 60, HorizontalAlignment.Right);
            lvwRejectDtls.Columns.Add("MRP", 80, HorizontalAlignment.Right);
            lvwRejectDtls.Columns.Add("BATCH ID", 100, HorizontalAlignment.Left);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                lvwRejectDtls.Items.Clear();

                decimal totalQty = 0;

                DateTime fromDate = dtpFromDate.Value.Date;
                DateTime toDate = dtpToDate.Value.Date.AddDays(1);

                string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT h.REJ_VHR, h.REJ_DATE, d.BAR_CODE, d.BAR_ITEM, d.BAR_CTG, d.BAR_SIZE, d.BAR_QTY, d.BAR_TAX, d.BAR_MRP, d.BAR_BATCHID
                        FROM GP_REJECTVOUCHERDETAILS d
                        INNER JOIN GP_REJECTVOUCHER h ON h.REJ_ID = d.REJ_ID
                        WHERE h.REJ_DATE >= @FromDate AND h.REJ_DATE < @ToDate AND h.FYR_ID = @FYR_ID
                        ORDER BY h.REJ_DATE ASC, h.REJ_VHR ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);
                        cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string formattedDate = Convert.ToDateTime(reader["REJ_DATE"]).ToString("dd/MM/yyyy");
                                decimal qty = Convert.ToDecimal(reader["BAR_QTY"]);
                                totalQty += qty;

                                ListViewItem item = new ListViewItem(formattedDate);
                                item.SubItems.Add(reader["REJ_VHR"].ToString());
                                item.SubItems.Add(reader["BAR_CODE"].ToString());
                                item.SubItems.Add(reader["BAR_ITEM"].ToString());
                                item.SubItems.Add(reader["BAR_CTG"].ToString());
                                item.SubItems.Add(reader["BAR_SIZE"].ToString());
                                item.SubItems.Add(qty.ToString());
                                item.SubItems.Add(Convert.ToDecimal(reader["BAR_TAX"]).ToString("F2"));
                                item.SubItems.Add(Convert.ToDecimal(reader["BAR_MRP"]).ToString("F2"));
                                item.SubItems.Add(reader["BAR_BATCHID"].ToString());

                                lvwRejectDtls.Items.Add(item);
                            }
                        }
                    }
                }

                ListViewItem totalRow = new ListViewItem("TOTAL");
                totalRow.SubItems.Add(""); // Voucher No
                totalRow.SubItems.Add(""); // Barcode
                totalRow.SubItems.Add(""); // Item
                totalRow.SubItems.Add(""); // Category
                totalRow.SubItems.Add(""); // Size
                totalRow.SubItems.Add(totalQty.ToString());
                totalRow.SubItems.Add(""); // Tax
                totalRow.SubItems.Add(""); // MRP
                totalRow.SubItems.Add(""); // Batch ID
                totalRow.Font = new Font(lvwRejectDtls.Font, FontStyle.Bold);
                totalRow.ForeColor = Color.Blue;
                lvwRejectDtls.Items.Add(totalRow);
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

                string filePath = Path.Combine(Path.GetTempPath(), "RejectBarcodeReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Reject Barcode Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");

                    streamWriter.WriteLine("<h2 style='text-align: center;'>Reject Barcode Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>From " + fromDate + " TO " + toDate + "</h4>");

                    streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                    streamWriter.WriteLine("<tr>");
                    streamWriter.WriteLine("<th>Date</th>");
                    streamWriter.WriteLine("<th>Voucher No</th>");
                    streamWriter.WriteLine("<th>Barcode</th>");
                    streamWriter.WriteLine("<th>Item</th>");
                    streamWriter.WriteLine("<th>Category</th>");
                    streamWriter.WriteLine("<th>Size</th>");
                    streamWriter.WriteLine("<th>Qty</th>");
                    streamWriter.WriteLine("<th>Tax</th>");
                    streamWriter.WriteLine("<th>Mrp</th>");
                    streamWriter.WriteLine("<th>Batch Id</th>");
                    streamWriter.WriteLine("</tr>");

                    decimal totalQty = 0;

                    foreach (ListViewItem item in lvwRejectDtls.Items)
                    {
                        if (item.Text == "TOTAL") continue;

                        streamWriter.WriteLine("<tr>");
                        for (int i = 0; i < item.SubItems.Count; i++)
                        {
                            streamWriter.WriteLine("<td>" + item.SubItems[i].Text + "</td>");
                        }
                        streamWriter.WriteLine("</tr>");

                        totalQty += Convert.ToDecimal(item.SubItems[6].Text);
                    }

                    streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                    streamWriter.WriteLine("<td colspan='6' style='color: blue;'>TOTAL</td>");
                    streamWriter.WriteLine("<td style='color: blue;'>" + totalQty.ToString("N2") + "</td>");
                    streamWriter.WriteLine("<td colspan='3' style='color: blue;'></td>");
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
    }
}
