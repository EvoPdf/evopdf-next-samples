$document = new PdfDocument();
$font = PdfFontManager::createStandardFont(
    PdfStandardFont::Helvetica, 14);
$document->addText(
    new PdfTextElement('Created from PHP', $font));
$document->saveToFile('created.pdf');
