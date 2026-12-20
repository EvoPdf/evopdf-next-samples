# Set the Page Boxes of Existing PDF

A PDF page has up to five boxes that describe its areas. The `PdfEditor` class sets or removes a box of a page of an existing document with `PdfEditor.SetPageBox(Int32, PdfPageBox, PdfRectangleF)`, for example the crop box to show and print only a part of the page, or the trim and bleed boxes required by a print shop. The content of the page is not changed.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/set-pdf-page-boxes.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set the Crop Box and Remove the Art Box | 12 |
| `Sample2.cs` | Code Sample - Set the Boxes of the Pages for Printing | 40 |

## Set the Crop Box and Remove the Art Box (Sample1.cs)

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(1).MediaBox;

// Show and print only the part of the first page inside a border of 36 points
pdfEditor.SetPageBox(1, PdfPageBox.CropBox,
    new PdfRectangleF(36, 36, mediaBox.Width - 72, mediaBox.Height - 72));

// Remove the art box of the first page
pdfEditor.SetPageBox(1, PdfPageBox.ArtBox, null);

byte[] outPdfBuffer = pdfEditor.Save();
```

## Code Sample - Set the Boxes of the Pages for Printing (Sample2.cs)

```csharp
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
```
