foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(2))
{
    if (annotation.Type == "Ink")
        pdfEditor.RemoveAnnotation(annotation);
}

byte[] outPdfBuffer = pdfEditor.Save();
