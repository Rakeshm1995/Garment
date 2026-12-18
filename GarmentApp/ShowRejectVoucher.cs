using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class ShowRejectVoucher : Form
    {
        private const string SearchPlaceholder = "Search Voucher No.";
        private bool suppressSearchTextChanged;

        public string SelectedRejectVhr { get; private set; }

        public ShowRejectVoucher()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
            LoadRejectVouchers();
            SetSearchPlaceholder();
        }

        private void LoadRejectVouchers()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = @"
                SELECT REJ_VHR AS VHRNO, FORMAT(REJ_DATE, 'dd-MM-yyyy') AS REJ_DATE
                FROM GP_REJECTVOUCHER
                WHERE FYR_ID = @FYR_ID
                ORDER BY TRY_CAST(RIGHT(REJ_VHR, CHARINDEX('/', REVERSE(REJ_VHR)) - 1) AS INT) DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FYR_ID", GlobalSession.FinancialYearId);

                    try
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvRejectVhr.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dgvRejectVhr.SelectedRows.Count > 0)
            {
                SelectedRejectVhr = dgvRejectVhr.SelectedRows[0].Cells["VHRNO"].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a voucher.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvRejectVhr_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }
        }

        private void dgvRejectVhr_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            dgvRejectVhr.ClearSelection();
            dgvRejectVhr.Rows[e.RowIndex].Selected = true;
            btnOK_Click(sender, e);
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (suppressSearchTextChanged || txtSearch.Text == SearchPlaceholder || string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                return;
            }

            string searchValue = txtSearch.Text.Trim();
            DataGridViewRow match = null;

            foreach (DataGridViewRow row in dgvRejectVhr.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["VHRNO"].Value != null &&
                    row.Cells["VHRNO"].Value.ToString().IndexOf(searchValue, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    match = row;
                    break;
                }
            }

            dgvRejectVhr.ClearSelection();
            if (match == null)
            {
                return;
            }

            dgvRejectVhr.CurrentCell = match.Cells["VHRNO"];
            match.Selected = true;

            int displayedRows = dgvRejectVhr.DisplayedRowCount(false);
            int lastScrollableIndex = Math.Max(0, dgvRejectVhr.Rows.Count - displayedRows);
            dgvRejectVhr.FirstDisplayedScrollingRowIndex = Math.Min(match.Index, lastScrollableIndex);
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
