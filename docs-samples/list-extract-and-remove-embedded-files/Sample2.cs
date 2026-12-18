foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    // Use only the name of the file, without any folder written in the document
    string outputPath = Path.Combine(outputFolder, Path.GetFileName(embeddedFile.FileName));
    embeddedFile.SaveToFile(outputPath);

    // Or read the content in memory
    byte[] fileContent = embeddedFile.GetData();
}
