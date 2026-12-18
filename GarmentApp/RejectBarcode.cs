using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class RejectBarcode : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
        private bool isViewOnly = false;

        public RejectBarcode()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void RejectBarcode_Load(object sender, EventArgs e)
        {
            lvwReject.View = View.Details;
            lvwReject.FullRowSelect = true;
            lvwReject.GridLines = true;

            lvwReject.Columns.Add("SN", 40, HorizontalAlignment.Left);
            lvwReject.Columns.Add("BARCODE", 110, HorizontalAlignment.Left);
            lvwReject.Columns.Add("ITEM", 120, HorizontalAlignment.Left);
            lvwReject.Columns.Add("CATEGORY", 100, HorizontalAlignment.Left);
            lvwReject.Columns.Add("SIZE", 60, HorizontalAlignment.Left);
            lvwReject.Columns.Add("QTY", 50, HorizontalAlignment.Right);
            lvwReject.Columns.Add("TAX", 60, HorizontalAlignment.Right);
            lvwReject.Columns.Add("MRP", 70, HorizontalAlignment.Right);
            lvwReject.Columns.Add("BATCH ID", 100, HorizontalAlignment.Left);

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
            if (isViewOnly)
            {
                return;
            }

            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode))
            {
                return;
            }

            if (BarcodeAlreadyAdded(barcode))
            {
                MessageBox.Show("Barcode already added.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarcode.Clear();
                txtBarcode.Focus();
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT BAR_CODE, BAR_DATE, BAR_ITEM, BAR_CTG, BAR_SIZE, BAR_TAX, BAR_QTY, BAR_MRP, BAR_BATCHID, BAR_STATUS " +
                               "FROM GP_BARCODE WHERE BAR_CODE = @BarCode";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BarCode", barcode);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Barcode not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtBarcode.Clear();
                            txtBarcode.Focus();
                            return;
                        }

                        string status = reader["BAR_STATUS"].ToString();

                        if (status.Equals("SALE", StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This barcode already sale.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtBarcode.Clear();
                            txtBarcode.Focus();
                            return;
                        }

                        if (status.Equals("REJECTED", StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This barcode already rejected.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtBarcode.Clear();
                            txtBarcode.Focus();
                            return;
                        }

                        int sn = lvwReject.Items.Count + 1;
                        ListViewItem item = new ListViewItem(sn.ToString());
                        item.SubItems.Add(reader["BAR_CODE"].ToString());
                        item.SubItems.Add(reader["BAR_ITEM"].ToString());
                        item.SubItems.Add(reader["BAR_CTG"].ToString());
                        item.SubItems.Add(reader["BAR_SIZE"].ToString());
                        item.SubItems.Add(reader["BAR_QTY"].ToString());
                        item.SubItems.Add(Convert.ToDecimal(reader["BAR_TAX"]).ToString("0.00"));
                        item.SubItems.Add(Convert.ToDecimal(reader["BAR_MRP"]).ToString("0.00"));
                        item.SubItems.Add(reader["BAR_BATCHID"].ToString());

                        lvwReject.Items.Add(item);
                    }
                }
            }

            txtBarcode.Clear();
            txtBarcode.Focus();
        }

        private bool BarcodeAlreadyAdded(string barcode)
        {
            foreach (ListViewItem item in lvwReject.Items)
            {
                if (item.SubItems.Count > 1 && string.Equals(item.SubItems[1].Text, barcode, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (isViewOnly)
            {
                return;
            }

            if (lvwReject.Items.Count == 0)
            {
                MessageBox.Show("Please scan at least one barcode to reject.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    string voucherNo = GenerateVoucherNumber(con, tran);

                    int totQty = 0;
                    foreach (ListViewItem item in lvwReject.Items)
                    {
                        int qty;
                        int.TryParse(item.SubItems[5].Text, out qty);
                        totQty += qty;
                    }

                    int newRejId;
                    using (SqlCommand headerCmd = new SqlCommand("sp_Insert_RejectVoucher", con, tran))
                    {
                        headerCmd.CommandType = CommandType.StoredProcedure;
                        headerCmd.Parameters.AddWithValue("@REJ_VHR", voucherNo);
                        headerCmd.Parameters.AddWithValue("@REJ_DATE", DateTime.Now);
                        headerCmd.Parameters.AddWithValue("@REJ_TOTQTY", totQty);
                        headerCmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                        SqlParameter newIdParam = new SqlParameter("@NEW_REJ_ID", SqlDbType.Int);
                        newIdParam.Direction = ParameterDirection.Output;
                        headerCmd.Parameters.Add(newIdParam);

                        headerCmd.ExecuteNonQuery();
                        newRejId = Convert.ToInt32(newIdParam.Value);
                    }

                    foreach (ListViewItem item in lvwReject.Items)
                    {
                        using (SqlCommand detailCmd = new SqlCommand("sp_Insert_RejectVoucherDetails", con, tran))
                        {
                            detailCmd.CommandType = CommandType.StoredProcedure;
                            detailCmd.Parameters.AddWithValue("@REJ_ID", newRejId);
                            detailCmd.Parameters.AddWithValue("@BAR_CODE", item.SubItems[1].Text);
                            detailCmd.Parameters.AddWithValue("@BAR_ITEM", item.SubItems[2].Text);
                            detailCmd.Parameters.AddWithValue("@BAR_CTG", item.SubItems[3].Text);
                            detailCmd.Parameters.AddWithValue("@BAR_SIZE", item.SubItems[4].Text);
                            detailCmd.Parameters.AddWithValue("@BAR_TAX", Convert.ToDecimal(item.SubItems[6].Text));
                            detailCmd.Parameters.AddWithValue("@BAR_QTY", Convert.ToInt32(item.SubItems[5].Text));
                            detailCmd.Parameters.AddWithValue("@BAR_MRP", Convert.ToDecimal(item.SubItems[7].Text));
                            detailCmd.Parameters.AddWithValue("@BAR_BATCHID", item.SubItems[8].Text);
                            detailCmd.ExecuteNonQuery();
                        }

                        using (SqlCommand statusCmd = new SqlCommand("UPDATE GP_BARCODE SET BAR_STATUS = 'REJECTED' WHERE BAR_CODE = @BarCode", con, tran))
                        {
                            statusCmd.Parameters.AddWithValue("@BarCode", item.SubItems[1].Text);
                            statusCmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();

                    MessageBox.Show("Reject voucher saved successfully.\nVoucher No: " + voucherNo, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtVoucher.Text = voucherNo;
                    SetViewOnly(true);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GenerateVoucherNumber(SqlConnection conn, SqlTransaction tran)
        {
            string activeFyr = "";
            string prefix = "REJ/";
            int nextNumber = 1;

            string fyrQuery = "SELECT TOP 1 FYR_NAME FROM GP_FYR WHERE FYR_STATUS = 'Active'";
            using (SqlCommand cmdFyr = new SqlCommand(fyrQuery, conn, tran))
            {
                object result = cmdFyr.ExecuteScalar();
                if (result != null)
                    activeFyr = result.ToString();
                else
                    throw new Exception("No active financial year found.");
            }

            prefix += activeFyr + "/";

            string maxQuery = @"
                SELECT ISNULL(
                    MAX(CAST(SUBSTRING(REJ_VHR, LEN(@prefix) + 1, LEN(REJ_VHR)) AS INT)), 0
                )
                FROM GP_REJECTVOUCHER
                WHERE REJ_VHR LIKE @prefix + '%'";

            using (SqlCommand cmdMax = new SqlCommand(maxQuery, conn, tran))
            {
                cmdMax.Parameters.AddWithValue("@prefix", prefix);
                object result = cmdMax.ExecuteScalar();

                int maxVhrNo;
                if (result != null && int.TryParse(result.ToString(), out maxVhrNo))
                {
                    nextNumber = maxVhrNo + 1;
                }
            }

            return prefix + nextNumber.ToString();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            ShowRejectVoucher popup = new ShowRejectVoucher();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                LoadRejectVoucherDetails(popup.SelectedRejectVhr);
            }
        }

        private void LoadRejectVoucherDetails(string voucherNo)
        {
            lvwReject.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT d.BAR_CODE, d.BAR_ITEM, d.BAR_CTG, d.BAR_SIZE, d.BAR_QTY, d.BAR_TAX, d.BAR_MRP, d.BAR_BATCHID
                    FROM GP_REJECTVOUCHERDETAILS d
                    INNER JOIN GP_REJECTVOUCHER h ON h.REJ_ID = d.REJ_ID
                    WHERE h.REJ_VHR = @REJ_VHR";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@REJ_VHR", voucherNo);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int sn = 1;
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(sn.ToString());
                            item.SubItems.Add(reader["BAR_CODE"].ToString());
                            item.SubItems.Add(reader["BAR_ITEM"].ToString());
                            item.SubItems.Add(reader["BAR_CTG"].ToString());
                            item.SubItems.Add(reader["BAR_SIZE"].ToString());
                            item.SubItems.Add(reader["BAR_QTY"].ToString());
                            item.SubItems.Add(Convert.ToDecimal(reader["BAR_TAX"]).ToString("0.00"));
                            item.SubItems.Add(Convert.ToDecimal(reader["BAR_MRP"]).ToString("0.00"));
                            item.SubItems.Add(reader["BAR_BATCHID"].ToString());

                            lvwReject.Items.Add(item);
                            sn++;
                        }
                    }
                }
            }

            txtVoucher.Text = voucherNo;
            SetViewOnly(true);
        }

        private void SetViewOnly(bool viewOnly)
        {
            isViewOnly = viewOnly;
            txtBarcode.Enabled = !viewOnly;
            btnOk.Enabled = !viewOnly;
            btnSave.Enabled = !viewOnly;
        }

        private void ResetForm()
        {
            lvwReject.Items.Clear();
            txtVoucher.Text = "";
            txtBarcode.Clear();
            SetViewOnly(false);
            txtBarcode.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
