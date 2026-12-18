foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
{
    Console.WriteLine("{0}{1}, status: {2}", printerInfo.Name,
        printerInfo.IsDefault ? " (default)" : "", printerInfo.Status ?? "unknown");
}

PdfPrinter pdfPrinter = new PdfPrinter();
pdfPrinter.PrinterName = PdfPrinter.GetDefaultPrinterName();
