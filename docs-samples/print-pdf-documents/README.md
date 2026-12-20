# Print PDF Documents

The `PdfPrinter` class prints PDF documents on a printer of the system without showing any dialog, on Windows, Linux and macOS. The printer, the paper, the pages, the copies, the printing on both sides and the layout of the pages on the sheets are given by the properties of the object. The printers are the ones installed on the computer. On Linux and macOS these are the printers of the CUPS printing system, which has to be installed. A document can also be printed to a file instead of being sent to the printer.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/print-pdf-documents.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | List the Printers | 8 |
| `Sample2.cs` | Read the Capabilities of the Printer | 7 |
| `Sample3.cs` | Set the Paper, the Orientation and the Colors | 4 |
| `Sample4.cs` | Print Two Copies of Some Pages on Both Sides | 6 |
| `Sample5.cs` | Fit the Pages to the Paper with Margins | 5 |
| `Sample6.cs` | Print to a File on Windows | 2 |
| `Sample7.cs` | Print a PDF File | 4 |
| `Sample8.cs` | Print the First Page from Another Paper Source and Cancel a Long Job | 19 |
| `Sample9.cs` | Code Sample - Print a PDF Document | 69 |

## List the Printers (Sample1.cs)

```csharp
foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
{
    Console.WriteLine("{0}{1}, status: {2}", printerInfo.Name,
        printerInfo.IsDefault ? " (default)" : "", printerInfo.Status ?? "unknown");
}

PdfPrinter pdfPrinter = new PdfPrinter();
pdfPrinter.PrinterName = PdfPrinter.GetDefaultPrinterName();
```

## Read the Capabilities of the Printer (Sample2.cs)

```csharp
PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(pdfPrinter.PrinterName);

foreach (PdfPrinterPaperSize paperSize in capabilities.PaperSizes)
    Console.WriteLine("Paper {0}: {1} x {2} points", paperSize.Name, paperSize.Width, paperSize.Height);

foreach (PdfPrinterPaperSource paperSource in capabilities.PaperSources)
    Console.WriteLine("Paper source {0}", paperSource.Name);
```

## Set the Paper, the Orientation and the Colors (Sample3.cs)

```csharp
pdfPrinter.PaperSize = new PdfPrinterPaperSize("A4");
pdfPrinter.Orientation = PdfPrinterOrientation.Auto;
pdfPrinter.ColorMode = PdfPrinterColorMode.Grayscale;
pdfPrinter.Resolution = 600;
```

## Print Two Copies of Some Pages on Both Sides (Sample4.cs)

```csharp
pdfPrinter.PageRanges = "1-3,7,10-";
pdfPrinter.Copies = 2;
pdfPrinter.Collate = true;

if (capabilities.DuplexSupported)
    pdfPrinter.Duplex = PdfPrinterDuplex.LongEdge;
```

## Fit the Pages to the Paper with Margins (Sample5.cs)

```csharp
pdfPrinter.Scaling = PdfPrinterScaling.FitToPaper;
pdfPrinter.CenterOnPaper = true;

// A margin of a quarter inch on each side of the printable area
pdfPrinter.Margins = new PdfPrinterMargins(18);
```

## Print to a File on Windows (Sample6.cs)

```csharp
pdfPrinter.PrinterName = "Microsoft Print to PDF";
pdfPrinter.OutputFileName = @"C:\Output\printed.pdf";
```

## Print a PDF File (Sample7.cs)

```csharp
pdfPrinter.JobName = "Monthly report";

PdfPrinterResult result = pdfPrinter.Print("report.pdf");
Console.WriteLine("{0} pages printed on {1} sheet sides by {2}", result.PageCount, result.SheetCount, result.PrinterName);
```

## Print the First Page from Another Paper Source and Cancel a Long Job (Sample8.cs)

```csharp
pdfPrinter.PrintPage += (sender, e) =>
{
    // On Windows the first sheet is taken from another tray, for example a letterhead paper
    if (e.SheetNumber == 1 && capabilities.PaperSources.Length > 1)
        e.PaperSource = capabilities.PaperSources[1].Name;

    // Stop the job when it would need more than 200 sheet sides
    if (e.SheetCount > 200)
        e.Cancel = true;
};

try
{
    PdfPrinterResult result = await pdfPrinter.PrintAsync(pdfBytes, cancellationToken);
}
catch (OperationCanceledException)
{
    Console.WriteLine("The print job was cancelled");
}
```

## Code Sample - Print a PDF Document (Sample9.cs)

```csharp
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
```
