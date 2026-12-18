using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
{
    foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(pageNumber))
    {
        Console.WriteLine("Page {0}: {1} at {2},{3} by {4}: {5}", annotation.PageNumber, annotation.Type,
            annotation.Bounds.X, annotation.Bounds.Y, annotation.Author, annotation.Contents);
    }
}
