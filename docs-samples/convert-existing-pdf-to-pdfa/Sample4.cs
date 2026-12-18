using System;
using System.IO;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class ConvertToPdfASample
{
    // Converts a PDF file to PDF/A-3b and returns true when the converted document has no remaining issue
    public static bool ConvertToPdfA(string inputPdfPath, string outputPdfPath, string password)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        PdfStandardConverter converter = new PdfStandardConverter();

        // PDF/A-3b keeps the files attached to the document
        converter.PdfStandard = PdfStandard.PdfA3b;

        byte[] inputPdfBytes = File.ReadAllBytes(inputPdfPath);

        // The password is null when the document is not protected; the converted document is not protected
        byte[] archivePdfBytes = converter.Convert(inputPdfBytes, password);
        File.WriteAllBytes(outputPdfPath, archivePdfBytes);

        PdfStandardConversionResult result = converter.Result;

        Console.WriteLine("Converted to {0}", result.PdfStandard);
        Console.WriteLine("Fonts embedded: {0}", string.Join(", ", result.FontsEmbedded));
        Console.WriteLine("Fonts not embedded: {0}", string.Join(", ", result.FontsNotEmbedded));
        Console.WriteLine("Actions removed: {0}", result.ActionsRemoved);
        Console.WriteLine("Annotations removed: {0}", result.AnnotationsRemoved);
        Console.WriteLine("Annotations that received an appearance: {0}", result.AnnotationsWithoutAppearance);
        Console.WriteLine("Attached files removed: {0}", string.Join(", ", result.AttachmentsRemoved));
        Console.WriteLine("Signatures removed: {0}", result.SignaturesRemoved);
        Console.WriteLine("Password protection removed: {0}", result.EncryptionRemoved);

        foreach (string issue in result.RemainingIssues)
            Console.WriteLine("Remaining issue: {0}", issue);

        return !result.HasRemainingIssues;
    }
}
