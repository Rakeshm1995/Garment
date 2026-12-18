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
    public partial class RentalCalender : Form
    {
        public RentalCalender()
        {
            InitializeComponent();
        }

        private void RentalCalender_Load(object sender, EventArgs e)
        {
            //Add Columns for Available
            lvwAvailable.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwAvailable.Columns.Add("ITEM NAME", 150, HorizontalAlignment.Left);
            lvwAvailable.Columns.Add("GENDER", 70, HorizontalAlignment.Left);
            lvwAvailable.Columns.Add("SIZE", 80, HorizontalAlignment.Left);

            //Add Columns for Booked
            lvwBooked.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwBooked.Columns.Add("ITEM NAME", 150, HorizontalAlignment.Left);
            lvwBooked.Columns.Add("GENDER", 70, HorizontalAlignment.Left);
            lvwBooked.Columns.Add("SIZE", 80, HorizontalAlignment.Left);

            //Add Columns for Rented
            lvwRented.Columns.Add("ITEM-CODE", 80, HorizontalAlignment.Left);
            lvwRented.Columns.Add("ITEM NAME", 150, HorizontalAlignment.Left);
            lvwRented.Columns.Add("GENDER", 70, HorizontalAlignment.Left);
            lvwRented.Columns.Add("SIZE", 80, HorizontalAlignment.Left);

            cmbGender.Items.Insert(0, "-- SELECT GENDER --");
            cmbGender.SelectedIndex = 0;

            cmbSize.Items.Insert(0, "-- SELECT SIZE --");
            cmbSize.SelectedIndex = 0;
        }
    }
}
