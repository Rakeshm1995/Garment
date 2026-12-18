namespace GarmentApp
{
    partial class BulkStockReport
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
            this.lveBulkStock = new System.Windows.Forms.ListView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rtnGroup = new System.Windows.Forms.RadioButton();
            this.rtnDetails = new System.Windows.Forms.RadioButton();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lveBulkStock
            // 
            this.lveBulkStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lveBulkStock.BackColor = System.Drawing.Color.MintCream;
            this.lveBulkStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lveBulkStock.FullRowSelect = true;
            this.lveBulkStock.GridLines = true;
            this.lveBulkStock.LabelEdit = true;
            this.lveBulkStock.Location = new System.Drawing.Point(0, 50);
            this.lveBulkStock.Name = "lveBulkStock";
            this.lveBulkStock.Size = new System.Drawing.Size(1092, 428);
            this.lveBulkStock.TabIndex = 7;
            this.lveBulkStock.UseCompatibleStateImageBehavior = false;
            this.lveBulkStock.View = System.Windows.Forms.View.Details;
            this.lveBulkStock.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lveBulkStock_MouseClick);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.btnOk);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1092, 51);
            this.panel1.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rtnGroup);
            this.groupBox1.Controls.Add(this.rtnDetails);
            this.groupBox1.Location = new System.Drawing.Point(268, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(182, 35);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            // 
            // rtnGroup
            // 
            this.rtnGroup.AutoSize = true;
            this.rtnGroup.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnGroup.Location = new System.Drawing.Point(17, 10);
            this.rtnGroup.Name = "rtnGroup";
            this.rtnGroup.Size = new System.Drawing.Size(64, 19);
            this.rtnGroup.TabIndex = 12;
            this.rtnGroup.TabStop = true;
            this.rtnGroup.Text = "GROUP";
            this.rtnGroup.UseVisualStyleBackColor = true;
            // 
            // rtnDetails
            // 
            this.rtnDetails.AutoSize = true;
            this.rtnDetails.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtnDetails.Location = new System.Drawing.Point(87, 11);
            this.rtnDetails.Name = "rtnDetails";
            this.rtnDetails.Size = new System.Drawing.Size(67, 19);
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
            this.btnPrint.Location = new System.Drawing.Point(546, 17);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(70, 23);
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
            this.btnOk.Location = new System.Drawing.Point(476, 17);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(64, 23);
            this.btnOk.TabIndex = 14;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // BulkStockReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 479);
            this.Controls.Add(this.lveBulkStock);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BulkStockReport";
            this.Text = "BulkStockReport";
            this.Load += new System.EventHandler(this.BulkStockReport_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lveBulkStock;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rtnGroup;
        private System.Windows.Forms.RadioButton rtnDetails;
    }
}