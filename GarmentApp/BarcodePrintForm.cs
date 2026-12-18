using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class BarcodePrintForm : Form
    {
        private class LabelSizeOption
        {
            public string DisplayName { get; set; }
            public string PaperName { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
            public bool UsePrinterDefault { get; set; }
            public bool IsCustom { get; set; }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        private bool loadingLabelSizes;
        private string savedPrinterName;

        public string SelectedPrinter { get; private set; }

        public bool SaveAsDefault { get; private set; }

        public string SelectedPaperSizeName { get; private set; }

        public int SelectedPaperWidth { get; private set; }

        public int SelectedPaperHeight { get; private set; }

        public bool UsePrinterDefaultSize { get; private set; }

        public BarcodePrintForm()
        {
            InitializeComponent();
        }

        private void BarcodePrintForm_Load(object sender, EventArgs e)
        {
            LoadPrinters();

            if (cmbPrinters.Items.Count == 0)
            {
                MessageBox.Show(this, "No printers are installed.", "Barcode Printer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            savedPrinterName = Properties.Settings.Default.DefaultPrinterName;

            if (!string.IsNullOrWhiteSpace(savedPrinterName) && cmbPrinters.Items.Contains(savedPrinterName))
            {
                cmbPrinters.SelectedItem = savedPrinterName;
                chkDefaultPrinter.Checked = true;
                ReloadLabelSizes();
                return;
            }

            string defaultPrinterName = new PrinterSettings().PrinterName;
            if (!string.IsNullOrWhiteSpace(defaultPrinterName) && cmbPrinters.Items.Contains(defaultPrinterName))
            {
                cmbPrinters.SelectedItem = defaultPrinterName;
            }
            else
            {
                cmbPrinters.SelectedIndex = 0;
            }

            chkDefaultPrinter.Checked = false;
            ReloadLabelSizes();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string printerName = cmbPrinters.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(printerName))
            {
                MessageBox.Show(this, "Please select a printer.", "Barcode Printer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsPrinterInstalled(printerName))
            {
                MessageBox.Show(this, "The selected printer is not available.", "Barcode Printer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadPrinters();
                return;
            }

            LabelSizeOption sizeOption = cmbLabelSize.SelectedItem as LabelSizeOption;
            if (sizeOption == null)
            {
                MessageBox.Show(this, "Please select a label size.", "Barcode Printer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int width = 0;
            int height = 0;
            string sizeName = string.Empty;

            if (sizeOption.IsCustom)
            {
                width = ToHundredths(numLabelWidth.Value);
                height = ToHundredths(numLabelHeight.Value);
                sizeName = "Custom " + numLabelWidth.Value.ToString("0.#") + " x " + numLabelHeight.Value.ToString("0.#") + " mm";
            }
            else if (!sizeOption.UsePrinterDefault)
            {
                width = sizeOption.Width;
                height = sizeOption.Height;
                sizeName = sizeOption.PaperName;
            }

            SelectedPrinter = printerName;
            SelectedPaperSizeName = sizeName;
            SelectedPaperWidth = width;
            SelectedPaperHeight = height;
            UsePrinterDefaultSize = sizeOption.UsePrinterDefault;
            SaveAsDefault = chkDefaultPrinter.Checked;

            if (SaveAsDefault)
            {
                Properties.Settings.Default.DefaultPrinterName = printerName;
                savedPrinterName = printerName;
            }

            SavePrinterLabelSize(printerName, sizeName, width, height, UsePrinterDefaultSize);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cmbPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkDefaultPrinter.Checked && cmbPrinters.SelectedItem != null && !string.IsNullOrWhiteSpace(savedPrinterName))
            {
                if (!string.Equals(cmbPrinters.SelectedItem.ToString(), savedPrinterName, StringComparison.OrdinalIgnoreCase))
                {
                    chkDefaultPrinter.Checked = false;
                }
            }

            ReloadLabelSizes();
        }

        private void cmbLabelSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadingLabelSizes)
            {
                return;
            }

            UpdateCustomSizeControls();
        }

        private void ReloadLabelSizes()
        {
            string printerName = cmbPrinters.SelectedItem as string;

            loadingLabelSizes = true;
            cmbLabelSize.Items.Clear();

            if (string.IsNullOrWhiteSpace(printerName))
            {
                loadingLabelSizes = false;
                UpdateCustomSizeControls();
                return;
            }

            PrinterSettings printerSettings = new PrinterSettings();
            printerSettings.PrinterName = printerName;

            PaperSize defaultPaperSize = printerSettings.DefaultPageSettings.PaperSize;
            string defaultDisplayName = "Printer default";

            if (defaultPaperSize != null && defaultPaperSize.Width > 0 && defaultPaperSize.Height > 0)
            {
                defaultDisplayName += " (" + FormatMillimeters(defaultPaperSize.Width) + " x " + FormatMillimeters(defaultPaperSize.Height) + " mm)";
            }

            LabelSizeOption defaultOption = new LabelSizeOption
            {
                DisplayName = defaultDisplayName,
                UsePrinterDefault = true
            };

            cmbLabelSize.Items.Add(defaultOption);

            HashSet<string> addedSizes = new HashSet<string>();

            foreach (PaperSize paperSize in printerSettings.PaperSizes)
            {
                if (paperSize == null || paperSize.Width <= 0 || paperSize.Height <= 0)
                {
                    continue;
                }

                string key = paperSize.Width + "x" + paperSize.Height + "|" + paperSize.PaperName;
                if (!addedSizes.Add(key))
                {
                    continue;
                }

                cmbLabelSize.Items.Add(new LabelSizeOption
                {
                    DisplayName = paperSize.PaperName + " (" + FormatMillimeters(paperSize.Width) + " x " + FormatMillimeters(paperSize.Height) + " mm)",
                    PaperName = paperSize.PaperName,
                    Width = paperSize.Width,
                    Height = paperSize.Height
                });
            }

            LabelSizeOption customOption = new LabelSizeOption
            {
                DisplayName = "Custom size...",
                IsCustom = true
            };

            cmbLabelSize.Items.Add(customOption);

            int savedWidth;
            int savedHeight;
            string savedSizeName;

            if (TryGetSavedPrinterLabelSize(printerName, out savedWidth, out savedHeight, out savedSizeName))
            {
                LabelSizeOption matchingSize = cmbLabelSize.Items
                    .Cast<LabelSizeOption>()
                    .FirstOrDefault(option => !option.UsePrinterDefault && !option.IsCustom && option.Width == savedWidth && option.Height == savedHeight);

                if (matchingSize != null)
                {
                    cmbLabelSize.SelectedItem = matchingSize;
                }
                else
                {
                    cmbLabelSize.SelectedItem = customOption;
                    numLabelWidth.Value = ClampMillimeters(ToMillimeters(savedWidth), numLabelWidth.Minimum, numLabelWidth.Maximum);
                    numLabelHeight.Value = ClampMillimeters(ToMillimeters(savedHeight), numLabelHeight.Minimum, numLabelHeight.Maximum);
                }
            }
            else
            {
                cmbLabelSize.SelectedIndex = 0;
            }

            loadingLabelSizes = false;
            UpdateCustomSizeControls();
        }

        private void UpdateCustomSizeControls()
        {
            LabelSizeOption sizeOption = cmbLabelSize.SelectedItem as LabelSizeOption;
            bool isCustom = sizeOption != null && sizeOption.IsCustom;

            numLabelWidth.Enabled = isCustom;
            numLabelHeight.Enabled = isCustom;
            lblLabelWidth.Enabled = isCustom;
            lblLabelHeight.Enabled = isCustom;
        }

        private void LoadPrinters()
        {
            cmbPrinters.Items.Clear();

            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                cmbPrinters.Items.Add(printer);
            }
        }

        private static bool IsPrinterInstalled(string printerName)
        {
            return PrinterSettings.InstalledPrinters
                .Cast<string>()
                .Any(printer => string.Equals(printer, printerName, StringComparison.OrdinalIgnoreCase));
        }

        private static void SavePrinterLabelSize(string printerName, string sizeName, int width, int height, bool usePrinterDefault)
        {
            StringCollection entries = Properties.Settings.Default.PrinterLabelSizes;
            if (entries == null)
            {
                entries = new StringCollection();
                Properties.Settings.Default.PrinterLabelSizes = entries;
            }

            for (int index = entries.Count - 1; index >= 0; index--)
            {
                string[] parts = entries[index].Split('|');
                if (parts.Length >= 4 && string.Equals(Decode(parts[0]), printerName, StringComparison.OrdinalIgnoreCase))
                {
                    entries.RemoveAt(index);
                }
            }

            if (!usePrinterDefault && width > 0 && height > 0)
            {
                entries.Add(Encode(printerName) + "|" + width + "|" + height + "|" + Encode(sizeName));
            }

            Properties.Settings.Default.Save();
        }

        private static bool TryGetSavedPrinterLabelSize(string printerName, out int width, out int height, out string sizeName)
        {
            width = 0;
            height = 0;
            sizeName = string.Empty;

            StringCollection entries = Properties.Settings.Default.PrinterLabelSizes;
            if (entries == null)
            {
                return false;
            }

            foreach (string entry in entries)
            {
                string[] parts = entry.Split('|');
                if (parts.Length < 4)
                {
                    continue;
                }

                if (!string.Equals(Decode(parts[0]), printerName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!int.TryParse(parts[1], out width) || !int.TryParse(parts[2], out height) || width <= 0 || height <= 0)
                {
                    return false;
                }

                sizeName = Decode(parts[3]);
                return true;
            }

            return false;
        }

        private static string Encode(string value)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? string.Empty));
        }

        private static string Decode(string value)
        {
            try
            {
                return Encoding.UTF8.GetString(Convert.FromBase64String(value));
            }
            catch (FormatException)
            {
                return string.Empty;
            }
        }

        private static int ToHundredths(decimal millimeters)
        {
            return (int)Math.Round(millimeters * 100m / 25.4m);
        }

        private static decimal ToMillimeters(int hundredths)
        {
            return Math.Round((decimal)hundredths * 25.4m / 100m, 1);
        }

        private static decimal ClampMillimeters(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }

            if (value > maximum)
            {
                return maximum;
            }

            return value;
        }

        private static string FormatMillimeters(int hundredths)
        {
            return ToMillimeters(hundredths).ToString("0.#");
        }
    }
}
