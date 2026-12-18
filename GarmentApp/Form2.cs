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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace GarmentApp
{
    public partial class SwitchFinancialYear : Form
    {
        public event Action FinancialYearSwitched;

        public SwitchFinancialYear()
        {
            InitializeComponent();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            //int selectedYearId = Convert.ToInt32(cmbYear.SelectedValue);

            //// Store globally
            //GlobalSession.FinancialYearId = selectedYearId;

            //MessageBox.Show("Financial Year Switched Successfully");

            if (cmbYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a financial year");
                return;
            }

            GlobalSession.FinancialYearId = Convert.ToInt32(cmbYear.SelectedValue);
            GlobalSession.YearName = cmbYear.Text;

            FinancialYearSwitched?.Invoke();

            MessageBox.Show(
    "Financial Year Switched Successfully",
    "Success",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }

        private void SwitchFinancialYear_Load(object sender, EventArgs e)
        {
            LoadFinancialYears();
        }

        private void LoadFinancialYears()
        {
            string query = "SELECT FYR_ID, FYR_NAME FROM GP_FYR ORDER BY FYR_START DESC";

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // ✅ ADD DEFAULT ROW
                    DataRow dr = dt.NewRow();
                    dr["FYR_ID"] = 0;
                    dr["FYR_NAME"] = "--Select Year--";
                    dt.Rows.InsertAt(dr, 0);

                    cmbYear.DataSource = dt;
                    cmbYear.DisplayMember = "FYR_NAME";
                    cmbYear.ValueMember = "FYR_ID";

                    cmbYear.SelectedIndex = 0; // ✅ default select
                }
            }
        }
    }
}
