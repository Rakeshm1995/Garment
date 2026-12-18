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
    public partial class PurchasePopUp : Form
    {
        private const string SearchPlaceholder = "Search Voucher No.";
        private bool suppressSearchTextChanged;

        public string SelectedPurVhr { get; private set; } // Store selected Vhr No

        public PurchasePopUp()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
            LoadPurVhr();
        }

        //private void LoadPurVhr()
        //{
        //    string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
        //    //string query = "SELECT SL_VHRNO FROM JP_SALE ORDER BY SL_VHRNO ASC";
        //    string query = @"
        //                    SELECT PUR_VHR AS VHRNO, CAST(PUR_DATE AS DATE) AS PUR_DATE
        //                    FROM GP_PURCHASE 
        //                    ORDER BY 
        //                    TRY_CAST(RIGHT(PUR_VHR, CHARINDEX('/', REVERSE(PUR_VHR)) - 1) AS INT) DESC";

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand(query, conn))
        //        {
        //            try
        //            {
        //                conn.Open();
        //                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
        //                DataTable dt = new DataTable();
        //                adapter.Fill(dt);

        //                dgvPurDialog.DataSource = dt; // Display Pack IDs in DataGridView
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show("Error: " + ex.Message);
        //            }
        //        }
        //    }
        //}

        private void LoadPurVhr()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            string query = @"
    SELECT PUR_VHR AS VHRNO, FORMAT(PUR_DATE, 'dd-MM-yyyy') AS PUR_DATE
    FROM GP_PURCHASE 
    WHERE FYR_ID = @FYR_ID
    ORDER BY 
    TRY_CAST(RIGHT(PUR_VHR, CHARINDEX('/', REVERSE(PUR_VHR)) - 1) AS INT) DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // ✅ IMPORTANT
                    cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                    try
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvPurDialog.DataSource = dt;
                        SelectFirstVoucherRow();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void SelectFirstVoucherRow()
        {
            if (dgvPurDialog.Rows.Count == 0)
            {
                return;
            }

            dgvPurDialog.ClearSelection();
            dgvPurDialog.CurrentCell = dgvPurDialog.Rows[0].Cells["VHRNO"];
            dgvPurDialog.Rows[0].Selected = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvPurDialog.SelectedRows.Count > 0
                ? dgvPurDialog.SelectedRows[0]
                : (dgvPurDialog.CurrentRow != null && dgvPurDialog.CurrentRow.Selected ? dgvPurDialog.CurrentRow : null);

            if (row == null || row.IsNewRow)
            {
                return;
            }

            object voucherValue = row.Cells["VHRNO"].Value;
            if (voucherValue == null)
            {
                return;
            }

            SelectedPurVhr = voucherValue.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void dgvPurDialog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnOK_Click(sender, e);
            }
        }

        private void SelectVoucherAndClose(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvPurDialog.Rows.Count || dgvPurDialog.Rows[rowIndex].IsNewRow)
            {
                return;
            }

            dgvPurDialog.ClearSelection();
            dgvPurDialog.CurrentCell = dgvPurDialog.Rows[rowIndex].Cells["VHRNO"];
            dgvPurDialog.Rows[rowIndex].Selected = true;
            btnOK_Click(this, EventArgs.Empty);
        }

        private void dgvPurDialog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectVoucherAndClose(e.RowIndex);
        }

        private void dgvPurDialog_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SelectVoucherAndClose(e.RowIndex);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (suppressSearchTextChanged || txtSearch.Text == SearchPlaceholder || string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                return;
            }

            string searchValue = txtSearch.Text.Trim();
            DataGridViewRow match = null;

            foreach (DataGridViewRow row in dgvPurDialog.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString().IndexOf(searchValue, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    match = row;
                    break;
                }
            }

            dgvPurDialog.ClearSelection();
            if (match == null)
            {
                return;
            }

            dgvPurDialog.CurrentCell = match.Cells[0];
            match.Selected = true;

            int displayedRows = dgvPurDialog.DisplayedRowCount(false);
            int lastScrollableIndex = Math.Max(0, dgvPurDialog.Rows.Count - displayedRows);
            dgvPurDialog.FirstDisplayedScrollingRowIndex = Math.Min(match.Index, lastScrollableIndex);
        }

        private void PurchasePopUp_Load(object sender, EventArgs e)
        {
            SetSearchPlaceholder();
        }

        private void SetSearchPlaceholder()
        {
            suppressSearchTextChanged = true;
            txtSearch.Text = SearchPlaceholder;
            txtSearch.ForeColor = Color.Blue;
            suppressSearchTextChanged = false;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == SearchPlaceholder)
            {
                suppressSearchTextChanged = true;
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
                suppressSearchTextChanged = false;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                SetSearchPlaceholder();
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnOK_Click(sender, e);
            }
        }
    }
}
