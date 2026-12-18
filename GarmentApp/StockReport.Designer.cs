namespace GarmentApp
{
    partial class StockReport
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
            this.lvwStock = new System.Windows.Forms.ListView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbItemFilter = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rtnAvailable = new System.Windows.Forms.RadioButton();
            this.rtnSale = new System.Windows.Forms.RadioButton();
            this.rtnBarcode = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rtnGroup = new System.Windows.Forms.RadioButton();
            this.rtnDetails = new System.Windows.Forms.RadioButton();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvwStock
            // 
            this.lvwStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwStock.BackColor = System.Drawing.Color.MintCream;
            this.lvwStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvwStock.FullRowSelect = true;
            this.lvwStock.GridLines = true;
            this.lvwStock.HideSelection = false;
            this.lvwStock.LabelEdit = true;
            this.lvwStock.Location = new System.Drawing.Point(0, 74);
            this.lvwStock.Margin = new System.Windows.Forms.Padding(4);
            this.lvwStock.MultiSelect = false;
            this.lvwStock.Name = "lvwStock";
            this.lvwStock.RightToLeftLayout = true;
            this.lvwStock.Size = new System.Drawing.Size(1456, 514);
            this.lvwStock.TabIndex = 7;
            this.lvwStock.UseCompatibleStateImageBehavior = false;
            this.lvwStock.View = System.Windows.Forms.View.Details;
            this.lvwStock.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvwStock_MouseClick);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.LightGreen;
            this.panel1.Controls.Add(this.cmbItemFilter);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.btnOk);
            this.panel1.Controls.Add(this.dtpToDate);
            this.panel1.Controls.Add(this.dtpFromDate);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1456, 71);
            this.panel1.TabIndex = 6;
            // 
            // cmbItemFilter
            // 
            this.cmbItemFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItemFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbItemFilter.FormattingEnabled = true;
            this.cmbItemFilter.Location = new System.Drawing.Point(62, 26);
            this.cmbItemFilter.Margin = new System.Windows.Forms.Padding(4);
            this.cmbItemFilter.Name = "cmbItemFilter";
            this.cmbItemFilter.Size = new System.Drawing.Size(156, 24);
            this.cmbItemFilter.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 21);
            this.label1.TabIndex = 18;
            this.label1.Text = "ITEM";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rtnAvailable);
            this.groupBox2.Controls.Add(this.rtnSale);
            this.groupBox2.Controls.Add(this.rtnBarcode);
            this.groupBox2.Location = new System.Drawing.Point(891, 10);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(340, 43);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            // 
            // rtnAvailable
            // 
            this.rtnAvailable.AutoSize = true;
            this.rtnAvailable.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnAvailable.Location = new System.Drawing.Point(32, 14);
            this.rtnAvailable.Margin = new System.Windows.Forms.Padding(4);
            this.rtnAvailable.Name = "rtnAvailable";
            this.rtnAvailable.Size = new System.Drawing.Size(106, 25);
            this.rtnAvailable.TabIndex = 12;
            this.rtnAvailable.TabStop = true;
            this.rtnAvailable.Text = "AVAILABLE";
            this.rtnAvailable.UseVisualStyleBackColor = true;
            // 
            // rtnSale
            // 
            this.rtnSale.AutoSize = true;
            this.rtnSale.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnSale.Location = new System.Drawing.Point(156, 14);
            this.rtnSale.Margin = new System.Windows.Forms.Padding(4);
            this.rtnSale.Name = "rtnSale";
            this.rtnSale.Size = new System.Drawing.Size(64, 25);
            this.rtnSale.TabIndex = 13;
            this.rtnSale.TabStop = true;
            this.rtnSale.Text = "SALE";
            this.rtnSale.UseVisualStyleBackColor = true;
            //
            // rtnBarcode
            //
            this.rtnBarcode.AutoSize = true;
            this.rtnBarcode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnBarcode.Location = new System.Drawing.Point(230, 14);
            this.rtnBarcode.Margin = new System.Windows.Forms.Padding(4);
            this.rtnBarcode.Name = "rtnBarcode";
            this.rtnBarcode.Size = new System.Drawing.Size(97, 25);
            this.rtnBarcode.TabIndex = 14;
            this.rtnBarcode.TabStop = true;
            this.rtnBarcode.Text = "BARCODE";
            this.rtnBarcode.UseVisualStyleBackColor = true;
            //
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rtnGroup);
            this.groupBox1.Controls.Add(this.rtnDetails);
            this.groupBox1.Location = new System.Drawing.Point(665, 9);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(207, 43);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            // 
            // rtnGroup
            // 
            this.rtnGroup.AutoSize = true;
            this.rtnGroup.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnGroup.Location = new System.Drawing.Point(23, 13);
            this.rtnGroup.Margin = new System.Windows.Forms.Padding(4);
            this.rtnGroup.Name = "rtnGroup";
            this.rtnGroup.Size = new System.Drawing.Size(84, 25);
            this.rtnGroup.TabIndex = 12;
            this.rtnGroup.TabStop = true;
            this.rtnGroup.Text = "GROUP";
            this.rtnGroup.UseVisualStyleBackColor = true;
            // 
            // rtnDetails
            // 
            this.rtnDetails.AutoSize = true;
            this.rtnDetails.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnDetails.Location = new System.Drawing.Point(116, 14);
            this.rtnDetails.Margin = new System.Windows.Forms.Padding(4);
            this.rtnDetails.Name = "rtnDetails";
            this.rtnDetails.Size = new System.Drawing.Size(87, 25);
            this.rtnDetails.TabIndex = 13;
            this.rtnDetails.TabStop = true;
            this.rtnDetails.Text = "DETAILS";
            this.rtnDetails.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Red;
            this.btnPrint.Location = new System.Drawing.Point(1325, 23);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(93, 28);
            this.btnPrint.TabIndex = 15;
            this.btnPrint.Text = "PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.ForeColor = System.Drawing.Color.Blue;
            this.btnOk.Location = new System.Drawing.Point(1238, 23);
            this.btnOk.Margin = new System.Windows.Forms.Padding(4);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(85, 28);
            this.btnOk.TabIndex = 14;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(532, 27);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(116, 22);
            this.dtpToDate.TabIndex = 5;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(329, 25);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(120, 22);
            this.dtpFromDate.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(457, 28);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "TO DATE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(226, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "FROM DATE";
            // 
            // StockReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1456, 590);
            this.Controls.Add(this.lvwStock);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StockReport";
            this.Text = "StockReport";
            this.Load += new System.EventHandler(this.StockReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lvwStock;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rtnAvailable;
        private System.Windows.Forms.RadioButton rtnSale;
        private System.Windows.Forms.RadioButton rtnBarcode;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rtnGroup;
        private System.Windows.Forms.RadioButton rtnDetails;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbItemFilter;
    }
}