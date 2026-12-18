foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    if (string.Equals(Path.GetExtension(embeddedFile.FileName), ".exe", StringComparison.OrdinalIgnoreCase))
        pdfEditor.RemoveEmbeddedFile(embeddedFile);
}

byte[] outPdfBuffer = pdfEditor.Save();
