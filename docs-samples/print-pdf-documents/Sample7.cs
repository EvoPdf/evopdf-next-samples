pdfPrinter.JobName = "Monthly report";

PdfPrinterResult result = pdfPrinter.Print("report.pdf");
Console.WriteLine("{0} pages printed on {1} sheet sides by {2}", result.PageCount, result.SheetCount, result.PrinterName);
