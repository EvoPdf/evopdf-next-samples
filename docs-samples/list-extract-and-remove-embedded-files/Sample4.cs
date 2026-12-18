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
