using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class SizeName : Form
    {
        public string SelectedSize { get; private set; }

        public SizeName()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
            LoadSizes();
        }

        private void LoadSizes()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT SIZE_NAME FROM GP_SIZE WHERE SIZE_NAME IS NOT NULL AND SIZE_NAME <> '' ORDER BY SIZE_NAME";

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

                        dgvSize.DataSource = dt;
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
            if (dgvSize.SelectedRows.Count > 0)
            {
                SelectedSize = dgvSize.SelectedRows[0].Cells[0].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a Size.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
