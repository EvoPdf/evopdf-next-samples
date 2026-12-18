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
