# Read, Update and Remove Annotations of Existing PDF

The `PdfEditor` class reads the annotations of an existing PDF document, such as notes, links, text marks and drawings, changes their text, author, subject, color and visibility and removes them. Each annotation is described by a `PdfAnnotationInfo` object. The fields of the form are not annotations for this purpose: they are read and changed with `PdfEditor.Form`, as described in the topic.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/read-update-and-remove-pdf-annotations.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | List the Annotations of All the Pages | 10 |
| `Sample2.cs` | Change the Author and the Color of the Annotations | 16 |
| `Sample3.cs` | Remove the Drawings of a Page | 7 |
| `Sample4.cs` | Code Sample - Read, Update and Remove Annotations | 55 |

## List the Annotations of All the Pages (Sample1.cs)

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
{
    foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(pageNumber))
    {
        Console.WriteLine("Page {0}: {1} at {2},{3} by {4}: {5}", annotation.PageNumber, annotation.Type,
            annotation.Bounds.X, annotation.Bounds.Y, annotation.Author, annotation.Contents);
    }
}
```

## Change the Author and the Color of the Annotations (Sample2.cs)

```csharp
foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(1))
{
    if (annotation.Type == "Text")
    {
        // A note: change its text and its author
        annotation.Contents = "Reviewed";
        annotation.Author = "Reviewer";
        pdfEditor.UpdateAnnotation(annotation);
    }
    else if (annotation.Type == "Highlight")
    {
        // A text mark: change its color
        annotation.Color = PdfColor.Yellow;
        pdfEditor.UpdateAnnotation(annotation);
    }
}
```

## Remove the Drawings of a Page (Sample3.cs)

```csharp
foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(2))
{
    if (annotation.Type == "Ink")
        pdfEditor.RemoveAnnotation(annotation);
}

byte[] outPdfBuffer = pdfEditor.Save();
```

## Code Sample - Read, Update and Remove Annotations (Sample4.cs)

```csharp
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
```
