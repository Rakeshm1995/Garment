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
    public partial class BulkStockReport : Form
    {
        public BulkStockReport()
        {
            InitializeComponent();
        }

        private void BulkStockReport_Load(object sender, EventArgs e)
        {
            // Set current date in both DateTimePicker controls
            //dtpFromDate.Value = DateTime.Today;
            //dtpToDate.Value = DateTime.Today;

            rtnGroup.Checked = true;
            //ListView columns
            lveBulkStock.View = View.Details;
            lveBulkStock.FullRowSelect = true;
            lveBulkStock.GridLines = true;
            
            lveBulkStock.Columns.Add("ITEM NAME", 120, HorizontalAlignment.Left);
            lveBulkStock.Columns.Add("PIECES", 120, HorizontalAlignment.Right);
            


            //LoadBulkStockData();
        }

//        private void LoadBulkStockData(DateTime fromDate, DateTime toDate)
//        {
//            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

//            // Initialize total variables
//            decimal totalPcs = 0;

//            using (SqlConnection con = new SqlConnection(connectionString))
//            {
//                string query = @"SELECT PacketNo, ItemName, Difference
//                                FROM vw_BULK_STOCK ORDER BY ItemName;";

//                    using (SqlCommand cmd = new SqlCommand(query, con))
//                    {
//                        con.Open();
//                        SqlDataReader reader = cmd.ExecuteReader();

//                        // Clear previous data
//                        lveBulkStock.Items.Clear();

//                        while (reader.Read())
//                        {
//                            ListViewItem item = new ListViewItem(reader["ItemName"].ToString()); // Date
//                            decimal pcs = Convert.ToDecimal(reader["Difference"]);

//                            // Sum up totals
//                            totalPcs += pcs;

//                            item.SubItems.Add(pcs.ToString("N2")); // Amount

//                            lveBulkStock.Items.Add(item);
//                        }
//                    }
//            }

//            // **Add Total Row**
//            ListViewItem totalRow = new ListViewItem("TOTAL");
//            totalRow.SubItems.Add(totalPcs.ToString("N2")); // Total Amount

//            // **Style the Total Row (Bold and Highlight)**
//            totalRow.ForeColor = Color.Blue;
//            totalRow.Font = new Font(lveBulkStock.Font, FontStyle.Bold);

//            lveBulkStock.Items.Add(totalRow);
//        }

//        private void LoadBulkStockData()
//        {
//            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

//            // Initialize total variables
//            decimal totalPcs = 0;
//            if (rtnGroup.Checked == true)
//            {
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    //if (rtnGroup.Checked == true)
//                    //{
//                    // Updated query to group by ItemName and sum Difference
//                    string query = @"
//            SELECT 
//                ItemName, 
//                SUM(Difference) AS TotalDifference
//            FROM 
//                vw_BULK_STOCK
//            GROUP BY 
//                ItemName
//            ORDER BY 
//                ItemName;";

//                    using (SqlCommand cmd = new SqlCommand(query, con))
//                    {
//                        con.Open();
//                        SqlDataReader reader = cmd.ExecuteReader();

//                        // Clear previous data
//                        lveBulkStock.Items.Clear();

//                        while (reader.Read())
//                        {
//                            ListViewItem item = new ListViewItem(reader["ItemName"].ToString());

//                            decimal pcs = Convert.ToDecimal(reader["TotalDifference"]);
//                            totalPcs += pcs;

//                            item.SubItems.Add(pcs.ToString("N2")); // Total Difference per item
//                            lveBulkStock.Items.Add(item);
//                        }
//                    }
//                    //}
//                }

//                // Add Total Row
//                ListViewItem totalRow = new ListViewItem("TOTAL");
//                totalRow.SubItems.Add(totalPcs.ToString("N2")); // Grand Total

//                totalRow.ForeColor = Color.Blue;
//                totalRow.Font = new Font(lveBulkStock.Font, FontStyle.Bold);

//                lveBulkStock.Items.Add(totalRow);
//            }

//            else
//            {
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    //if (rtnGroup.Checked == true)
//                    //{
//                    // Updated query to group by ItemName and sum Difference
//                    string query = @"
//            SELECT 
//                PacketNo,
//                ItemName, 
//                SUM(Difference) AS TotalDifference
//            FROM 
//                vw_BULK_STOCK
//            GROUP BY 
//                ItemName
//            ORDER BY 
//                ItemName;";

//                    using (SqlCommand cmd = new SqlCommand(query, con))
//                    {
//                        con.Open();
//                        SqlDataReader reader = cmd.ExecuteReader();

//                        // Clear previous data
//                        lveBulkStock.Items.Clear();

//                        while (reader.Read())
//                        {
//                            ListViewItem item = new ListViewItem(reader["ItemName"].ToString());

//                            item.SubItems.Add(reader["PacketNo"].ToString());
//                            decimal pcs = Convert.ToDecimal(reader["TotalDifference"]);
//                            totalPcs += pcs;

//                            item.SubItems.Add(pcs.ToString("N2")); // Total Difference per item
//                            lveBulkStock.Items.Add(item);
//                        }
//                    }
//                    //}
//                }

//                // Add Total Row
//                ListViewItem totalRow = new ListViewItem("TOTAL");
//                totalRow.SubItems.Add("");
//                totalRow.SubItems.Add(totalPcs.ToString("N2")); // Grand Total

//                totalRow.ForeColor = Color.Blue;
//                totalRow.Font = new Font(lveBulkStock.Font, FontStyle.Bold);

//                lveBulkStock.Items.Add(totalRow);
//            }
//        }

        private void SetListViewColumns()
        {
            lveBulkStock.Columns.Clear();

            if (rtnGroup.Checked)
            {
                lveBulkStock.Columns.Add("ITEM NAME", 200);
                lveBulkStock.Columns.Add("PIECES", 100, HorizontalAlignment.Right);
            }
            else
            {
                lveBulkStock.Columns.Add("PACKET NO", 150);
                lveBulkStock.Columns.Add("ITEM NAME", 200);
                lveBulkStock.Columns.Add("PIECES", 100, HorizontalAlignment.Right);
            }
        }

        private void LoadBulkStockData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            decimal totalPcs = 0;
            lveBulkStock.Items.Clear();

            if (rtnGroup.Checked)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT 
                    ItemName, 
                    SUM(Difference) AS TotalDifference
                FROM 
                    vw_BULK_STOCK
                GROUP BY 
                    ItemName
                ORDER BY 
                    ItemName;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["ItemName"].ToString());

                            decimal pcs = Convert.ToDecimal(reader["TotalDifference"]);
                            totalPcs += pcs;

                            item.SubItems.Add(pcs.ToString("N2"));
                            lveBulkStock.Items.Add(item);
                        }
                    }
                }

                ListViewItem totalRow = new ListViewItem("TOTAL");
                totalRow.SubItems.Add(totalPcs.ToString("N2"));
                totalRow.ForeColor = Color.Blue;
                totalRow.Font = new Font(lveBulkStock.Font, FontStyle.Bold);
                lveBulkStock.Items.Add(totalRow);
            }
            else
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT 
                    PacketNo,
                    ItemName,
                    Difference
                FROM 
                    vw_BULK_STOCK
                WHERE Difference<>0
                ORDER BY 
                    ItemName;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["PacketNo"].ToString());
                            item.SubItems.Add(reader["ItemName"].ToString());

                            decimal pcs = Convert.ToDecimal(reader["Difference"]);
                            totalPcs += pcs;

                            item.SubItems.Add(pcs.ToString("N2"));
                            lveBulkStock.Items.Add(item);
                        }
                    }
                }

                ListViewItem totalRow = new ListViewItem("TOTAL");
                totalRow.SubItems.Add("");
                totalRow.SubItems.Add(totalPcs.ToString("N2"));
                totalRow.ForeColor = Color.Blue;
                totalRow.Font = new Font(lveBulkStock.Font, FontStyle.Bold);
                lveBulkStock.Items.Add(totalRow);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            SetListViewColumns();
            LoadBulkStockData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Define file path
                string filePath = Path.Combine(Path.GetTempPath(), "BulkStockReport.html");

                using (StreamWriter streamWriter = new StreamWriter(filePath))
                {
                    streamWriter.WriteLine("<html>");
                    streamWriter.WriteLine("<head>");
                    streamWriter.WriteLine("<title>Bulk Stock Report</title>");
                    streamWriter.WriteLine("<style>");
                    streamWriter.WriteLine("th { background-color: #1F4E78; color: #FFFFFF; font-weight: bold; text-align: center; padding: 4px; vertical-align: middle; }");
                    streamWriter.WriteLine("</style>");
                    streamWriter.WriteLine("</head>");
                    streamWriter.WriteLine("<body style='font-family: Arial;'>");

                    // **Title**
                    streamWriter.WriteLine("<h2 style='text-align: center;'>Bulk Stock Report</h2>");
                    streamWriter.WriteLine("<h4 style='text-align: center;'>Date: " + DateTime.Now.ToString("dd/MM/yyyy") + "</h4>");

                    if (rtnGroup.Checked)
                    {
                        // **Table Header for GROUP**
                        streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<th>ITEM NAME</th>");
                        streamWriter.WriteLine("<th>PIECES</th>");
                        streamWriter.WriteLine("</tr>");

                        decimal totalPieces = 0;

                        foreach (ListViewItem item in lveBulkStock.Items)
                        {
                            if (item.Text == "TOTAL") continue; // Skip total row

                            streamWriter.WriteLine("<tr>");
                            streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>");
                            streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>");
                            streamWriter.WriteLine("</tr>");

                            totalPieces += Convert.ToDecimal(item.SubItems[1].Text);
                        }

                        // **Total Row**
                        streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                        streamWriter.WriteLine("<td style='color: blue;'>TOTAL</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalPieces.ToString("N2") + "</td>");
                        streamWriter.WriteLine("</tr>");

                        streamWriter.WriteLine("</table>");
                    }
                    else
                    {
                        // **Table Header for DETAILS**
                        streamWriter.WriteLine("<table style='width:100%; font-size: 12px; border-collapse: collapse; text-align: center;' border='1'>");
                        streamWriter.WriteLine("<tr>");
                        streamWriter.WriteLine("<th>PACKET NO</th>");
                        streamWriter.WriteLine("<th>ITEM NAME</th>");
                        streamWriter.WriteLine("<th>PIECES</th>");
                        streamWriter.WriteLine("</tr>");

                        decimal totalPieces = 0;

                        foreach (ListViewItem item in lveBulkStock.Items)
                        {
                            if (item.Text == "TOTAL") continue; // Skip total row

                            streamWriter.WriteLine("<tr>");
                            streamWriter.WriteLine("<td>" + item.SubItems[0].Text + "</td>");
                            streamWriter.WriteLine("<td>" + item.SubItems[1].Text + "</td>");
                            streamWriter.WriteLine("<td>" + item.SubItems[2].Text + "</td>");
                            streamWriter.WriteLine("</tr>");

                            totalPieces += Convert.ToDecimal(item.SubItems[2].Text);
                        }

                        // **Total Row**
                        streamWriter.WriteLine("<tr style='font-weight: bold;'>");
                        streamWriter.WriteLine("<td colspan='2' style='color: blue;'>TOTAL</td>");
                        streamWriter.WriteLine("<td style='color: blue;'>" + totalPieces.ToString("N2") + "</td>");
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

        private void lveBulkStock_MouseClick(object sender, MouseEventArgs e)
        {
            if (lveBulkStock.SelectedItems.Count > 0)
            {
                string selectedBarcode = lveBulkStock.SelectedItems[0].SubItems[0].Text; // Assuming barcode is in the first column
                Clipboard.SetText(selectedBarcode);
                //MessageBox.Show("Barcode copied: " + selectedBarcode);
            }
        }
    }
}
