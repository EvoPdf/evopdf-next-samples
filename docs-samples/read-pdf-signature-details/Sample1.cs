using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfSignatureDetails signature in pdfEditor.GetSignatures())
{
    Console.WriteLine("{0}: {1}, signed at {2}, intact: {3}, covers the whole document: {4}",
        signature.FieldName, signature.IsDocumentTimestamp ? "document time stamp" : signature.SignerName,
        signature.TimestampTime ?? signature.SigningTime, signature.IsIntact, signature.CoversWholeDocument);
}
