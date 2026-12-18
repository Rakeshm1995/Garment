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
    public partial class User : Form
    {
        private int selectedUserId = 0;
        public User()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        public class UserData
        {
            public string UserName { get; set; }
            public string FullName { get; set; }
            public string Mobile { get; set; }
            public string Role { get; set; }
            public string Password { get; set; }
            public string ConfirmPassword { get; set; }
            public string Address { get; set; }
            public string Description { get; set; }
        }
        private Dictionary<int, UserData> userStore = new Dictionary<int, UserData>();


        private void User_Load(object sender, EventArgs e)
        {
            txtUserName.Focus();
            btnEdit.Enabled = false;
            LoadUserData();

            //txtPassword.PasswordChar = '*'; // or '•'
            //txtConPassword.PasswordChar = '*'; // or '•'

            //ListView columns
            lvwUserDtls.View = View.Details;
            lvwUserDtls.FullRowSelect = true;
            lvwUserDtls.GridLines = true;

            //Add Columns
            lvwUserDtls.Columns.Add("ID", 0, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("USER NAME", 120, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("FULL NAME", 150, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("MOB NO", 100, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("ROLE", 80, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("PASSWORD", 100, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("CONF-PASSWORD", 120, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("ADDRESS", 220, HorizontalAlignment.Left);
            lvwUserDtls.Columns.Add("DESCRIPTION", 220, HorizontalAlignment.Left);

            cmbRole.Items.Insert(0, "-- SELECT ROLE --");
            cmbRole.SelectedIndex = 0;
        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtUserName.Text == "")
                {
                    MessageBox.Show("Please enter user name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtUserName.Focus();
                    return;
                }
                txtFullName.Focus();
            }
        }

        private void txtFullName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtFullName.Text == "")
                {
                    MessageBox.Show("Please enter full name", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtFullName.Focus();
                    return;
                }
                txtMob.Focus();
            }
        }

        private void txtMob_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMob.Text == "" || txtMob.Text.Length != 10)
                {
                    MessageBox.Show("Please enter a valid 10 digit mobile number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMob.Focus();
                    return;
                }
                cmbRole.Focus();
            }
        }

        private void cmbRole_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbRole.Text == "" || cmbRole.Text == "-- SELECT ROLE --")
                {
                    MessageBox.Show("Please select roll", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbRole.Focus();
                    return;
                }
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtPassword.Text == "")
                {
                    MessageBox.Show("Please enter password", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Focus();
                    return;
                }
                if (txtPassword.Text.Length > 10)
                {
                    MessageBox.Show("Password should not be more than 10 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }
                txtConPassword.Focus();
            }
        }

        private void txtConPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtConPassword.Text == "")
                {
                    MessageBox.Show("Please enter confirm password", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtConPassword.Focus();
                    return;
                }

                if (txtPassword.Text != txtConPassword.Text)
                {
                    MessageBox.Show("Passwords do not match!", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtConPassword.Clear();
                    txtConPassword.Focus();
                    return;
                }

                txtAddress.Focus();
            }
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtAddress.Text == "")
                {
                    MessageBox.Show("Please enter address", "warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAddress.Focus();
                    return;
                }
                txtDesc.Focus();
            }
        }

        private void txtDesc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

        private void txtUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control characters like Backspace
            if (char.IsControl(e.KeyChar))
                return;

            // Allow only letters and digits
            if (!char.IsLetterOrDigit(e.KeyChar))
            {
                MessageBox.Show("Only letters and digits are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true; // Block the character
            }
        }

        private void txtFullName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Backspace and other control characters
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow letters and space
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Cancel the key press

                // Show alert
                MessageBox.Show("Only letters and space are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtMob_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if input is not a digit or control key
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Block non-numeric input

                // Show alert message
                MessageBox.Show("Only digits are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Restrict to 10 digits
            if (txtMob.Text.Length >= 10 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Prevent further input

                // Optional alert for exceeding 10 digits
                MessageBox.Show("Mobile number cannot exceed 10 digits.", "Input Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            // Allow control characters like backspace
            if (char.IsControl(ch))
            {
                return;
            }

            // Allow letters, digits, comma, slash, and hyphen
            if (!char.IsLetterOrDigit(ch) && ch != ',' && ch != '/' && ch != '-' && e.KeyChar != ' ')
            {
                e.Handled = true; // Block the character
                MessageBox.Show("Only letters, digits, space, comma (,), slash (/), and hyphen (-) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtDesc_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            // Allow control characters like backspace
            if (char.IsControl(ch))
            {
                return;
            }

            // Allow letters, digits, comma, slash, and hyphen
            if (!char.IsLetterOrDigit(ch) && ch != ',' && ch != '/' && ch != '-' && e.KeyChar != ' ')
            {
                e.Handled = true; // Block the character
                MessageBox.Show("Only letters, digits, space, comma (,), slash (/), and hyphen (-) are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys like Backspace
            if (char.IsControl(e.KeyChar))
                return;

            // Allow letters, digits, and common password symbols
            if (!char.IsLetterOrDigit(e.KeyChar) &&
                !"@#$%^&*()-_=+[]{};:,.<>?/\\|`~!\"'".Contains(e.KeyChar))
            {
                MessageBox.Show("Invalid character for password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true; // Block character
            }
        }

        private void txtConPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys like Backspace
            if (char.IsControl(e.KeyChar))
                return;

            // Allow letters, digits, and common password symbols
            if (!char.IsLetterOrDigit(e.KeyChar) &&
                !"@#$%^&*()-_=+[]{};:,.<>?/\\|`~!\"'".Contains(e.KeyChar))
            {
                MessageBox.Show("Invalid character for password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true; // Block character
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtConPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                txtConPassword.UseSystemPasswordChar = true;
            }
        }

        private void ResetForm()
        {
            txtUserName.Clear();
            txtFullName.Clear();
            txtMob.Clear();
            cmbRole.SelectedIndex = -1;
            cmbRole.Text = "-- SELECT ROLE --";
            txtPassword.Clear();
            txtConPassword.Clear();
            txtAddress.Clear();
            txtDesc.Clear();
            txtUserName.Focus();
            selectedUserId = 0;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            FieldEnable();
        }

        private void LoadUserData()
        {
            lvwUserDtls.Items.Clear();

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT USER_ID, USER_NAME, USER_FULLNAME, USER_MOB, USER_ROLE, USER_PWRD, USER_CONFPWRD, USER_ADDRESS, PTY_DESC FROM GP_USER ORDER BY USER_NAME", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    //ListViewItem item = new ListViewItem(reader["USER_ID"].ToString());
                    //item.SubItems.Add(reader["USER_NAME"].ToString());
                    //item.SubItems.Add(reader["USER_FULLNAME"].ToString());
                    //item.SubItems.Add(reader["USER_MOB"].ToString());
                    //item.SubItems.Add(reader["USER_ROLE"].ToString());
                    ////item.SubItems.Add(reader["USER_PWRD"].ToString());
                    ////item.SubItems.Add(reader["USER_CONFPWRD"].ToString());
                    //item.SubItems.Add(new string('*', reader["USER_PWRD"].ToString().Length));
                    //item.SubItems.Add(new string('*', reader["USER_CONFPWRD"].ToString().Length));

                    //item.SubItems.Add(reader["USER_ADDRESS"].ToString());
                    //item.SubItems.Add(reader["PTY_DESC"].ToString());
                    //lvwUserDtls.Items.Add(item);
                    int userId = int.Parse(reader["USER_ID"].ToString());

                    // Add masked data to ListView
                    ListViewItem item = new ListViewItem(userId.ToString());
                    item.SubItems.Add(reader["USER_NAME"].ToString());
                    item.SubItems.Add(reader["USER_FULLNAME"].ToString());
                    item.SubItems.Add(reader["USER_MOB"].ToString());
                    item.SubItems.Add(reader["USER_ROLE"].ToString());
                    item.SubItems.Add("********"); // Masked password
                    item.SubItems.Add("********"); // Masked confirm password
                    item.SubItems.Add(reader["USER_ADDRESS"].ToString());
                    item.SubItems.Add(reader["PTY_DESC"].ToString());
                    lvwUserDtls.Items.Add(item);

                    // Store actual data
                    userStore[userId] = new UserData
                    {
                        UserName = reader["USER_NAME"].ToString(),
                        FullName = reader["USER_FULLNAME"].ToString(),
                        Mobile = reader["USER_MOB"].ToString(),
                        Role = reader["USER_ROLE"].ToString(),
                        Password = reader["USER_PWRD"].ToString(),
                        ConfirmPassword = reader["USER_CONFPWRD"].ToString(),
                        Address = reader["USER_ADDRESS"].ToString(),
                        Description = reader["PTY_DESC"].ToString()
                    };
                }

                reader.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string mob = txtMob.Text.Trim();
            string role = cmbRole.Text.Trim();
            string pswrd = txtPassword.Text.Trim();
            string conPwd = txtConPassword.Text.Trim();
            string address = txtAddress.Text.Trim();
            string description = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Please enter user name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please enter full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }
            if (string.IsNullOrEmpty(mob))
            {
                MessageBox.Show("Please enter mobile no.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMob.Focus();
                return;
            }
            if (string.IsNullOrEmpty(role) || role == "-- SELECT ROLE --")
            {
                MessageBox.Show("Please select role.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return;
            }
            if (string.IsNullOrEmpty(pswrd))
            {
                MessageBox.Show("Please enter password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            if (string.IsNullOrEmpty(conPwd))
            {
                MessageBox.Show("Please enter confirm password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConPassword.Focus();
                return;
            }
            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Please enter address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return;
            }

            // Check if passwords match
            if (pswrd != conPwd)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConPassword.Focus();
                return;
            }

            // Hash the passwords
            string hashedPassword = HashPassword(pswrd);
            string hashedConfirmPassword = HashPassword(conPwd);

            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd;

                    //// Check if item already exists
                    //string checkQuery = "SELECT COUNT(*) FROM GP_USER WHERE USER_NAME = @USER_NAME AND USER_ID <> @USER_ID";
                    //using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    //{
                    //    checkCmd.Parameters.AddWithValue("@USER_NAME", userName);
                    //    checkCmd.Parameters.AddWithValue("@USER_ID", selectedUserId);  // 0 for new, actual ID for edit
                    //    int count = (int)checkCmd.ExecuteScalar();

                    //    if (count > 0)
                    //    {
                    //        MessageBox.Show("User name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //        txtUserName.Focus();
                    //        return;
                    //    }
                    //}
                    // 1. Check duplicate USER_NAME
                    string checkUserNameQuery = "SELECT COUNT(*) FROM GP_USER WHERE USER_NAME = @USER_NAME AND USER_ID <> @USER_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkUserNameQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@USER_NAME", userName);
                        checkCmd.Parameters.AddWithValue("@USER_ID", selectedUserId);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("User name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtUserName.Focus();
                            return;
                        }
                    }

                    // 2. Check duplicate USER_FULLNAME
                    string checkFullNameQuery = "SELECT COUNT(*) FROM GP_USER WHERE USER_FULLNAME = @USER_FULLNAME AND USER_ID <> @USER_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkFullNameQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@USER_FULLNAME", fullName);
                        checkCmd.Parameters.AddWithValue("@USER_ID", selectedUserId);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Full name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtFullName.Focus();
                            return;
                        }
                    }

                    // 3. Check duplicate USER_MOB
                    string checkMobileQuery = "SELECT COUNT(*) FROM GP_USER WHERE USER_MOB = @USER_MOB AND USER_ID <> @USER_ID";
                    using (SqlCommand checkCmd = new SqlCommand(checkMobileQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@USER_MOB", mob);
                        checkCmd.Parameters.AddWithValue("@USER_ID", selectedUserId);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Mobile number already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtMob.Focus();
                            return;
                        }
                    }


                    if (selectedUserId == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand("sp_InsertUser", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@USER_NAME", userName);
                        cmd.Parameters.AddWithValue("@USER_FULLNAME", fullName);
                        cmd.Parameters.AddWithValue("@USER_MOB", mob);
                        cmd.Parameters.AddWithValue("@USER_ROLE", role);
                        cmd.Parameters.AddWithValue("@USER_PWRD", hashedPassword);
                        cmd.Parameters.AddWithValue("@USER_CONFPWRD", hashedConfirmPassword);
                        cmd.Parameters.AddWithValue("@USER_ADDRESS", address);
                        cmd.Parameters.AddWithValue("@PTY_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("User saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand("sp_UpdateUser", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@USER_ID", selectedUserId);
                        cmd.Parameters.AddWithValue("@USER_NAME", userName);
                        cmd.Parameters.AddWithValue("@USER_FULLNAME", fullName);
                        cmd.Parameters.AddWithValue("@USER_MOB", mob);
                        cmd.Parameters.AddWithValue("@USER_ROLE", role);
                        cmd.Parameters.AddWithValue("@USER_PWRD", hashedPassword);
                        cmd.Parameters.AddWithValue("@USER_CONFPWRD", hashedConfirmPassword);
                        cmd.Parameters.AddWithValue("@USER_ADDRESS", address);
                        cmd.Parameters.AddWithValue("@PTY_DESC", description);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadUserData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }


        private void lvwUserDtls_Click(object sender, EventArgs e)
        {
            //if (lvwUserDtls.SelectedItems.Count > 0)
            //{
            //    ListViewItem item = lvwUserDtls.SelectedItems[0];
            //    selectedUserId = int.Parse(item.SubItems[0].Text);
            //    txtUserName.Text = item.SubItems[1].Text;
            //    txtFullName.Text = item.SubItems[2].Text;
            //    txtMob.Text = item.SubItems[3].Text;
            //    cmbRole.Text = item.SubItems[4].Text;
            //    txtPassword.Text = item.SubItems[5].Text;
            //    txtConPassword.Text = item.SubItems[6].Text;
            //    txtAddress.Text = item.SubItems[7].Text;
            //    txtDesc.Text = item.SubItems[8].Text;
            //}
            //btnEdit.Enabled = true;
            //btnSave.Enabled = false;
            //Fielddisable();
            if (lvwUserDtls.SelectedItems.Count > 0)
            {
                ListViewItem item = lvwUserDtls.SelectedItems[0];
                selectedUserId = int.Parse(item.SubItems[0].Text);

                if (userStore.ContainsKey(selectedUserId))
                {
                    var user = userStore[selectedUserId];
                    txtUserName.Text = user.UserName;
                    txtFullName.Text = user.FullName;
                    txtMob.Text = user.Mobile;
                    cmbRole.Text = user.Role;
                    txtPassword.Text = user.Password;
                    txtConPassword.Text = user.ConfirmPassword;
                    txtAddress.Text = user.Address;
                    txtDesc.Text = user.Description;
                }

                btnEdit.Enabled = true;
                btnSave.Enabled = false;
                Fielddisable();
            }
        }

        public static class Common
        {
            public static void EnableControl(Control[] controls, bool enabled)
            {
                foreach (Control control in controls)
                {
                    control.Enabled = enabled;
                }
            }
        }

        private void Fielddisable()
        {
            Common.EnableControl(new Control[] { txtUserName, txtFullName, txtMob, cmbRole, txtPassword, txtConPassword, txtAddress, txtDesc, chkShowPassword }, false);
        }

        private void FieldEnable()
        {
            Common.EnableControl(new Control[] { txtUserName, txtFullName, txtMob, cmbRole, txtPassword, txtConPassword, txtAddress, txtDesc, chkShowPassword }, true);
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
            txtUserName.Focus();
        }
    }
}
