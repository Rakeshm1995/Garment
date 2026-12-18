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

namespace GarmentApp
{
    public partial class Booking : Form
    {
        public Booking()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            txtItemcode.Focus();

            //ListView columns
            lvwItemDetails.View = View.Details;
            lvwItemDetails.FullRowSelect = true;
            lvwItemDetails.GridLines = true;

            //Add Columns
            lvwItemDetails.Columns.Add("SN", 40, HorizontalAlignment.Left);
            lvwItemDetails.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwItemDetails.Columns.Add("ITEM NAME", 110, HorizontalAlignment.Left);
            lvwItemDetails.Columns.Add("GENDER", 80, HorizontalAlignment.Left);
            lvwItemDetails.Columns.Add("SIZE", 80, HorizontalAlignment.Left);
            lvwItemDetails.Columns.Add("COLOR", 100, HorizontalAlignment.Right);
            lvwItemDetails.Columns.Add("RENTAL PRICE", 100, HorizontalAlignment.Right);
            lvwItemDetails.Columns.Add("ADV. DEPOSIT", 100, HorizontalAlignment.Right);
            lvwItemDetails.Columns.Add("STATUS", 80, HorizontalAlignment.Right);
            lvwItemDetails.Columns.Add("BOOKING DATE", 150, HorizontalAlignment.Right);

            cmbStatus.Items.Insert(0, "-- SELECT STATUS --");
            cmbStatus.SelectedIndex = 0;


            btnUpdate.Enabled = false;
        }
    }
}
