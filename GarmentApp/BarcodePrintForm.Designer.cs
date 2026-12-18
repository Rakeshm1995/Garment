namespace GarmentApp
{
    partial class BarcodePrintForm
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
            this.cmbPrinters = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkDefaultPrinter = new System.Windows.Forms.CheckBox();
            this.lblLabelSize = new System.Windows.Forms.Label();
            this.cmbLabelSize = new System.Windows.Forms.ComboBox();
            this.lblLabelWidth = new System.Windows.Forms.Label();
            this.numLabelWidth = new System.Windows.Forms.NumericUpDown();
            this.lblLabelHeight = new System.Windows.Forms.Label();
            this.numLabelHeight = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numLabelWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLabelHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbPrinters
            // 
            this.cmbPrinters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrinters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPrinters.FormattingEnabled = true;
            this.cmbPrinters.Location = new System.Drawing.Point(190, 27);
            this.cmbPrinters.Name = "cmbPrinters";
            this.cmbPrinters.Size = new System.Drawing.Size(280, 24);
            this.cmbPrinters.TabIndex = 0;
            this.cmbPrinters.SelectedIndexChanged += new System.EventHandler(this.cmbPrinters_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(45, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Select Barcode Printer";
            // 
            // btnPrint
            // 
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Blue;
            this.btnPrint.Location = new System.Drawing.Point(190, 185);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 35);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "PRINT";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.IndianRed;
            this.btnCancel.Location = new System.Drawing.Point(310, 185);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // chkDefaultPrinter
            // 
            this.chkDefaultPrinter.AutoSize = true;
            this.chkDefaultPrinter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkDefaultPrinter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.chkDefaultPrinter.Location = new System.Drawing.Point(190, 57);
            this.chkDefaultPrinter.Name = "chkDefaultPrinter";
            this.chkDefaultPrinter.Size = new System.Drawing.Size(108, 20);
            this.chkDefaultPrinter.TabIndex = 6;
            this.chkDefaultPrinter.Text = "Default Printer";
            this.chkDefaultPrinter.UseVisualStyleBackColor = true;
            // 
            // lblLabelSize
            // 
            this.lblLabelSize.AutoSize = true;
            this.lblLabelSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLabelSize.Location = new System.Drawing.Point(45, 96);
            this.lblLabelSize.Name = "lblLabelSize";
            this.lblLabelSize.Size = new System.Drawing.Size(88, 20);
            this.lblLabelSize.TabIndex = 8;
            this.lblLabelSize.Text = "Label Size";
            // 
            // cmbLabelSize
            // 
            this.cmbLabelSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLabelSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLabelSize.FormattingEnabled = true;
            this.cmbLabelSize.Location = new System.Drawing.Point(190, 92);
            this.cmbLabelSize.Name = "cmbLabelSize";
            this.cmbLabelSize.Size = new System.Drawing.Size(280, 24);
            this.cmbLabelSize.TabIndex = 1;
            this.cmbLabelSize.SelectedIndexChanged += new System.EventHandler(this.cmbLabelSize_SelectedIndexChanged);
            // 
            // lblLabelWidth
            // 
            this.lblLabelWidth.AutoSize = true;
            this.lblLabelWidth.Enabled = false;
            this.lblLabelWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLabelWidth.Location = new System.Drawing.Point(45, 136);
            this.lblLabelWidth.Name = "lblLabelWidth";
            this.lblLabelWidth.Size = new System.Drawing.Size(97, 20);
            this.lblLabelWidth.TabIndex = 9;
            this.lblLabelWidth.Text = "Width (mm)";
            // 
            // numLabelWidth
            // 
            this.numLabelWidth.DecimalPlaces = 1;
            this.numLabelWidth.Enabled = false;
            this.numLabelWidth.Location = new System.Drawing.Point(190, 132);
            this.numLabelWidth.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numLabelWidth.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numLabelWidth.Name = "numLabelWidth";
            this.numLabelWidth.Size = new System.Drawing.Size(80, 22);
            this.numLabelWidth.TabIndex = 2;
            this.numLabelWidth.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblLabelHeight
            // 
            this.lblLabelHeight.AutoSize = true;
            this.lblLabelHeight.Enabled = false;
            this.lblLabelHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLabelHeight.Location = new System.Drawing.Point(285, 136);
            this.lblLabelHeight.Name = "lblLabelHeight";
            this.lblLabelHeight.Size = new System.Drawing.Size(103, 20);
            this.lblLabelHeight.TabIndex = 10;
            this.lblLabelHeight.Text = "Height (mm)";
            // 
            // numLabelHeight
            // 
            this.numLabelHeight.DecimalPlaces = 1;
            this.numLabelHeight.Enabled = false;
            this.numLabelHeight.Location = new System.Drawing.Point(390, 132);
            this.numLabelHeight.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numLabelHeight.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numLabelHeight.Name = "numLabelHeight";
            this.numLabelHeight.Size = new System.Drawing.Size(80, 22);
            this.numLabelHeight.TabIndex = 3;
            this.numLabelHeight.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            // 
            // BarcodePrintForm
            // 
            this.AcceptButton = this.btnPrint;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 240);
            this.Controls.Add(this.numLabelHeight);
            this.Controls.Add(this.lblLabelHeight);
            this.Controls.Add(this.numLabelWidth);
            this.Controls.Add(this.lblLabelWidth);
            this.Controls.Add(this.cmbLabelSize);
            this.Controls.Add(this.lblLabelSize);
            this.Controls.Add(this.chkDefaultPrinter);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbPrinters);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BarcodePrintForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Barcode Printer";
            this.Load += new System.EventHandler(this.BarcodePrintForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numLabelWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLabelHeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbPrinters;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox chkDefaultPrinter;
        private System.Windows.Forms.Label lblLabelSize;
        private System.Windows.Forms.ComboBox cmbLabelSize;
        private System.Windows.Forms.Label lblLabelWidth;
        private System.Windows.Forms.NumericUpDown numLabelWidth;
        private System.Windows.Forms.Label lblLabelHeight;
        private System.Windows.Forms.NumericUpDown numLabelHeight;
    }
}
