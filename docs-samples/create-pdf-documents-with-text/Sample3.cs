PdfFont textFont = PdfFontManager.CreateFont(Path.Combine(fontsPath, "DejaVuSerif.ttf"), 12f);

string missingCharacters = textFont.GetMissingCharacters(text);
if (missingCharacters.Length > 0)
{
    // Use another font that has the characters of the text
    Console.WriteLine("Missing characters: {0}", missingCharacters);
    textFont = PdfFontManager.CreateFont(Path.Combine(fontsPath, "NotoSansSymbols.ttf"), 12f);
}

pdfDocument.AddText(new PdfTextElement(text, textFont));
