# Get the Text Lines and Words of PDF with Their Positions

The `PdfRedactor` class gives the text of a page of an existing PDF document as lines in reading order, each line with its words and the place each line and each word has on the page. This is useful to show the text of a document over its pages, to find where a value is printed in a form or an invoice, or to select the areas to redact, as described in the topic.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/get-pdf-text-lines-and-words.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Write the Lines and the Words of a Page | 9 |
| `Sample2.cs` | Read the Corners of a Line | 2 |
| `Sample3.cs` | Code Sample - Get the Text Lines and Words of a PDF Document | 39 |

## Write the Lines and the Words of a Page (Sample1.cs)

```csharp
using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    Console.WriteLine("{0} at {1},{2}", line.Text, line.Bounds.X, line.Bounds.Y);

    foreach (PdfTextWord word in line.Words)
        Console.WriteLine("  {0}: {1} x {2} points", word.Text, word.Bounds.Width, word.Bounds.Height);
}
```

## Read the Corners of a Line (Sample2.cs)

```csharp
PdfQuadF quad = line.Quad;
Console.WriteLine("From {0},{1} to {2},{3}", quad.TopLeft.X, quad.TopLeft.Y, quad.TopRight.X, quad.TopRight.Y);
```

## Code Sample - Get the Text Lines and Words of a PDF Document (Sample3.cs)

```csharp
using System;
using System.Collections.Generic;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class TextLinesSample
{
    // Writes the lines of text of all the pages and returns the rectangles of the words equal to a given text
    public static List<PdfRectangleF> FindWordPositions(string inputPdfPath, string password, string wordToFind)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        List<PdfRectangleF> positions = new List<PdfRectangleF>();

        using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfPath, password);

        for (int pageNumber = 1; pageNumber <= pdfRedactor.PageCount; pageNumber++)
        {
            // The lines of the page in reading order; an empty list when the page has no text
            List<PdfTextLine> lines = pdfRedactor.GetTextLines(pageNumber);

            foreach (PdfTextLine line in lines)
            {
                // In points, from the top left corner of the displayed page
                Console.WriteLine("Page {0} at {1:0.##},{2:0.##}: {3}", line.PageNumber, line.Bounds.X, line.Bounds.Y, line.Text);

                foreach (PdfTextWord word in line.Words)
                {
                    if (string.Equals(word.Text, wordToFind, StringComparison.OrdinalIgnoreCase))
                        positions.Add(word.Bounds);
                }
            }
        }

        return positions;
    }
}
```
