using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class ItemStatus : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        public ItemStatus()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void ItemStatus_Load(object sender, EventArgs e)
        {
            txtBarcode.Focus();
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnOk_Click(sender, e);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            ClearItemDetails();
            ClearSaleDetails();
            ClearRejectDetails();

            if (string.IsNullOrEmpty(barcode))
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT BAR_ITEM, BAR_CTG, BAR_SIZE, BAR_TAX, BAR_MRP, BAR_STATUS FROM GP_BARCODE WHERE BAR_CODE = @BarCode";

                string status = null;

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BarCode", barcode);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Barcode not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtBarcode.Focus();
                            txtBarcode.SelectAll();
                            return;
                        }

                        txtItemName.Text = reader["BAR_ITEM"].ToString();
                        txtCategory.Text = reader["BAR_CTG"].ToString();
                        txtSize.Text = reader["BAR_SIZE"].ToString();
                        txtTax.Text = Convert.ToDecimal(reader["BAR_TAX"]).ToString("0.00");
                        txtMrp.Text = Convert.ToDecimal(reader["BAR_MRP"]).ToString("0.00");

                        status = reader["BAR_STATUS"].ToString();
                        txtStatus.Text = status;
                    }
                }

                // The GP_BARCODE reader above must be closed before opening another one
                // on the same connection (no MARS), so these run after its using block ends.
                if (status.Equals("SALE", StringComparison.OrdinalIgnoreCase))
                {
                    LoadSaleDetails(con, barcode);
                }
                else if (status.Equals("REJECTED", StringComparison.OrdinalIgnoreCase))
                {
                    LoadRejectDetails(con, barcode);
                }
            }
        }

        private void LoadSaleDetails(SqlConnection con, string barcode)
        {
            string query = @"
                SELECT s.SL_VHR, s.SL_DATE, d.SLD_QTY, d.SLD_RATE, d.SLD_DISPER, d.SLD_DISAMT,
                       d.SLD_TAXABLE, d.SLD_TAXPER, d.SLD_TAXAMT, d.SLD_PAYABLE
                FROM GP_SALEDETAILS d
                INNER JOIN GP_SALE s ON s.SL_ID = d.SL_ID
                WHERE d.SLD_BARCODE = @BarCode";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@BarCode", barcode);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtSaleVhr.Text = reader["SL_VHR"].ToString();
                        txtSaleDate.Text = Convert.ToDateTime(reader["SL_DATE"]).ToString("dd/MM/yyyy");
                        txtSaleQty.Text = reader["SLD_QTY"].ToString();
                        txtSaleRate.Text = Convert.ToDecimal(reader["SLD_RATE"]).ToString("0.00");
                        txtSaleDiscPer.Text = Convert.ToDecimal(reader["SLD_DISPER"]).ToString("0.00");
                        txtSaleDiscAmt.Text = Convert.ToDecimal(reader["SLD_DISAMT"]).ToString("0.00");
                        txtSaleTaxable.Text = Convert.ToDecimal(reader["SLD_TAXABLE"]).ToString("0.00");
                        txtSaleTaxPer.Text = Convert.ToDecimal(reader["SLD_TAXPER"]).ToString("0.00");
                        txtSaleTaxAmt.Text = Convert.ToDecimal(reader["SLD_TAXAMT"]).ToString("0.00");
                        txtSalePayable.Text = Convert.ToDecimal(reader["SLD_PAYABLE"]).ToString("0.00");
                    }
                }
            }
        }

        private void LoadRejectDetails(SqlConnection con, string barcode)
        {
            string query = @"
                SELECT h.REJ_VHR, h.REJ_DATE, d.BAR_QTY, d.BAR_TAX, d.BAR_MRP, d.BAR_BATCHID
                FROM GP_REJECTVOUCHERDETAILS d
                INNER JOIN GP_REJECTVOUCHER h ON h.REJ_ID = d.REJ_ID
                WHERE d.BAR_CODE = @BarCode";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@BarCode", barcode);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtRejVhr.Text = reader["REJ_VHR"].ToString();
                        txtRejDate.Text = Convert.ToDateTime(reader["REJ_DATE"]).ToString("dd/MM/yyyy");
                        txtRejQty.Text = reader["BAR_QTY"].ToString();
                        txtRejTax.Text = Convert.ToDecimal(reader["BAR_TAX"]).ToString("0.00");
                        txtRejMrp.Text = Convert.ToDecimal(reader["BAR_MRP"]).ToString("0.00");
                        txtRejBatchId.Text = reader["BAR_BATCHID"].ToString();
                    }
                }
            }
        }

        private void ClearItemDetails()
        {
            txtItemName.Text = "";
            txtCategory.Text = "";
            txtSize.Text = "";
            txtTax.Text = "";
            txtMrp.Text = "";
            txtStatus.Text = "";
        }

        private void ClearSaleDetails()
        {
            txtSaleVhr.Text = "";
            txtSaleDate.Text = "";
            txtSaleQty.Text = "";
            txtSaleRate.Text = "";
            txtSaleDiscPer.Text = "";
            txtSaleDiscAmt.Text = "";
            txtSaleTaxable.Text = "";
            txtSaleTaxPer.Text = "";
            txtSaleTaxAmt.Text = "";
            txtSalePayable.Text = "";
        }

        private void ClearRejectDetails()
        {
            txtRejVhr.Text = "";
            txtRejDate.Text = "";
            txtRejQty.Text = "";
            txtRejTax.Text = "";
            txtRejMrp.Text = "";
            txtRejBatchId.Text = "";
        }
    }
}
