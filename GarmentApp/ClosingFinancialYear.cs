using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class ClosingFinancialYear : Form
    {
        public event Action FinancialYearChanged;

        public ClosingFinancialYear()
        {
            InitializeComponent();
        }

        private void LoadCurrentYear()
        {
            string query = "SELECT FYR_ID, FYR_NAME FROM GP_FYR WHERE FYR_STATUS = 'Active'";

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCurrentYear.DataSource = dt;
                    cmbCurrentYear.DisplayMember = "FYR_NAME";
                    cmbCurrentYear.ValueMember = "FYR_ID";
                }
            }

            cmbCurrentYear.Enabled = false; // 🔒 User should NOT change current year
        }

        private void LoadAllYears()
        {
            string query = "SELECT FYR_ID, FYR_NAME FROM GP_FYR ORDER BY FYR_START DESC";

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // ✅ Add default option
                    DataRow dr = dt.NewRow();
                    dr["FYR_ID"] = 0;
                    dr["FYR_NAME"] = "--Select Year--";
                    dt.Rows.InsertAt(dr, 0);

                    cmbUpdateYear.DataSource = dt;
                    cmbUpdateYear.DisplayMember = "FYR_NAME";
                    cmbUpdateYear.ValueMember = "FYR_ID";

                    cmbUpdateYear.SelectedIndex = 0;
                }
            }
        }

        private void ClosingFinancialYear_Load(object sender, EventArgs e)
        {
            LoadCurrentYear();     
            LoadAllYears();        
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbUpdateYear.SelectedValue) == 0)
            {
                MessageBox.Show("Please select financial year to activate");
                return;
            }

            int currentYearId = Convert.ToInt32(cmbCurrentYear.SelectedValue);
            int newYearId = Convert.ToInt32(cmbUpdateYear.SelectedValue);
            string newYearName = cmbUpdateYear.Text;

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // 🔴 Close current year
                    SqlCommand cmd1 = new SqlCommand(
                        "UPDATE GP_FYR SET FYR_STATUS='Closed' WHERE FYR_ID=@Id",
                        con, tran);
                    cmd1.Parameters.AddWithValue("@Id", currentYearId);
                    cmd1.ExecuteNonQuery();

                    // 🟢 Activate selected year
                    SqlCommand cmd2 = new SqlCommand(
                        "UPDATE GP_FYR SET FYR_STATUS='Active' WHERE FYR_ID=@Id",
                        con, tran);
                    cmd2.Parameters.AddWithValue("@Id", newYearId);
                    cmd2.ExecuteNonQuery();

                    tran.Commit();

                    MessageBox.Show("Financial Year Updated Successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload
                    LoadCurrentYear();
                    LoadAllYears();

                    GlobalSession.FinancialYearId = newYearId;
                    GlobalSession.YearName = newYearName;
                    FinancialYearChanged?.Invoke();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
