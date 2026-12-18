pdfPrinter.PageRanges = "1-3,7,10-";
pdfPrinter.Copies = 2;
pdfPrinter.Collate = true;

if (capabilities.DuplexSupported)
    pdfPrinter.Duplex = PdfPrinterDuplex.LongEdge;
