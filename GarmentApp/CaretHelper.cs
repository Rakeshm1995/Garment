using System;
using System.Windows.Forms;

namespace GarmentApp
{
    public static class CaretHelper
    {
        public static void Attach(Control root)
        {
            if (root == null)
            {
                return;
            }

            TextBoxBase textBox = root as TextBoxBase;
            if (textBox != null && !textBox.ReadOnly)
            {
                textBox.GotFocus += TextBox_GotFocus;
            }

            foreach (Control child in root.Controls)
            {
                Attach(child);
            }
        }

        private static void TextBox_GotFocus(object sender, EventArgs e)
        {
            TextBoxBase textBox = sender as TextBoxBase;
            if (textBox == null || textBox.ReadOnly)
            {
                return;
            }

            if (textBox.Text.Length > 0 && textBox.SelectionLength == 0)
            {
                textBox.SelectionStart = textBox.Text.Length;
                textBox.SelectionLength = 0;
                textBox.ScrollToCaret();
            }
        }
    }
}
