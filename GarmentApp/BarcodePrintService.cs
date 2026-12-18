using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;

namespace GarmentApp
{
    public static class BarcodePrintService
    {
        public class BarcodeLabel
        {
            public string Barcode { get; set; }
            public string ItemName { get; set; }
            public string Size { get; set; }
            public string Mrp { get; set; }
            public string MrpLabel { get; set; }
            public string Qty { get; set; }
        }

        private const string ShopName = "JAGANNATH FASHION";

        public static bool PrintLabels(List<BarcodeLabel> selectedLabels, IWin32Window owner)
        {
            List<BarcodeLabel> validLabels = selectedLabels == null
                ? new List<BarcodeLabel>()
                : selectedLabels.Where(x => x != null && !string.IsNullOrWhiteSpace(x.Barcode)).ToList();

            if (validLabels.Count == 0)
            {
                MessageBox.Show(
                    owner,
                    "Please check at least one saved barcode to print.",
                    "No Barcode Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            using (BarcodePrintForm printerForm = new BarcodePrintForm())
            {
                if (printerForm.ShowDialog(owner) != DialogResult.OK || string.IsNullOrWhiteSpace(printerForm.SelectedPrinter))
                {
                    return false;
                }

                return PrintToPrinter(
                    validLabels,
                    printerForm.SelectedPrinter,
                    printerForm.SelectedPaperSizeName,
                    printerForm.SelectedPaperWidth,
                    printerForm.SelectedPaperHeight,
                    printerForm.UsePrinterDefaultSize,
                    owner);
            }
        }

        private static bool PrintToPrinter(
            List<BarcodeLabel> labels,
            string printerName,
            string paperSizeName,
            int paperWidth,
            int paperHeight,
            bool usePrinterDefaultSize,
            IWin32Window owner)
        {
            try
            {
                using (PrintDocument printDoc = new PrintDocument())
                {
                    printDoc.DocumentName = "Barcode Labels";
                    printDoc.PrinterSettings.PrinterName = printerName;

                    if (!printDoc.PrinterSettings.IsValid)
                    {
                        MessageBox.Show(
                            owner,
                            "The selected printer is not available.",
                            "Print Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!usePrinterDefaultSize && paperWidth > 0 && paperHeight > 0)
                    {
                        string selectedPaperName = string.IsNullOrWhiteSpace(paperSizeName) ? "Barcode Label" : paperSizeName;
                        printDoc.DefaultPageSettings.PaperSize = new PaperSize(selectedPaperName, paperWidth, paperHeight);
                    }

                    printDoc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

                    int currentIndex = 0;
                    printDoc.PrintPage += (sender, e) =>
                    {
                        if (currentIndex >= labels.Count)
                        {
                            e.HasMorePages = false;
                            return;
                        }

                        DrawLabel(e, labels[currentIndex]);
                        currentIndex++;
                        e.HasMorePages = currentIndex < labels.Count;
                    };

                    printDoc.Print();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    owner,
                    "Barcode printing failed: " + ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private static void DrawLabel(PrintPageEventArgs e, BarcodeLabel data)
        {
            Graphics g = e.Graphics;
            RectangleF pageBounds = e.PageBounds;

            if (pageBounds.Width <= 0 || pageBounds.Height <= 0)
            {
                return;
            }

            float padding = Math.Max(4f, Math.Min(pageBounds.Width, pageBounds.Height) * 0.04f);
            RectangleF content = new RectangleF(
                pageBounds.Left + padding,
                pageBounds.Top + padding,
                pageBounds.Width - (padding * 2),
                pageBounds.Height - (padding * 2));

            if (content.Width <= 0 || content.Height <= 0)
            {
                return;
            }

            float heightInches = content.Height / 100f;
            float headerPoints = Math.Max(6f, Math.Min(24f, heightInches * 72f * 0.16f));
            float normalPoints = Math.Max(5f, Math.Min(16f, heightInches * 72f * 0.11f));

            using (Font fontTitle = new Font("Arial", headerPoints, FontStyle.Bold))
            using (Font fontNormal = new Font("Arial", normalPoints))
            using (StringFormat lineFormat = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center
            })
            {
                float barcodeAreaHeight = content.Height * 0.42f;
                float textAreaHeight = content.Height - barcodeAreaHeight;
                float headerHeight = textAreaHeight * 0.3f;

                RectangleF headerRect = new RectangleF(content.Left, content.Top, content.Width, headerHeight);
                g.DrawString(ShopName, fontTitle, Brushes.Black, headerRect, lineFormat);

                float infoTop = content.Top + headerHeight;
                float infoHeight = textAreaHeight - headerHeight;
                int lineCount = string.IsNullOrWhiteSpace(data.Qty) ? 3 : 4;
                float lineHeight = infoHeight / lineCount;

                DrawInfoLine(g, fontNormal, lineFormat, "Item: " + data.ItemName, content.Left, infoTop, content.Width, lineHeight);
                infoTop += lineHeight;

                DrawInfoLine(g, fontNormal, lineFormat, "Size: " + data.Size, content.Left, infoTop, content.Width, lineHeight);
                infoTop += lineHeight;

                if (!string.IsNullOrWhiteSpace(data.Qty))
                {
                    DrawInfoLine(g, fontNormal, lineFormat, "Qty: " + data.Qty, content.Left, infoTop, content.Width, lineHeight);
                    infoTop += lineHeight;
                }

                string mrpLabel = string.IsNullOrWhiteSpace(data.MrpLabel) ? "MRP" : data.MrpLabel;
                DrawInfoLine(g, fontNormal, lineFormat, mrpLabel + ": ₹" + data.Mrp, content.Left, infoTop, content.Width, lineHeight);

                RectangleF barcodeArea = new RectangleF(
                    content.Left,
                    content.Bottom - barcodeAreaHeight,
                    content.Width,
                    barcodeAreaHeight);

                BarcodeWriter writer = new BarcodeWriter
                {
                    Format = BarcodeFormat.CODE_128,
                    Options = new EncodingOptions
                    {
                        Width = 600,
                        Height = 160,
                        Margin = 2
                    },
                    Renderer = new BitmapRenderer()
                };

                try
                {
                    using (Bitmap barcodeImage = writer.Write(data.Barcode))
                    {
                        float aspectRatio = (float)barcodeImage.Width / barcodeImage.Height;
                        float drawWidth = barcodeArea.Width;
                        float drawHeight = drawWidth / aspectRatio;

                        if (drawHeight > barcodeArea.Height)
                        {
                            drawHeight = barcodeArea.Height;
                            drawWidth = drawHeight * aspectRatio;
                        }

                        RectangleF barcodeRect = new RectangleF(
                            barcodeArea.Left + ((barcodeArea.Width - drawWidth) / 2),
                            barcodeArea.Top + ((barcodeArea.Height - drawHeight) / 2),
                            drawWidth,
                            drawHeight);

                        g.DrawImage(barcodeImage, barcodeRect);
                    }
                }
                catch
                {
                    g.DrawString("Barcode: " + data.Barcode, fontNormal, Brushes.Black, barcodeArea, lineFormat);
                }
            }
        }

        private static void DrawInfoLine(
            Graphics graphics,
            Font font,
            StringFormat format,
            string text,
            float left,
            float top,
            float width,
            float height)
        {
            graphics.DrawString(text, font, Brushes.Black, new RectangleF(left, top, width, height), format);
        }
    }
}
