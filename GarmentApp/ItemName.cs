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
    public partial class ItemName : Form
    {
        public ItemName()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void ItemName_Load(object sender, EventArgs e)
        {
            txtSearchKey.Focus();
            LoadItemNames();
        }

        List<ListViewItem> allItem = new List<ListViewItem>();
        public string SelectedItem { get; private set; }

        private void LoadItemNames()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            string query = "SELECT ITEM_ID, ITEM_NAME, ITEM_CTG, ITEM_DESC FROM GP_ITEM";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                lvwData.View = View.Details;
                lvwData.FullRowSelect = true;
                lvwData.GridLines = true;

                lvwData.Columns.Clear();
                lvwData.Columns.Add("ID", 0);
                lvwData.Columns.Add("Item Name", 250);
                lvwData.Columns.Add("Category", 150);
                lvwData.Columns.Add("Desc", 0);

                lvwData.Items.Clear();
                allItem.Clear();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["ITEM_ID"].ToString());
                    item.SubItems.Add(reader["ITEM_NAME"].ToString());
                    item.SubItems.Add(reader["ITEM_CTG"].ToString());
                    item.SubItems.Add(reader["ITEM_DESC"].ToString());
                    allItem.Add(item);
                }

                lvwData.Items.AddRange(allItem.ToArray());
            }
        }

        private void txtSearchKey_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchKey.Text.Trim().ToLower();

            lvwData.Items.Clear();

            foreach (var item in allItem)
            {
                if (item.SubItems[1].Text.ToLower().Contains(searchText))
                {
                    lvwData.Items.Add((ListViewItem)item.Clone());
                }
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (lvwData.SelectedItems.Count > 0)
            {
                SelectedItem = lvwData.SelectedItems[0].SubItems[1].Text; // Medicine Name column
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a Item.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lvwData_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnOk_Click(sender, e);
        }

        private void txtSearchKey_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                if (lvwData.Items.Count > 0) // if listview has rows
                {
                    lvwData.Focus();
                    lvwData.Items[0].Selected = true;
                    lvwData.Items[0].Focused = true;
                }
                e.Handled = true;
            }
        }


    }
}
