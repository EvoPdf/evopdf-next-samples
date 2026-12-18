using System;
using System.IO;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class EditAnnotationsSample
{
    // Lists the annotations of a document, marks the notes as reviewed, makes the text highlights yellow,
    // removes the free hand drawings and saves the document
    public static void ReviewAnnotations(string inputPdfPath, string outputPdfPath, string password)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, password);

        for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
        {
            // The annotations the page had when the document was opened; the form fields are not listed
            PdfAnnotationInfo[] annotations = pdfEditor.GetAnnotations(pageNumber);

            foreach (PdfAnnotationInfo annotation in annotations)
            {
                Console.WriteLine("Page {0}: {1} at {2},{3}, {4} x {5} points, by {6}: {7}",
                    annotation.PageNumber, annotation.Type,
                    annotation.Bounds.X, annotation.Bounds.Y, annotation.Bounds.Width, annotation.Bounds.Height,
                    annotation.Author, annotation.Contents);

                switch (annotation.Type)
                {
                    case "Text":
                        // The text and the author of a note can be changed
                        annotation.Contents = "Reviewed: " + annotation.Contents;
                        annotation.Author = "Reviewer";
                        pdfEditor.UpdateAnnotation(annotation);
                        break;

                    case "Highlight":
                        // The color of a text mark can be changed
                        annotation.Color = PdfColor.Yellow;
                        pdfEditor.UpdateAnnotation(annotation);
                        break;

                    case "Ink":
                        // The annotation is removed together with its pop-up window and its replies
                        pdfEditor.RemoveAnnotation(annotation);
                        break;
                }
            }
        }

        pdfEditor.SaveToFile(outputPdfPath);
    }
}
