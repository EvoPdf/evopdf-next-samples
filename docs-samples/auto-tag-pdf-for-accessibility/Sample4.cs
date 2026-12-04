pdfTagger.AutoTag();

PdfTaggingResult result = pdfTagger.Result;
Console.WriteLine($"Headings: {result.Headings}, tables: {result.Tables}, figures: {result.Images.Length}");

// The scanned pages have no text to tag
if (result.PagesWithoutText.Length > 0)
    Console.WriteLine("Pages without text: " + string.Join(", ", result.PagesWithoutText));
