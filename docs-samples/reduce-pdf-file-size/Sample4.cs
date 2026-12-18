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
