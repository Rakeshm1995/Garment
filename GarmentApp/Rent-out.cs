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
    public partial class Rent_out : Form
    {
        public Rent_out()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Rent_out_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            txtBookingID.Focus();

            //ListView columns
            lvwPickupItemDetails.View = View.Details;
            lvwPickupItemDetails.FullRowSelect = true;
            lvwPickupItemDetails.GridLines = true;

            //Add Columns
            lvwPickupItemDetails.Columns.Add("SN", 40, HorizontalAlignment.Left);
            lvwPickupItemDetails.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwPickupItemDetails.Columns.Add("ITEM NAME", 110, HorizontalAlignment.Left);
            lvwPickupItemDetails.Columns.Add("GENDER", 80, HorizontalAlignment.Left);
            lvwPickupItemDetails.Columns.Add("SIZE", 80, HorizontalAlignment.Left);
            lvwPickupItemDetails.Columns.Add("COLOR", 100, HorizontalAlignment.Right);
            lvwPickupItemDetails.Columns.Add("RENTAL PRICE", 100, HorizontalAlignment.Right);
            lvwPickupItemDetails.Columns.Add("ADV. DEPOSIT", 100, HorizontalAlignment.Right);
            lvwPickupItemDetails.Columns.Add("STATUS", 80, HorizontalAlignment.Right);
            lvwPickupItemDetails.Columns.Add("BOOKING DATE", 150, HorizontalAlignment.Right);

            btnUpdate.Enabled = false;
        }
    }
}
