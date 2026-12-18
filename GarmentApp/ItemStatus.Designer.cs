namespace GarmentApp
{
    partial class ItemStatus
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
            this.groupBoxEntry = new System.Windows.Forms.GroupBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.groupBoxItem = new System.Windows.Forms.GroupBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.lblMrp = new System.Windows.Forms.Label();
            this.txtMrp = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.groupBoxSale = new System.Windows.Forms.GroupBox();
            this.lblSaleVhr = new System.Windows.Forms.Label();
            this.txtSaleVhr = new System.Windows.Forms.TextBox();
            this.lblSaleDate = new System.Windows.Forms.Label();
            this.txtSaleDate = new System.Windows.Forms.TextBox();
            this.lblSaleQty = new System.Windows.Forms.Label();
            this.txtSaleQty = new System.Windows.Forms.TextBox();
            this.lblSaleRate = new System.Windows.Forms.Label();
            this.txtSaleRate = new System.Windows.Forms.TextBox();
            this.lblSaleDiscPer = new System.Windows.Forms.Label();
            this.txtSaleDiscPer = new System.Windows.Forms.TextBox();
            this.lblSaleDiscAmt = new System.Windows.Forms.Label();
            this.txtSaleDiscAmt = new System.Windows.Forms.TextBox();
            this.lblSaleTaxable = new System.Windows.Forms.Label();
            this.txtSaleTaxable = new System.Windows.Forms.TextBox();
            this.lblSaleTaxPer = new System.Windows.Forms.Label();
            this.txtSaleTaxPer = new System.Windows.Forms.TextBox();
            this.lblSaleTaxAmt = new System.Windows.Forms.Label();
            this.txtSaleTaxAmt = new System.Windows.Forms.TextBox();
            this.lblSalePayable = new System.Windows.Forms.Label();
            this.txtSalePayable = new System.Windows.Forms.TextBox();
            this.groupBoxReject = new System.Windows.Forms.GroupBox();
            this.lblRejVhr = new System.Windows.Forms.Label();
            this.txtRejVhr = new System.Windows.Forms.TextBox();
            this.lblRejDate = new System.Windows.Forms.Label();
            this.txtRejDate = new System.Windows.Forms.TextBox();
            this.lblRejQty = new System.Windows.Forms.Label();
            this.txtRejQty = new System.Windows.Forms.TextBox();
            this.lblRejTax = new System.Windows.Forms.Label();
            this.txtRejTax = new System.Windows.Forms.TextBox();
            this.lblRejMrp = new System.Windows.Forms.Label();
            this.txtRejMrp = new System.Windows.Forms.TextBox();
            this.lblRejBatchId = new System.Windows.Forms.Label();
            this.txtRejBatchId = new System.Windows.Forms.TextBox();
            this.groupBoxEntry.SuspendLayout();
            this.groupBoxItem.SuspendLayout();
            this.groupBoxSale.SuspendLayout();
            this.groupBoxReject.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxEntry
            // 
            this.groupBoxEntry.BackColor = System.Drawing.Color.Bisque;
            this.groupBoxEntry.Controls.Add(this.lblBarcode);
            this.groupBoxEntry.Controls.Add(this.txtBarcode);
            this.groupBoxEntry.Controls.Add(this.btnOk);
            this.groupBoxEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxEntry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxEntry.Location = new System.Drawing.Point(20, 10);
            this.groupBoxEntry.Name = "groupBoxEntry";
            this.groupBoxEntry.Size = new System.Drawing.Size(560, 50);
            this.groupBoxEntry.TabIndex = 0;
            this.groupBoxEntry.TabStop = false;
            this.groupBoxEntry.Text = "ITEM STATUS LOOKUP";
            // 
            // lblBarcode
            // 
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Location = new System.Drawing.Point(15, 20);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(76, 21);
            this.lblBarcode.TabIndex = 0;
            this.lblBarcode.Text = "BARCODE";
            // 
            // txtBarcode
            // 
            this.txtBarcode.Location = new System.Drawing.Point(110, 17);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(180, 27);
            this.txtBarcode.TabIndex = 1;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.ForeColor = System.Drawing.Color.Blue;
            this.btnOk.Location = new System.Drawing.Point(310, 15);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 28);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // groupBoxItem
            // 
            this.groupBoxItem.BackColor = System.Drawing.Color.Bisque;
            this.groupBoxItem.Controls.Add(this.lblItemName);
            this.groupBoxItem.Controls.Add(this.txtItemName);
            this.groupBoxItem.Controls.Add(this.lblCategory);
            this.groupBoxItem.Controls.Add(this.txtCategory);
            this.groupBoxItem.Controls.Add(this.lblSize);
            this.groupBoxItem.Controls.Add(this.txtSize);
            this.groupBoxItem.Controls.Add(this.lblTax);
            this.groupBoxItem.Controls.Add(this.txtTax);
            this.groupBoxItem.Controls.Add(this.lblMrp);
            this.groupBoxItem.Controls.Add(this.txtMrp);
            this.groupBoxItem.Controls.Add(this.lblStatus);
            this.groupBoxItem.Controls.Add(this.txtStatus);
            this.groupBoxItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxItem.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxItem.Location = new System.Drawing.Point(20, 70);
            this.groupBoxItem.Name = "groupBoxItem";
            this.groupBoxItem.Size = new System.Drawing.Size(560, 140);
            this.groupBoxItem.TabIndex = 3;
            this.groupBoxItem.TabStop = false;
            this.groupBoxItem.Text = "ITEM DETAILS";
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Location = new System.Drawing.Point(15, 28);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(93, 21);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "ITEM NAME";
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(110, 25);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.txtItemName.Size = new System.Drawing.Size(150, 27);
            this.txtItemName.TabIndex = 10;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(290, 28);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(83, 21);
            this.lblCategory.TabIndex = 11;
            this.lblCategory.Text = "CATEGORY";
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new System.Drawing.Point(375, 25);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.ReadOnly = true;
            this.txtCategory.Size = new System.Drawing.Size(165, 27);
            this.txtCategory.TabIndex = 11;
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(15, 63);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(38, 21);
            this.lblSize.TabIndex = 12;
            this.lblSize.Text = "SIZE";
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(110, 60);
            this.txtSize.Name = "txtSize";
            this.txtSize.ReadOnly = true;
            this.txtSize.Size = new System.Drawing.Size(150, 27);
            this.txtSize.TabIndex = 12;
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.Location = new System.Drawing.Point(290, 63);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(36, 21);
            this.lblTax.TabIndex = 13;
            this.lblTax.Text = "TAX";
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(375, 60);
            this.txtTax.Name = "txtTax";
            this.txtTax.ReadOnly = true;
            this.txtTax.Size = new System.Drawing.Size(165, 27);
            this.txtTax.TabIndex = 13;
            // 
            // lblMrp
            // 
            this.lblMrp.AutoSize = true;
            this.lblMrp.Location = new System.Drawing.Point(15, 98);
            this.lblMrp.Name = "lblMrp";
            this.lblMrp.Size = new System.Drawing.Size(43, 21);
            this.lblMrp.TabIndex = 14;
            this.lblMrp.Text = "MRP";
            // 
            // txtMrp
            // 
            this.txtMrp.Location = new System.Drawing.Point(110, 95);
            this.txtMrp.Name = "txtMrp";
            this.txtMrp.ReadOnly = true;
            this.txtMrp.Size = new System.Drawing.Size(150, 27);
            this.txtMrp.TabIndex = 14;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(290, 98);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(61, 21);
            this.lblStatus.TabIndex = 15;
            this.lblStatus.Text = "STATUS";
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(375, 95);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(165, 27);
            this.txtStatus.TabIndex = 15;
            // 
            // groupBoxSale
            // 
            this.groupBoxSale.BackColor = System.Drawing.Color.Bisque;
            this.groupBoxSale.Controls.Add(this.lblSaleVhr);
            this.groupBoxSale.Controls.Add(this.txtSaleVhr);
            this.groupBoxSale.Controls.Add(this.lblSaleDate);
            this.groupBoxSale.Controls.Add(this.txtSaleDate);
            this.groupBoxSale.Controls.Add(this.lblSaleQty);
            this.groupBoxSale.Controls.Add(this.txtSaleQty);
            this.groupBoxSale.Controls.Add(this.lblSaleRate);
            this.groupBoxSale.Controls.Add(this.txtSaleRate);
            this.groupBoxSale.Controls.Add(this.lblSaleDiscPer);
            this.groupBoxSale.Controls.Add(this.txtSaleDiscPer);
            this.groupBoxSale.Controls.Add(this.lblSaleDiscAmt);
            this.groupBoxSale.Controls.Add(this.txtSaleDiscAmt);
            this.groupBoxSale.Controls.Add(this.lblSaleTaxable);
            this.groupBoxSale.Controls.Add(this.txtSaleTaxable);
            this.groupBoxSale.Controls.Add(this.lblSaleTaxPer);
            this.groupBoxSale.Controls.Add(this.txtSaleTaxPer);
            this.groupBoxSale.Controls.Add(this.lblSaleTaxAmt);
            this.groupBoxSale.Controls.Add(this.txtSaleTaxAmt);
            this.groupBoxSale.Controls.Add(this.lblSalePayable);
            this.groupBoxSale.Controls.Add(this.txtSalePayable);
            this.groupBoxSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxSale.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxSale.Location = new System.Drawing.Point(20, 220);
            this.groupBoxSale.Name = "groupBoxSale";
            this.groupBoxSale.Size = new System.Drawing.Size(560, 210);
            this.groupBoxSale.TabIndex = 4;
            this.groupBoxSale.TabStop = false;
            this.groupBoxSale.Text = "SALE DETAILS";
            // 
            // lblSaleVhr
            // 
            this.lblSaleVhr.AutoSize = true;
            this.lblSaleVhr.Location = new System.Drawing.Point(15, 28);
            this.lblSaleVhr.Name = "lblSaleVhr";
            this.lblSaleVhr.Size = new System.Drawing.Size(105, 21);
            this.lblSaleVhr.TabIndex = 0;
            this.lblSaleVhr.Text = "VOUCHER NO";
            // 
            // txtSaleVhr
            // 
            this.txtSaleVhr.Location = new System.Drawing.Point(121, 25);
            this.txtSaleVhr.Name = "txtSaleVhr";
            this.txtSaleVhr.ReadOnly = true;
            this.txtSaleVhr.Size = new System.Drawing.Size(150, 27);
            this.txtSaleVhr.TabIndex = 20;
            // 
            // lblSaleDate
            // 
            this.lblSaleDate.AutoSize = true;
            this.lblSaleDate.Location = new System.Drawing.Point(290, 28);
            this.lblSaleDate.Name = "lblSaleDate";
            this.lblSaleDate.Size = new System.Drawing.Size(45, 21);
            this.lblSaleDate.TabIndex = 21;
            this.lblSaleDate.Text = "DATE";
            // 
            // txtSaleDate
            // 
            this.txtSaleDate.Location = new System.Drawing.Point(375, 25);
            this.txtSaleDate.Name = "txtSaleDate";
            this.txtSaleDate.ReadOnly = true;
            this.txtSaleDate.Size = new System.Drawing.Size(165, 27);
            this.txtSaleDate.TabIndex = 21;
            // 
            // lblSaleQty
            // 
            this.lblSaleQty.AutoSize = true;
            this.lblSaleQty.Location = new System.Drawing.Point(15, 63);
            this.lblSaleQty.Name = "lblSaleQty";
            this.lblSaleQty.Size = new System.Drawing.Size(37, 21);
            this.lblSaleQty.TabIndex = 22;
            this.lblSaleQty.Text = "QTY";
            // 
            // txtSaleQty
            // 
            this.txtSaleQty.Location = new System.Drawing.Point(121, 60);
            this.txtSaleQty.Name = "txtSaleQty";
            this.txtSaleQty.ReadOnly = true;
            this.txtSaleQty.Size = new System.Drawing.Size(150, 27);
            this.txtSaleQty.TabIndex = 22;
            // 
            // lblSaleRate
            // 
            this.lblSaleRate.AutoSize = true;
            this.lblSaleRate.Location = new System.Drawing.Point(290, 63);
            this.lblSaleRate.Name = "lblSaleRate";
            this.lblSaleRate.Size = new System.Drawing.Size(44, 21);
            this.lblSaleRate.TabIndex = 23;
            this.lblSaleRate.Text = "RATE";
            // 
            // txtSaleRate
            // 
            this.txtSaleRate.Location = new System.Drawing.Point(375, 60);
            this.txtSaleRate.Name = "txtSaleRate";
            this.txtSaleRate.ReadOnly = true;
            this.txtSaleRate.Size = new System.Drawing.Size(165, 27);
            this.txtSaleRate.TabIndex = 23;
            // 
            // lblSaleDiscPer
            // 
            this.lblSaleDiscPer.AutoSize = true;
            this.lblSaleDiscPer.Location = new System.Drawing.Point(15, 98);
            this.lblSaleDiscPer.Name = "lblSaleDiscPer";
            this.lblSaleDiscPer.Size = new System.Drawing.Size(57, 21);
            this.lblSaleDiscPer.TabIndex = 24;
            this.lblSaleDiscPer.Text = "DISC %";
            // 
            // txtSaleDiscPer
            // 
            this.txtSaleDiscPer.Location = new System.Drawing.Point(121, 95);
            this.txtSaleDiscPer.Name = "txtSaleDiscPer";
            this.txtSaleDiscPer.ReadOnly = true;
            this.txtSaleDiscPer.Size = new System.Drawing.Size(150, 27);
            this.txtSaleDiscPer.TabIndex = 24;
            // 
            // lblSaleDiscAmt
            // 
            this.lblSaleDiscAmt.AutoSize = true;
            this.lblSaleDiscAmt.Location = new System.Drawing.Point(290, 98);
            this.lblSaleDiscAmt.Name = "lblSaleDiscAmt";
            this.lblSaleDiscAmt.Size = new System.Drawing.Size(78, 21);
            this.lblSaleDiscAmt.TabIndex = 25;
            this.lblSaleDiscAmt.Text = "DISC AMT";
            // 
            // txtSaleDiscAmt
            // 
            this.txtSaleDiscAmt.Location = new System.Drawing.Point(375, 95);
            this.txtSaleDiscAmt.Name = "txtSaleDiscAmt";
            this.txtSaleDiscAmt.ReadOnly = true;
            this.txtSaleDiscAmt.Size = new System.Drawing.Size(165, 27);
            this.txtSaleDiscAmt.TabIndex = 25;
            // 
            // lblSaleTaxable
            // 
            this.lblSaleTaxable.AutoSize = true;
            this.lblSaleTaxable.Location = new System.Drawing.Point(15, 133);
            this.lblSaleTaxable.Name = "lblSaleTaxable";
            this.lblSaleTaxable.Size = new System.Drawing.Size(70, 21);
            this.lblSaleTaxable.TabIndex = 26;
            this.lblSaleTaxable.Text = "TAXABLE";
            // 
            // txtSaleTaxable
            // 
            this.txtSaleTaxable.Location = new System.Drawing.Point(121, 130);
            this.txtSaleTaxable.Name = "txtSaleTaxable";
            this.txtSaleTaxable.ReadOnly = true;
            this.txtSaleTaxable.Size = new System.Drawing.Size(150, 27);
            this.txtSaleTaxable.TabIndex = 26;
            // 
            // lblSaleTaxPer
            // 
            this.lblSaleTaxPer.AutoSize = true;
            this.lblSaleTaxPer.Location = new System.Drawing.Point(290, 133);
            this.lblSaleTaxPer.Name = "lblSaleTaxPer";
            this.lblSaleTaxPer.Size = new System.Drawing.Size(52, 21);
            this.lblSaleTaxPer.TabIndex = 27;
            this.lblSaleTaxPer.Text = "TAX %";
            // 
            // txtSaleTaxPer
            // 
            this.txtSaleTaxPer.Location = new System.Drawing.Point(375, 130);
            this.txtSaleTaxPer.Name = "txtSaleTaxPer";
            this.txtSaleTaxPer.ReadOnly = true;
            this.txtSaleTaxPer.Size = new System.Drawing.Size(165, 27);
            this.txtSaleTaxPer.TabIndex = 27;
            // 
            // lblSaleTaxAmt
            // 
            this.lblSaleTaxAmt.AutoSize = true;
            this.lblSaleTaxAmt.Location = new System.Drawing.Point(15, 168);
            this.lblSaleTaxAmt.Name = "lblSaleTaxAmt";
            this.lblSaleTaxAmt.Size = new System.Drawing.Size(73, 21);
            this.lblSaleTaxAmt.TabIndex = 28;
            this.lblSaleTaxAmt.Text = "TAX AMT";
            // 
            // txtSaleTaxAmt
            // 
            this.txtSaleTaxAmt.Location = new System.Drawing.Point(121, 165);
            this.txtSaleTaxAmt.Name = "txtSaleTaxAmt";
            this.txtSaleTaxAmt.ReadOnly = true;
            this.txtSaleTaxAmt.Size = new System.Drawing.Size(150, 27);
            this.txtSaleTaxAmt.TabIndex = 28;
            // 
            // lblSalePayable
            // 
            this.lblSalePayable.AutoSize = true;
            this.lblSalePayable.Location = new System.Drawing.Point(290, 168);
            this.lblSalePayable.Name = "lblSalePayable";
            this.lblSalePayable.Size = new System.Drawing.Size(68, 21);
            this.lblSalePayable.TabIndex = 29;
            this.lblSalePayable.Text = "PAYABLE";
            // 
            // txtSalePayable
            // 
            this.txtSalePayable.Location = new System.Drawing.Point(375, 165);
            this.txtSalePayable.Name = "txtSalePayable";
            this.txtSalePayable.ReadOnly = true;
            this.txtSalePayable.Size = new System.Drawing.Size(165, 27);
            this.txtSalePayable.TabIndex = 29;
            // 
            // groupBoxReject
            // 
            this.groupBoxReject.BackColor = System.Drawing.Color.Bisque;
            this.groupBoxReject.Controls.Add(this.lblRejVhr);
            this.groupBoxReject.Controls.Add(this.txtRejVhr);
            this.groupBoxReject.Controls.Add(this.lblRejDate);
            this.groupBoxReject.Controls.Add(this.txtRejDate);
            this.groupBoxReject.Controls.Add(this.lblRejQty);
            this.groupBoxReject.Controls.Add(this.txtRejQty);
            this.groupBoxReject.Controls.Add(this.lblRejTax);
            this.groupBoxReject.Controls.Add(this.txtRejTax);
            this.groupBoxReject.Controls.Add(this.lblRejMrp);
            this.groupBoxReject.Controls.Add(this.txtRejMrp);
            this.groupBoxReject.Controls.Add(this.lblRejBatchId);
            this.groupBoxReject.Controls.Add(this.txtRejBatchId);
            this.groupBoxReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxReject.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxReject.Location = new System.Drawing.Point(20, 440);
            this.groupBoxReject.Name = "groupBoxReject";
            this.groupBoxReject.Size = new System.Drawing.Size(560, 140);
            this.groupBoxReject.TabIndex = 5;
            this.groupBoxReject.TabStop = false;
            this.groupBoxReject.Text = "REJECT DETAILS";
            // 
            // lblRejVhr
            // 
            this.lblRejVhr.AutoSize = true;
            this.lblRejVhr.Location = new System.Drawing.Point(15, 28);
            this.lblRejVhr.Name = "lblRejVhr";
            this.lblRejVhr.Size = new System.Drawing.Size(105, 21);
            this.lblRejVhr.TabIndex = 0;
            this.lblRejVhr.Text = "VOUCHER NO";
            // 
            // txtRejVhr
            // 
            this.txtRejVhr.Location = new System.Drawing.Point(123, 25);
            this.txtRejVhr.Name = "txtRejVhr";
            this.txtRejVhr.ReadOnly = true;
            this.txtRejVhr.Size = new System.Drawing.Size(150, 27);
            this.txtRejVhr.TabIndex = 30;
            // 
            // lblRejDate
            // 
            this.lblRejDate.AutoSize = true;
            this.lblRejDate.Location = new System.Drawing.Point(290, 28);
            this.lblRejDate.Name = "lblRejDate";
            this.lblRejDate.Size = new System.Drawing.Size(45, 21);
            this.lblRejDate.TabIndex = 31;
            this.lblRejDate.Text = "DATE";
            // 
            // txtRejDate
            // 
            this.txtRejDate.Location = new System.Drawing.Point(375, 25);
            this.txtRejDate.Name = "txtRejDate";
            this.txtRejDate.ReadOnly = true;
            this.txtRejDate.Size = new System.Drawing.Size(165, 27);
            this.txtRejDate.TabIndex = 31;
            // 
            // lblRejQty
            // 
            this.lblRejQty.AutoSize = true;
            this.lblRejQty.Location = new System.Drawing.Point(15, 63);
            this.lblRejQty.Name = "lblRejQty";
            this.lblRejQty.Size = new System.Drawing.Size(37, 21);
            this.lblRejQty.TabIndex = 32;
            this.lblRejQty.Text = "QTY";
            // 
            // txtRejQty
            // 
            this.txtRejQty.Location = new System.Drawing.Point(123, 60);
            this.txtRejQty.Name = "txtRejQty";
            this.txtRejQty.ReadOnly = true;
            this.txtRejQty.Size = new System.Drawing.Size(150, 27);
            this.txtRejQty.TabIndex = 32;
            // 
            // lblRejTax
            // 
            this.lblRejTax.AutoSize = true;
            this.lblRejTax.Location = new System.Drawing.Point(290, 63);
            this.lblRejTax.Name = "lblRejTax";
            this.lblRejTax.Size = new System.Drawing.Size(36, 21);
            this.lblRejTax.TabIndex = 33;
            this.lblRejTax.Text = "TAX";
            // 
            // txtRejTax
            // 
            this.txtRejTax.Location = new System.Drawing.Point(375, 60);
            this.txtRejTax.Name = "txtRejTax";
            this.txtRejTax.ReadOnly = true;
            this.txtRejTax.Size = new System.Drawing.Size(165, 27);
            this.txtRejTax.TabIndex = 33;
            // 
            // lblRejMrp
            // 
            this.lblRejMrp.AutoSize = true;
            this.lblRejMrp.Location = new System.Drawing.Point(15, 98);
            this.lblRejMrp.Name = "lblRejMrp";
            this.lblRejMrp.Size = new System.Drawing.Size(43, 21);
            this.lblRejMrp.TabIndex = 34;
            this.lblRejMrp.Text = "MRP";
            // 
            // txtRejMrp
            // 
            this.txtRejMrp.Location = new System.Drawing.Point(123, 95);
            this.txtRejMrp.Name = "txtRejMrp";
            this.txtRejMrp.ReadOnly = true;
            this.txtRejMrp.Size = new System.Drawing.Size(150, 27);
            this.txtRejMrp.TabIndex = 34;
            // 
            // lblRejBatchId
            // 
            this.lblRejBatchId.AutoSize = true;
            this.lblRejBatchId.Location = new System.Drawing.Point(290, 98);
            this.lblRejBatchId.Name = "lblRejBatchId";
            this.lblRejBatchId.Size = new System.Drawing.Size(74, 21);
            this.lblRejBatchId.TabIndex = 35;
            this.lblRejBatchId.Text = "BATCH ID";
            // 
            // txtRejBatchId
            // 
            this.txtRejBatchId.Location = new System.Drawing.Point(375, 95);
            this.txtRejBatchId.Name = "txtRejBatchId";
            this.txtRejBatchId.ReadOnly = true;
            this.txtRejBatchId.Size = new System.Drawing.Size(165, 27);
            this.txtRejBatchId.TabIndex = 35;
            // 
            // ItemStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleTurquoise;
            this.ClientSize = new System.Drawing.Size(600, 610);
            this.Controls.Add(this.groupBoxEntry);
            this.Controls.Add(this.groupBoxItem);
            this.Controls.Add(this.groupBoxSale);
            this.Controls.Add(this.groupBoxReject);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ItemStatus";
            this.Text = "Item Status";
            this.Load += new System.EventHandler(this.ItemStatus_Load);
            this.groupBoxEntry.ResumeLayout(false);
            this.groupBoxEntry.PerformLayout();
            this.groupBoxItem.ResumeLayout(false);
            this.groupBoxItem.PerformLayout();
            this.groupBoxSale.ResumeLayout(false);
            this.groupBoxSale.PerformLayout();
            this.groupBoxReject.ResumeLayout(false);
            this.groupBoxReject.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxEntry;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Button btnOk;

        private System.Windows.Forms.GroupBox groupBoxItem;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.Label lblMrp;
        private System.Windows.Forms.TextBox txtMrp;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtStatus;

        private System.Windows.Forms.GroupBox groupBoxSale;
        private System.Windows.Forms.Label lblSaleVhr;
        private System.Windows.Forms.TextBox txtSaleVhr;
        private System.Windows.Forms.Label lblSaleDate;
        private System.Windows.Forms.TextBox txtSaleDate;
        private System.Windows.Forms.Label lblSaleQty;
        private System.Windows.Forms.TextBox txtSaleQty;
        private System.Windows.Forms.Label lblSaleRate;
        private System.Windows.Forms.TextBox txtSaleRate;
        private System.Windows.Forms.Label lblSaleDiscPer;
        private System.Windows.Forms.TextBox txtSaleDiscPer;
        private System.Windows.Forms.Label lblSaleDiscAmt;
        private System.Windows.Forms.TextBox txtSaleDiscAmt;
        private System.Windows.Forms.Label lblSaleTaxable;
        private System.Windows.Forms.TextBox txtSaleTaxable;
        private System.Windows.Forms.Label lblSaleTaxPer;
        private System.Windows.Forms.TextBox txtSaleTaxPer;
        private System.Windows.Forms.Label lblSaleTaxAmt;
        private System.Windows.Forms.TextBox txtSaleTaxAmt;
        private System.Windows.Forms.Label lblSalePayable;
        private System.Windows.Forms.TextBox txtSalePayable;

        private System.Windows.Forms.GroupBox groupBoxReject;
        private System.Windows.Forms.Label lblRejVhr;
        private System.Windows.Forms.TextBox txtRejVhr;
        private System.Windows.Forms.Label lblRejDate;
        private System.Windows.Forms.TextBox txtRejDate;
        private System.Windows.Forms.Label lblRejQty;
        private System.Windows.Forms.TextBox txtRejQty;
        private System.Windows.Forms.Label lblRejTax;
        private System.Windows.Forms.TextBox txtRejTax;
        private System.Windows.Forms.Label lblRejMrp;
        private System.Windows.Forms.TextBox txtRejMrp;
        private System.Windows.Forms.Label lblRejBatchId;
        private System.Windows.Forms.TextBox txtRejBatchId;
    }
}
