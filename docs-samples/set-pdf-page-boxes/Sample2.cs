using System;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class SetPageBoxesSample
{
    // Sets the trim box and the bleed box of every page for a document printed with a bleed of 9 points
    // around a trimmed page, and writes the boxes of the first page
    public static void SetPrintBoxes(string inputPdfPath, string outputPdfPath)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        const float bleed = 9;
        const float trimMargin = 18;

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, null);

        for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
        {
            // In points, from the top left corner of the media box, before the rotation of the page
            PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(pageNumber).MediaBox;

            PdfRectangleF trimBox = new PdfRectangleF(trimMargin, trimMargin,
                mediaBox.Width - 2 * trimMargin, mediaBox.Height - 2 * trimMargin);

            PdfRectangleF bleedBox = new PdfRectangleF(trimMargin - bleed, trimMargin - bleed,
                trimBox.Width + 2 * bleed, trimBox.Height + 2 * bleed);

            pdfEditor.SetPageBox(pageNumber, PdfPageBox.TrimBox, trimBox);
            pdfEditor.SetPageBox(pageNumber, PdfPageBox.BleedBox, bleedBox);
        }

        PdfPageInfo firstPage = pdfEditor.GetPdfPageInfo(1);
        Console.WriteLine("Media box: {0} x {1} points", firstPage.MediaBox.Width, firstPage.MediaBox.Height);

        pdfEditor.SaveToFile(outputPdfPath);
    }
}
