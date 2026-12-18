try (PdfDocument document = new PdfDocument()) {
    PdfFont font = PdfFontManager.createStandardFont(
        PdfStandardFont.Helvetica, 14);
    document.addText(new PdfTextElement("Created from Java", font));
    document.saveToFile("created.pdf");
}
