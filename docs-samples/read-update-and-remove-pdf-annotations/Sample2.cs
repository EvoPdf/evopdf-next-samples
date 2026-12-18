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
