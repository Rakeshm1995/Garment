using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;  // Add this namespace

namespace GarmentApp
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Close the application
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //string username = txtUserName.Text.Trim();
            //string password = txtPassword.Text.Trim();

            //// Validate empty fields
            //if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            //{
            //    MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //// Authenticate user
            //if (AuthenticateUser(username, password))
            //{
            //    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    this.Hide();
            //    Form1 dashboard = new Form1();
            //    dashboard.Show();
            //}
            //else
            //{
            //    MessageBox.Show("Invalid Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Validate empty fields
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Authenticate user first
            if (AuthenticateUser(username, password))
            {
                MessageBox.Show("Login successful!", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // ✅ Set Financial Year (id + name) in Global Session
                SetDefaultFinancialYear();

                //MessageBox.Show("FY Set: " + GlobalSession.FinancialYearId); // debug
                this.Hide();
                Form1 dashboard = new Form1();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(1) FROM GP_USER WHERE USER_NAME = @Username AND USER_PWRD = @PasswordHash";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                // Hash the entered password before comparing
                string hashedPassword = HashPassword(password);
                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count == 1;
            }
        }

        // Hash the password using SHA-256
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private void login_Load(object sender, EventArgs e)
        {
            LoadCompanyName();
        }

        private void LoadCompanyName()
        {
            try
            {
                string query = "SELECT TOP 1 CMP_NAME FROM GP_COMPANY ORDER BY CMP_ID";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        lblCompanyName.Text = result.ToString();
                    else
                        lblCompanyName.Text = "GARMENT PLUS";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading company name: " + ex.Message);
                lblCompanyName.Text = "GARMENT PLUS";
            }

            // 🔹 CENTER ALIGN LABEL ON FORM
            CenterCompanyLabel();
        }

        private void CenterCompanyLabel()
        {
            lblCompanyName.AutoSize = true;
            lblCompanyName.Size = lblCompanyName.PreferredSize; // force an accurate width before centering

            lblCompanyName.Left = (this.ClientSize.Width - lblCompanyName.Width) / 2;
        }

        private void login_Shown(object sender, EventArgs e)
        {
            // Re-center once the form and any font/DPI substitution has fully settled.
            CenterCompanyLabel();
        }

        private void SetDefaultFinancialYear()
        {
            string query = "SELECT TOP 1 FYR_ID, FYR_NAME FROM GP_FYR WHERE FYR_STATUS='Active'";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    GlobalSession.FinancialYearId = Convert.ToInt32(dr["FYR_ID"]);
                    GlobalSession.YearName = dr["FYR_NAME"].ToString();
                }
            }
        }

    }
}
