// EvoPdf Next Client for .NET: the main operations, one after another.
//
// Usage: dotnet run -- [address of the service]
// The files are written in the output folder.
using EvoPdf.Next.Client;

// the address of your EvoPdf Next Self-hosted Service
string address = args.Length > 0 ? args[0] : "http://127.0.0.1:8440";

// once, when the application starts; the API key only when the service has one
string? apiKey = Environment.GetEnvironmentVariable("EVOPDF_API_KEY");
ServiceConnection.Default = new ServiceConnection(address, apiKey);

Directory.CreateDirectory("output");

// HTML to PDF
var converter = new HtmlToPdfConverter();
converter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
converter.PdfDocumentOptions.PdfPageOrientation = PdfPageOrientation.Landscape;
converter.PdfDocumentOptions.PdfHtmlFooter.Html = "Page {page_number} of {total_pages}";

// a web page, by URL
converter.ConvertUrlToFile("https://www.evopdf.com", "output/page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.ConvertHtml("<h1>Hello World</h1>", "https://www.evopdf.com");
Console.WriteLine($"HTML to PDF: output/page.pdf; size of the PDF of the HTML string: {pdf.Length}");

// a PDF protected with a password
var protectedConverter = new HtmlToPdfConverter();
protectedConverter.PdfDocumentOptions.TopMargin = 20;
protectedConverter.PdfSecurityOptions.UserPassword = "user";
protectedConverter.ConvertHtmlToFile("<h1>Confidential</h1>", null, "output/protected.pdf");
Console.WriteLine($"Protected PDF: output/protected.pdf");

// Word and Markdown to PDF
// a Word document; ExcelToPdfConverter is used the same way
new WordToPdfConverter().ConvertToPdfFile("../data/contract.docx", "output/contract.pdf");

// a Markdown string; the second argument is the base URL of its images
byte[] notes = new MarkdownToPdfConverter().ConvertStringToPdf("# Notes\n\nCreated from **Markdown**.", null);
Console.WriteLine($"Word to PDF: output/contract.pdf; size of the PDF of the Markdown string: {notes.Length}");

// HTML to Markdown
string pageMarkdown = new HtmlToMarkdownConverter().ConvertUrl("https://www.evopdf.com");
Console.WriteLine($"HTML to Markdown, characters: {pageMarkdown.Length}");

// HTML to image
new HtmlToImageConverter().ConvertUrlToFile("https://www.evopdf.com", ImageType.Png, "output/page.png");
Console.WriteLine($"HTML to image: output/page.png");

// create a PDF document
PdfFont font = PdfFontManager.CreateStandardFont(PdfStandardFont.Helvetica, 14);
using (var document = new PdfDocument())
{
    document.AddText(new PdfTextElement("Created from the .NET client", font));
    document.SaveToFile("output/created.pdf");
}
Console.WriteLine($"Created PDF: output/created.pdf");

// edit a PDF document
using (var editor = new PdfEditor("output/page.pdf"))
{
    int pageCount = editor.PageCount;
    editor.AddText(1, new PdfTextElement("Reviewed", font));
    editor.SaveToFile("output/page-reviewed.pdf");
}
Console.WriteLine($"Edited PDF: output/page-reviewed.pdf");

// merge PDF documents
using (var merge = new PdfMerge())
{
    merge.AddPdf("output/page.pdf");
    merge.AddPdf("output/contract.pdf");
    merge.SaveToFile("output/merged.pdf");
}
Console.WriteLine($"Merged PDF: output/merged.pdf");

// split a PDF document
byte[] merged = File.ReadAllBytes("output/merged.pdf");
var parts = new PdfSplit(merged).SplitByPageCount(2);
Console.WriteLine($"Split PDF, documents: {parts.Count}");

// PDF to text and to Markdown
string text = new PdfToTextConverter().ConvertToText(merged);
string markdown = new PdfToMarkdownConverter().ConvertToMarkdown(merged);
Console.WriteLine($"PDF to text and to Markdown, characters: {text.Length} {markdown.Length}");

// the pages of a PDF to images
// one image file for each page, named with the prefix and the page number; the folder must exist
Directory.CreateDirectory("output/images");
new PdfToImageConverter().ConvertToImageFiles(pdf, "output/images", "page");
Console.WriteLine($"PDF to images: output/images");

// redact text in a PDF
using (var redactor = new PdfRedactor(pdf))
{
    int found = redactor.RedactText("Hello World");
    redactor.SaveToFile("output/redacted.pdf");
}
Console.WriteLine($"Redacted PDF: output/redacted.pdf");

// tag a PDF for accessibility
using (var tagger = new PdfTagger("output/created.pdf"))
{
    tagger.Language = "en-US";
    tagger.AutoTag();
    tagger.SaveToFile("output/created-tagged.pdf");
}
Console.WriteLine($"Tagged PDF: output/created-tagged.pdf");

// reduce the size of a PDF
var optimizer = new PdfOptimizer();
optimizer.OptimizeToFile("output/merged.pdf", "output/merged-small.pdf");
long saved = optimizer.Result.OriginalSize - optimizer.Result.OptimizedSize;
Console.WriteLine($"Smaller PDF: output/merged-small.pdf; bytes saved: {saved}");

// convert a PDF to PDF/A
var archiver = new PdfStandardConverter { PdfStandard = PdfStandard.PdfA2b };
archiver.ConvertToFile("output/created.pdf", "output/created-archive.pdf");
var issues = archiver.Result.RemainingIssues;
Console.WriteLine($"PDF/A: output/created-archive.pdf; issues left: {issues.Length}");

// two conversions at the same time
Task<byte[]> first = new HtmlToPdfConverter().ConvertHtmlAsync("<h1>First</h1>", null);
Task<byte[]> second = new HtmlToPdfConverter().ConvertHtmlAsync("<h1>Second</h1>", null);
byte[][] both = await Task.WhenAll(first, second);
Console.WriteLine($"Asynchronous conversions, sizes: {both[0].Length} {both[1].Length}");

// errors
// a file that is not a PDF
byte[] uploaded = System.Text.Encoding.ASCII.GetBytes("this is not a PDF");
try
{
    text = new PdfToTextConverter().ConvertToText(uploaded);
}
catch (EvoPdfNextSourcePdfException)
{
    Console.WriteLine("The document is not a PDF or it cannot be opened");
}
catch (EvoPdfNextClientException e)
{
    Console.Error.WriteLine($"{e.Code} {e.HttpStatus} {e.Detail} {e.RequestId}");
}
