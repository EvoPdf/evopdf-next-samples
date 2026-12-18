PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(pdfPrinter.PrinterName);

foreach (PdfPrinterPaperSize paperSize in capabilities.PaperSizes)
    Console.WriteLine("Paper {0}: {1} x {2} points", paperSize.Name, paperSize.Width, paperSize.Height);

foreach (PdfPrinterPaperSource paperSource in capabilities.PaperSources)
    Console.WriteLine("Paper source {0}", paperSource.Name);
