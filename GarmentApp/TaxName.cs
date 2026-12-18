using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class TaxName : Form
    {
        public string SelectedTaxPer { get; private set; }

        public TaxName()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
            LoadTaxes();
        }

        private void LoadTaxes()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT TAX_PER FROM GP_TAX WHERE TAX_PER IS NOT NULL ORDER BY TAX_PER";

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

                        dgvTax.DataSource = dt;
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
            if (dgvTax.SelectedRows.Count > 0)
            {
                SelectedTaxPer = dgvTax.SelectedRows[0].Cells[0].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a Tax.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvTax_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
