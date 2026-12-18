using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class PaymentTypeMaster : Form
    {
        private int selectedPaymentTypeId = 0;

        public PaymentTypeMaster()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }


        private void PaymentTypeMaster_Load(object sender, EventArgs e)
        {
            cmbPaymentType.Focus();
            btnEdit.Enabled = false;

            lvwPaymentTypeDtls.View = View.Details;
            lvwPaymentTypeDtls.FullRowSelect = true;
            lvwPaymentTypeDtls.GridLines = true;

            lvwPaymentTypeDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwPaymentTypeDtls.Columns.Add("TYPE", 80, HorizontalAlignment.Left);
            lvwPaymentTypeDtls.Columns.Add("PAYMENT NAME", 160, HorizontalAlignment.Left);
            lvwPaymentTypeDtls.Columns.Add("DESCRIPTION", 240, HorizontalAlignment.Left);
            lvwPaymentTypeDtls.Columns.Add("STATUS", 80, HorizontalAlignment.Left);

            cmbPaymentType.SelectedIndex = 0;
            LoadPaymentTypeData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string paymentType = cmbPaymentType.SelectedItem == null ? "" : cmbPaymentType.SelectedItem.ToString().Trim();
            string paymentName = txtPaymentName.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool isActive = chkActive.Checked;

            if (string.IsNullOrEmpty(paymentType))
            {
                MessageBox.Show("Please select payment type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPaymentType.Focus();
                return;
            }

            if (string.IsNullOrEmpty(paymentName))
            {
                MessageBox.Show("Please enter payment name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentName.Focus();
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM GP_PAYMENTTYPE WHERE PYT_TYPE = @PYT_TYPE AND PYT_NAME = @PYT_NAME AND PYT_ID <> @PYT_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@PYT_TYPE", paymentType);
                        checkCmd.Parameters.AddWithValue("@PYT_NAME", paymentName);
                        checkCmd.Parameters.AddWithValue("@PYT_ID", selectedPaymentTypeId);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Payment name already exists for this type.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPaymentName.Focus();
                            return;
                        }
                    }

                    if (selectedPaymentTypeId == 0)
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_InsertPaymentType", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PYT_TYPE", paymentType);
                            cmd.Parameters.AddWithValue("@PYT_NAME", paymentName);
                            cmd.Parameters.AddWithValue("@PYT_DESC", description);
                            cmd.Parameters.AddWithValue("@PYT_ACTIVE", isActive);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Payment type saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_UpdatePaymentType", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PYT_ID", selectedPaymentTypeId);
                            cmd.Parameters.AddWithValue("@PYT_TYPE", paymentType);
                            cmd.Parameters.AddWithValue("@PYT_NAME", paymentName);
                            cmd.Parameters.AddWithValue("@PYT_DESC", description);
                            cmd.Parameters.AddWithValue("@PYT_ACTIVE", isActive);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Payment type updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadPaymentTypeData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ResetForm()
        {
            cmbPaymentType.SelectedIndex = 0;
            txtPaymentName.Clear();
            txtDescription.Clear();
            chkActive.Checked = true;
            selectedPaymentTypeId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
            txtPaymentName.Focus();
        }

        private void LoadPaymentTypeData()
        {
            lvwPaymentTypeDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT PYT_ID, PYT_TYPE, PYT_NAME, PYT_DESC, PYT_ACTIVE FROM GP_PAYMENTTYPE ORDER BY PYT_TYPE, PYT_NAME", con))
            {
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bool isActive = Convert.ToBoolean(reader["PYT_ACTIVE"]);
                        ListViewItem item = new ListViewItem(reader["PYT_ID"].ToString());
                        item.SubItems.Add(reader["PYT_TYPE"].ToString());
                        item.SubItems.Add(reader["PYT_NAME"].ToString());
                        item.SubItems.Add(reader["PYT_DESC"].ToString());
                        item.SubItems.Add(isActive ? "ACTIVE" : "INACTIVE");
                        lvwPaymentTypeDtls.Items.Add(item);
                    }
                }
            }
        }

        private void lvwPaymentTypeDtls_Click(object sender, EventArgs e)
        {
            if (lvwPaymentTypeDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwPaymentTypeDtls.SelectedItems[0];
                selectedPaymentTypeId = int.Parse(item.SubItems[0].Text);
                cmbPaymentType.SelectedItem = item.SubItems[1].Text;
                txtPaymentName.Text = item.SubItems[2].Text;
                txtDescription.Text = item.SubItems[3].Text;
                chkActive.Checked = item.SubItems[4].Text == "ACTIVE";
            }

            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            Fielddisable();
        }

        private void Fielddisable()
        {
            cmbPaymentType.Enabled = false;
            txtPaymentName.Enabled = false;
            txtDescription.Enabled = false;
            chkActive.Enabled = false;
        }

        private void FieldEnable()
        {
            cmbPaymentType.Enabled = true;
            txtPaymentName.Enabled = true;
            txtDescription.Enabled = true;
            chkActive.Enabled = true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            cmbPaymentType.Focus();
        }

        private void cmbPaymentType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPaymentName.Focus();
        }

        private void txtPaymentName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtPaymentName.Text == "")
                {
                    MessageBox.Show("Payment name must not be blank", "warning", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    txtPaymentName.Focus();
                }
                else
                {
                    txtDescription.Focus();

                }
            }
        }

        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }
    }
}
