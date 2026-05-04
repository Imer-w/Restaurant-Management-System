using System;
using System.Drawing;
using System.Drawing.Printing;

namespace FastServePOS.Helpers
{
    public sealed class PrinterHelper
    {
        private readonly string _documentText;

        public PrinterHelper(string documentText)
        {
            _documentText = documentText ?? string.Empty;
        }

        public void Print(string printerName)
        {
            using (var printDocument = new PrintDocument())
            {
                if (!string.IsNullOrWhiteSpace(printerName))
                {
                    printDocument.PrinterSettings.PrinterName = printerName;
                }

                printDocument.PrintPage += PrintDocumentOnPrintPage;
                printDocument.Print();
            }
        }

        private void PrintDocumentOnPrintPage(object sender, PrintPageEventArgs e)
        {
            using (var font = new Font("Consolas", 9F))
            {
                e.Graphics.DrawString(_documentText, font, Brushes.Black, new RectangleF(0, 0, e.MarginBounds.Width, e.MarginBounds.Height));
            }
        }
    }
}
