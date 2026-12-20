# Convert Existing PDF to PDF/A

The `PdfStandardConverter` class turns an existing PDF document into a PDF/A document for long term archiving. The converted document declares the standard, has its fonts embedded and an output color profile and keeps nothing the standard does not allow. The fonts that were not embedded in the source document are embedded from the fonts installed on the machine, the annotations without an appearance receive one and a PDF 2.0 document is written as a PDF 1.7 document. The tags of an accessible document are kept.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-existing-pdf-to-pdfa.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a Converter to PDF/A-3b | 4 |
| `Sample2.cs` | Convert a PDF Document to PDF/A | 5 |
| `Sample3.cs` | Check the Result of the Conversion | 12 |
| `Sample4.cs` | Code Sample - Convert an Existing PDF to PDF/A | 43 |

## Create a Converter to PDF/A-3b (Sample1.cs)

```csharp
PdfStandardConverter converter = new PdfStandardConverter();

// PDF/A-2b is the default; PDF/A-3b keeps the attached files
converter.PdfStandard = PdfStandard.PdfA3b;
```

## Convert a PDF Document to PDF/A (Sample2.cs)

```csharp
// From memory to memory
byte[] archivePdf = converter.Convert(inputPdfBytes, null);

// From a file to a file, with the password of the source document
converter.ConvertToFile("contract.pdf", "contract-archive.pdf", "open-password");
```

## Check the Result of the Conversion (Sample3.cs)

```csharp
PdfStandardConversionResult result = converter.Result;

Console.WriteLine("Converted to {0}", result.PdfStandard);
Console.WriteLine("Fonts embedded: {0}", string.Join(", ", result.FontsEmbedded));
Console.WriteLine("Attached files removed: {0}", string.Join(", ", result.AttachmentsRemoved));

if (result.HasRemainingIssues)
{
    // The document is returned, but it does not fully conform to the standard
    foreach (string issue in result.RemainingIssues)
        Console.WriteLine("Remaining issue: {0}", issue);
}
```

## Code Sample - Convert an Existing PDF to PDF/A (Sample4.cs)

```csharp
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
```
