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
    public partial class BulkSalePopUp : Form
    {
        public string SelectedBulkSaleVhr { get; private set; } // Store selected Vhr No

        public BulkSalePopUp()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
            LoadBulkSaleVhr();
        }

        private void LoadBulkSaleVhr()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            //string query = "SELECT SL_VHRNO FROM JP_SALE ORDER BY SL_VHRNO ASC";
            string query = @"
                            SELECT BSL_VHR AS VHRNO 
                            FROM GP_BULK_SALE 
                            ORDER BY 
                            TRY_CAST(RIGHT(BSL_VHR, CHARINDEX('/', REVERSE(BSL_VHR)) - 1) AS INT) DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvBulkDialog.DataSource = dt; // Display Pack IDs in DataGridView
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
            if (dgvBulkDialog.CurrentRow != null)
            {
                SelectedBulkSaleVhr = dgvBulkDialog.CurrentRow.Cells["VHRNO"].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void dgvBulkDialog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchValue = txtSearch.Text.Trim().ToLower();

            dgvBulkDialog.ClearSelection(); // 👈 Clear previous selections first

            foreach (DataGridViewRow row in dgvBulkDialog.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString().ToLower().Contains(searchValue))
                {
                    row.Selected = true;
                    dgvBulkDialog.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void BulkSalePopUp_Load(object sender, EventArgs e)
        {
            txtSearch.Text = "SEARCH";
            txtSearch.ForeColor = Color.Blue;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "SEARCH")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "SEARCH";
                txtSearch.ForeColor = Color.Blue;
            }
        }

    }
}
