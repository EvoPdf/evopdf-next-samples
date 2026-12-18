using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    Console.WriteLine("{0} ({1}), {2}, in the Attachments panel: {3}, page: {4}",
        embeddedFile.FileName, embeddedFile.MimeType, embeddedFile.Relationship,
        embeddedFile.InAttachmentsPanel, embeddedFile.PageNumber);
}
