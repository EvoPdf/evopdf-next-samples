using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class PrintPdfSample
{
    // Prints a PDF document on a printer, or on the default printer when the name is null,
    // and returns the number of printed pages
    public static async Task<int> PrintDocumentAsync(string pdfFilePath, string printerName, CancellationToken cancellationToken)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
            Console.WriteLine("{0}{1}", printerInfo.Name, printerInfo.IsDefault ? " (default)" : "");

        if (printerName == null)
            printerName = PdfPrinter.GetDefaultPrinterName();
        if (printerName == null)
            throw new InvalidOperationException("There is no default printer");

        // What the printer can do
        PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(printerName);

        // A printer object is used for a single print job
        PdfPrinter pdfPrinter = new PdfPrinter
        {
            PrinterName = printerName,
            JobName = Path.GetFileName(pdfFilePath),

            // The paper is looked up by name in the paper sizes of the printer
            PaperSize = new PdfPrinterPaperSize("A4"),
            Orientation = PdfPrinterOrientation.Auto,
            ColorMode = capabilities.ColorSupported ? PdfPrinterColorMode.Color : PdfPrinterColorMode.Grayscale,

            // The pages 1 to 3 and the pages from 5 to the end, two collated copies
            PageRanges = "1-3,5-",
            Copies = 2,
            Collate = true,
            Duplex = capabilities.DuplexSupported ? PdfPrinterDuplex.LongEdge : PdfPrinterDuplex.OneSided,

            // Make smaller only the pages larger than the printable area, with a margin of 18 points
            Scaling = PdfPrinterScaling.ShrinkToFit,
            Margins = new PdfPrinterMargins(18)
        };

        // Raised before each printed sheet side
        pdfPrinter.PrintPage += (sender, e) =>
        {
            Console.WriteLine("Printing page {0} on sheet side {1} of {2}", e.PageNumber, e.SheetNumber, e.SheetCount);
        };

        try
        {
            PdfPrinterResult result = await pdfPrinter.PrintAsync(pdfFilePath, cancellationToken);
            Console.WriteLine("{0} pages printed on {1}, job {2}", result.PageCount, result.PrinterName, result.JobId);
            return result.PageCount;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("The print job was cancelled and discarded");
            return 0;
        }
    }
}
