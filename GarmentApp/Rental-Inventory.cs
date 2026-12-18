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
    public partial class Rental_Inventory : Form
    {
        public Rental_Inventory()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void Rental_Inventory_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Today;
            txtItemName.Focus();
            //LoadPartyName();
            //LoadItemName();

            //ListView columns
            lvwRentalItem.View = View.Details;
            lvwRentalItem.FullRowSelect = true;
            lvwRentalItem.GridLines = true;

            //Add Columns
            lvwRentalItem.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwRentalItem.Columns.Add("ITEM NAME", 150, HorizontalAlignment.Left);
            lvwRentalItem.Columns.Add("GENDER", 70, HorizontalAlignment.Left);
            lvwRentalItem.Columns.Add("SIZE", 80, HorizontalAlignment.Left);
            lvwRentalItem.Columns.Add("COLOR", 80, HorizontalAlignment.Left);
            lvwRentalItem.Columns.Add("RENTAL PRICE", 100, HorizontalAlignment.Right);
            lvwRentalItem.Columns.Add("SECURITY DEPOSIT", 120, HorizontalAlignment.Right);
            lvwRentalItem.Columns.Add("PIECES", 60, HorizontalAlignment.Right);
            lvwRentalItem.Columns.Add("STATUS", 60, HorizontalAlignment.Right);

            cmbGender.Items.Insert(0, "-- SELECT GENDER --");
            cmbGender.SelectedIndex = 0;

            cmbSize.Items.Insert(0, "-- SELECT SIZE --");
            cmbSize.SelectedIndex = 0;

            cmbStatus.Items.Insert(0, "-- SELECT STATUS --");
            cmbStatus.SelectedIndex = 0;



            btnUpdate.Enabled = false;
        }
    }
}
