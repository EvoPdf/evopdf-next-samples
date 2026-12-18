pdfDocument.AddText(new PdfTextElement(userComment, bodyFont)
{
    // A {page_number} typed by the user stays in the text as it is
    ReplacePagePlaceholders = false
});
