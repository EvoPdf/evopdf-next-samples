# List, Extract and Remove Attached Files of Existing PDF

The `PdfEditor` class lists the files attached to an existing PDF document, reads the content of each file and removes the files you do not want to keep. Both kinds of attached files are listed: the files of the Attachments panel of the PDF viewers and the files attached to the pages as icons. Each file is described by a `PdfEmbeddedFile` object.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/list-extract-and-remove-embedded-files.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | List the Attached Files | 8 |
| `Sample2.cs` | Save the Attached Files in a Folder | 9 |
| `Sample3.cs` | Remove the Executable Files | 7 |
| `Sample4.cs` | Code Sample - List, Extract and Remove Attached Files | 39 |

## List the Attached Files (Sample1.cs)

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    Console.WriteLine("{0} ({1}), {2}, in the Attachments panel: {3}, page: {4}",
        embeddedFile.FileName, embeddedFile.MimeType, embeddedFile.Relationship,
        embeddedFile.InAttachmentsPanel, embeddedFile.PageNumber);
}
```

## Save the Attached Files in a Folder (Sample2.cs)

```csharp
foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    // Use only the name of the file, without any folder written in the document
    string outputPath = Path.Combine(outputFolder, Path.GetFileName(embeddedFile.FileName));
    embeddedFile.SaveToFile(outputPath);

    // Or read the content in memory
    byte[] fileContent = embeddedFile.GetData();
}
```

## Remove the Executable Files (Sample3.cs)

```csharp
foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    if (string.Equals(Path.GetExtension(embeddedFile.FileName), ".exe", StringComparison.OrdinalIgnoreCase))
        pdfEditor.RemoveEmbeddedFile(embeddedFile);
}

byte[] outPdfBuffer = pdfEditor.Save();
```

## Code Sample - List, Extract and Remove Attached Files (Sample4.cs)

```csharp
using System;
using System.IO;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class EmbeddedFilesSample
{
    // Saves the files attached to a PDF document in a folder, then removes them from the document
    public static void ExtractAndRemoveFiles(string inputPdfPath, string outputFolder, string outputPdfPath)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        Directory.CreateDirectory(outputFolder);

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, null);

        // The files of the Attachments panel and the files attached to the pages as icons
        PdfEmbeddedFile[] embeddedFiles = pdfEditor.GetEmbeddedFiles();
        Console.WriteLine("The document has {0} attached files", embeddedFiles.Length);

        foreach (PdfEmbeddedFile embeddedFile in embeddedFiles)
        {
            Console.WriteLine("{0}: {1}, {2}, page {3}", embeddedFile.FileName,
                embeddedFile.Description ?? "no description", embeddedFile.MimeType ?? "no MIME type",
                embeddedFile.PageNumber);

            // The content is read while the editor is open, before the document is saved.
            // Only the name of the file is used, without any folder written in the document
            embeddedFile.SaveToFile(Path.Combine(outputFolder, Path.GetFileName(embeddedFile.FileName)));

            // The file is removed from the Attachments panel and from the pages
            pdfEditor.RemoveEmbeddedFile(embeddedFile);
        }

        pdfEditor.SaveToFile(outputPdfPath);
    }
}
```
