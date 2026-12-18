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
    public partial class ReturnProcess : Form
    {
        public ReturnProcess()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void ReturnProcess_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            txtRentOutID.Focus();

            //ListView columns
            lvwRtnItemDetails.View = View.Details;
            lvwRtnItemDetails.FullRowSelect = true;
            lvwRtnItemDetails.GridLines = true;

            //Add Columns
            lvwRtnItemDetails.Columns.Add("SN", 40, HorizontalAlignment.Left);
            lvwRtnItemDetails.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwRtnItemDetails.Columns.Add("ITEM NAME", 110, HorizontalAlignment.Left);
            lvwRtnItemDetails.Columns.Add("GENDER", 80, HorizontalAlignment.Left);
            lvwRtnItemDetails.Columns.Add("SIZE", 80, HorizontalAlignment.Left);
            lvwRtnItemDetails.Columns.Add("COLOR", 100, HorizontalAlignment.Right);
            lvwRtnItemDetails.Columns.Add("RENTAL PRICE", 100, HorizontalAlignment.Right);
            lvwRtnItemDetails.Columns.Add("ADV. DEPOSIT", 100, HorizontalAlignment.Right);
            lvwRtnItemDetails.Columns.Add("STATUS", 80, HorizontalAlignment.Right);
            lvwRtnItemDetails.Columns.Add("BOOKING DATE", 150, HorizontalAlignment.Right);

            btnUpdate.Enabled = false;
        }
    }
}
