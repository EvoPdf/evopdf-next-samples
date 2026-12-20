# Reduce the File Size of Existing PDF

The `PdfOptimizer` class makes an existing PDF document smaller without changing how its pages look. The document is written in a compact form, the data stored more than once, like the fonts and the images repeated in a document made by merging, is kept once and the data stored without compression is compressed. The images are not resampled and no content is removed.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/reduce-pdf-file-size.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create an Optimizer | 4 |
| `Sample2.cs` | Optimize a PDF Document | 5 |
| `Sample3.cs` | Report the Saved Bytes | 5 |
| `Sample4.cs` | Code Sample - Reduce the Size of a PDF Document | 36 |

## Create an Optimizer (Sample1.cs)

```csharp
PdfOptimizer optimizer = new PdfOptimizer();

// Also remove the page thumbnails and the private data of the applications that made the document
optimizer.RemovePrivateData = true;
```

## Optimize a PDF Document (Sample2.cs)

```csharp
// From memory to memory
byte[] optimizedPdf = optimizer.Optimize(inputPdfBytes, null);

// From a file to a file
optimizer.OptimizeToFile("merged.pdf", "merged-small.pdf", null);
```

## Report the Saved Bytes (Sample3.cs)

```csharp
PdfOptimizationResult result = optimizer.Result;
long savedBytes = result.OriginalSize - result.OptimizedSize;

Console.WriteLine("{0} bytes saved, {1} duplicates merged, {2} streams compressed",
    savedBytes, result.DuplicatesMerged, result.StreamsCompressed);
```

## Code Sample - Reduce the Size of a PDF Document (Sample4.cs)

```csharp
using System;
using System.IO;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class ReducePdfFileSizeSample
{
    // Optimizes a PDF file and writes the optimized document to another file
    public static void ReduceFileSize(string inputPdfPath, string outputPdfPath, string password)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        PdfOptimizer optimizer = new PdfOptimizer
        {
            // The default values, shown here for clarity
            CompressObjects = true,
            CompressStreams = true,
            MergeDuplicates = true,

            // Remove the page thumbnails and the private data of the applications that made the document
            RemovePrivateData = true
        };

        // A protected document is opened with its password and returned without protection
        optimizer.OptimizeToFile(inputPdfPath, outputPdfPath, password);

        PdfOptimizationResult result = optimizer.Result;
        Console.WriteLine("Original size: {0} bytes", result.OriginalSize);
        Console.WriteLine("Optimized size: {0} bytes", result.OptimizedSize);
        Console.WriteLine("Duplicates merged: {0}", result.DuplicatesMerged);
        Console.WriteLine("Streams compressed: {0}", result.StreamsCompressed);
        Console.WriteLine("Password protection removed: {0}", result.EncryptionRemoved);
    }
}
```
