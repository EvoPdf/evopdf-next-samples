using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    Console.WriteLine("{0} at {1},{2}", line.Text, line.Bounds.X, line.Bounds.Y);

    foreach (PdfTextWord word in line.Words)
        Console.WriteLine("  {0}: {1} x {2} points", word.Text, word.Bounds.Width, word.Bounds.Height);
}
