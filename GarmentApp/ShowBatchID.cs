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
    public partial class ShowBatchID : Form
    {
        public string SelectedBatchID { get; private set; } // Store selected Batch ID
        public ShowBatchID()
        {
            InitializeComponent();
            LoadBatchIDs();
        }

        private void LoadBatchIDs()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT DISTINCT BAR_BATCHID AS BATCHID FROM GP_BARCODE ORDER BY BAR_BATCHID DESC";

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

                        dgvBatchIDs.DataSource = dt; // Display Pack IDs in DataGridView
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
            if (dgvBatchIDs.SelectedRows.Count > 0) // Ensure a row is selected
            {
                SelectedBatchID = dgvBatchIDs.SelectedRows[0].Cells[0].Value.ToString();
                this.DialogResult = DialogResult.OK; // Close form and return OK
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a Pack ID.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvBatchIDs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }
        }


    }
}
