namespace GarmentApp
{
    partial class Rent_out
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBookingID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRentOutID = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtMob = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lvwPickupItemDetails = new System.Windows.Forms.ListView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbUPI = new System.Windows.Forms.ComboBox();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.chkCard = new System.Windows.Forms.CheckBox();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.chkUPI = new System.Windows.Forms.CheckBox();
            this.txtUPI = new System.Windows.Forms.TextBox();
            this.chkCash = new System.Windows.Forms.CheckBox();
            this.cmbCard = new System.Windows.Forms.ComboBox();
            this.txtCard = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtRefund = new System.Windows.Forms.TextBox();
            this.txtRemPrice = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTotAdv = new System.Windows.Forms.TextBox();
            this.txtTotRentalPrice = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.PowderBlue;
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtBookingID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtRentOutID);
            this.groupBox1.Controls.Add(this.dtpDate);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.txtMob);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(0, -1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1259, 156);
            this.groupBox1.TabIndex = 72;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CUSTOMER DETAILS";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(77, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(13, 15);
            this.label4.TabIndex = 75;
            this.label4.Text = "*";
            // 
            // txtBookingID
            // 
            this.txtBookingID.Location = new System.Drawing.Point(91, 25);
            this.txtBookingID.Name = "txtBookingID";
            this.txtBookingID.Size = new System.Drawing.Size(179, 20);
            this.txtBookingID.TabIndex = 74;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 73;
            this.label5.Text = "BOOKING ID";
            // 
            // txtRentOutID
            // 
            this.txtRentOutID.Location = new System.Drawing.Point(754, 19);
            this.txtRentOutID.Name = "txtRentOutID";
            this.txtRentOutID.ReadOnly = true;
            this.txtRentOutID.Size = new System.Drawing.Size(140, 20);
            this.txtRentOutID.TabIndex = 15;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Enabled = false;
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(938, 18);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(107, 20);
            this.dtpDate.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(669, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 15);
            this.label7.TabIndex = 13;
            this.label7.Text = "RENT-OUT ID #";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(900, 21);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 15);
            this.label8.TabIndex = 14;
            this.label8.Text = "DATE";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(91, 104);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(179, 45);
            this.txtAddress.TabIndex = 6;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(91, 78);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(179, 20);
            this.txtName.TabIndex = 5;
            // 
            // txtMob
            // 
            this.txtMob.Location = new System.Drawing.Point(91, 52);
            this.txtMob.Name = "txtMob";
            this.txtMob.Size = new System.Drawing.Size(179, 20);
            this.txtMob.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "MOBILE NO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "CUST NAME";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "ADDRESS";
            // 
            // lvwPickupItemDetails
            // 
            this.lvwPickupItemDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwPickupItemDetails.BackColor = System.Drawing.Color.MintCream;
            this.lvwPickupItemDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvwPickupItemDetails.FullRowSelect = true;
            this.lvwPickupItemDetails.GridLines = true;
            this.lvwPickupItemDetails.Location = new System.Drawing.Point(-2, 16);
            this.lvwPickupItemDetails.Name = "lvwPickupItemDetails";
            this.lvwPickupItemDetails.Size = new System.Drawing.Size(1253, 186);
            this.lvwPickupItemDetails.TabIndex = 74;
            this.lvwPickupItemDetails.UseCompatibleStateImageBehavior = false;
            this.lvwPickupItemDetails.View = System.Windows.Forms.View.Details;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lvwPickupItemDetails);
            this.groupBox2.Location = new System.Drawing.Point(0, 154);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1253, 209);
            this.groupBox2.TabIndex = 75;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PICK UP ITEMS";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.SkyBlue;
            this.groupBox3.Controls.Add(this.cmbUPI);
            this.groupBox3.Controls.Add(this.cmbPaymentMode);
            this.groupBox3.Controls.Add(this.chkCard);
            this.groupBox3.Controls.Add(this.txtCash);
            this.groupBox3.Controls.Add(this.chkUPI);
            this.groupBox3.Controls.Add(this.txtUPI);
            this.groupBox3.Controls.Add(this.chkCash);
            this.groupBox3.Controls.Add(this.cmbCard);
            this.groupBox3.Controls.Add(this.txtCard);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(0, 369);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(451, 107);
            this.groupBox3.TabIndex = 76;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "PAYMENT DETAILS";
            // 
            // cmbUPI
            // 
            this.cmbUPI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUPI.FormattingEnabled = true;
            this.cmbUPI.Items.AddRange(new object[] {
            "P-PAY",
            "G-PAY",
            "AMAZON PAY",
            "OTHER"});
            this.cmbUPI.Location = new System.Drawing.Point(99, 46);
            this.cmbUPI.Name = "cmbUPI";
            this.cmbUPI.Size = new System.Drawing.Size(141, 23);
            this.cmbUPI.TabIndex = 24;
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.Enabled = false;
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Items.AddRange(new object[] {
            "CASH"});
            this.cmbPaymentMode.Location = new System.Drawing.Point(99, 19);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(141, 23);
            this.cmbPaymentMode.TabIndex = 22;
            // 
            // chkCard
            // 
            this.chkCard.AutoSize = true;
            this.chkCard.Location = new System.Drawing.Point(6, 76);
            this.chkCard.Name = "chkCard";
            this.chkCard.Size = new System.Drawing.Size(59, 19);
            this.chkCard.TabIndex = 37;
            this.chkCard.Text = "CARD";
            this.chkCard.UseVisualStyleBackColor = true;
            // 
            // txtCash
            // 
            this.txtCash.Location = new System.Drawing.Point(251, 20);
            this.txtCash.Name = "txtCash";
            this.txtCash.ReadOnly = true;
            this.txtCash.Size = new System.Drawing.Size(140, 21);
            this.txtCash.TabIndex = 23;
            this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkUPI
            // 
            this.chkUPI.AutoSize = true;
            this.chkUPI.Location = new System.Drawing.Point(6, 51);
            this.chkUPI.Name = "chkUPI";
            this.chkUPI.Size = new System.Drawing.Size(46, 19);
            this.chkUPI.TabIndex = 36;
            this.chkUPI.Text = "UPI";
            this.chkUPI.UseVisualStyleBackColor = true;
            // 
            // txtUPI
            // 
            this.txtUPI.Location = new System.Drawing.Point(251, 47);
            this.txtUPI.Name = "txtUPI";
            this.txtUPI.Size = new System.Drawing.Size(140, 21);
            this.txtUPI.TabIndex = 25;
            this.txtUPI.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkCash
            // 
            this.chkCash.AutoSize = true;
            this.chkCash.Enabled = false;
            this.chkCash.Location = new System.Drawing.Point(6, 24);
            this.chkCash.Name = "chkCash";
            this.chkCash.Size = new System.Drawing.Size(58, 19);
            this.chkCash.TabIndex = 35;
            this.chkCash.Text = "CASH";
            this.chkCash.UseVisualStyleBackColor = true;
            // 
            // cmbCard
            // 
            this.cmbCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCard.FormattingEnabled = true;
            this.cmbCard.Items.AddRange(new object[] {
            "SBI",
            "HDFC",
            "AXIS",
            "PNB"});
            this.cmbCard.Location = new System.Drawing.Point(99, 73);
            this.cmbCard.Name = "cmbCard";
            this.cmbCard.Size = new System.Drawing.Size(141, 23);
            this.cmbCard.TabIndex = 26;
            // 
            // txtCard
            // 
            this.txtCard.Location = new System.Drawing.Point(251, 74);
            this.txtCard.Name = "txtCard";
            this.txtCard.Size = new System.Drawing.Size(140, 21);
            this.txtCard.TabIndex = 27;
            this.txtCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox4.BackColor = System.Drawing.Color.Wheat;
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.txtRefund);
            this.groupBox4.Controls.Add(this.txtRemPrice);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.txtTotAdv);
            this.groupBox4.Controls.Add(this.txtTotRentalPrice);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Location = new System.Drawing.Point(818, 369);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(304, 130);
            this.groupBox4.TabIndex = 77;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "TOTAL";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(118, 92);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(13, 15);
            this.label11.TabIndex = 77;
            this.label11.Text = "*";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(118, 69);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(13, 15);
            this.label10.TabIndex = 76;
            this.label10.Text = "*";
            // 
            // txtRefund
            // 
            this.txtRefund.Location = new System.Drawing.Point(134, 92);
            this.txtRefund.Name = "txtRefund";
            this.txtRefund.Size = new System.Drawing.Size(140, 20);
            this.txtRefund.TabIndex = 41;
            this.txtRefund.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtRemPrice
            // 
            this.txtRemPrice.Location = new System.Drawing.Point(134, 70);
            this.txtRemPrice.Name = "txtRemPrice";
            this.txtRemPrice.Size = new System.Drawing.Size(140, 20);
            this.txtRemPrice.TabIndex = 40;
            this.txtRemPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 13);
            this.label6.TabIndex = 39;
            this.label6.Text = "SECURITY/REFUND";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 73);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 13);
            this.label9.TabIndex = 38;
            this.label9.Text = "REMAINNING PRICE";
            // 
            // txtTotAdv
            // 
            this.txtTotAdv.Location = new System.Drawing.Point(134, 48);
            this.txtTotAdv.Name = "txtTotAdv";
            this.txtTotAdv.ReadOnly = true;
            this.txtTotAdv.Size = new System.Drawing.Size(140, 20);
            this.txtTotAdv.TabIndex = 37;
            this.txtTotAdv.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTotRentalPrice
            // 
            this.txtTotRentalPrice.Location = new System.Drawing.Point(134, 26);
            this.txtTotRentalPrice.Name = "txtTotRentalPrice";
            this.txtTotRentalPrice.ReadOnly = true;
            this.txtTotRentalPrice.Size = new System.Drawing.Size(140, 20);
            this.txtTotRentalPrice.TabIndex = 34;
            this.txtTotRentalPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(11, 51);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(58, 13);
            this.label19.TabIndex = 3;
            this.label19.Text = "ADVANCE";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(11, 29);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(85, 13);
            this.label16.TabIndex = 0;
            this.label16.Text = "RENTAL PRICE";
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.White;
            this.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpen.ForeColor = System.Drawing.Color.Blue;
            this.btnOpen.Location = new System.Drawing.Point(234, 493);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(75, 23);
            this.btnOpen.TabIndex = 86;
            this.btnOpen.Text = "OPEN";
            this.btnOpen.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.Blue;
            this.btnUpdate.Location = new System.Drawing.Point(157, 493);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 84;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Blue;
            this.btnPrint.Location = new System.Drawing.Point(311, 493);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 23);
            this.btnPrint.TabIndex = 85;
            this.btnPrint.Text = "PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Blue;
            this.btnSave.Location = new System.Drawing.Point(80, 493);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 83;
            this.btnSave.Text = "SAVE";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.White;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.Blue;
            this.btnNew.Location = new System.Drawing.Point(3, 493);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(75, 23);
            this.btnNew.TabIndex = 87;
            this.btnNew.Text = "NEW";
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // Rent_out
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1256, 612);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Rent_out";
            this.Text = "RENT-OUT";
            this.Load += new System.EventHandler(this.Rent_out_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBookingID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRentOutID;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtMob;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView lvwPickupItemDetails;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbUPI;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.CheckBox chkCard;
        private System.Windows.Forms.TextBox txtCash;
        private System.Windows.Forms.CheckBox chkUPI;
        private System.Windows.Forms.TextBox txtUPI;
        private System.Windows.Forms.CheckBox chkCash;
        private System.Windows.Forms.ComboBox cmbCard;
        private System.Windows.Forms.TextBox txtCard;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtRefund;
        private System.Windows.Forms.TextBox txtRemPrice;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTotAdv;
        private System.Windows.Forms.TextBox txtTotRentalPrice;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
    }
}