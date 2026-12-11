using EvoPdf.Next.Client;

ServiceConnection.Default =
    new ServiceConnection("http://127.0.0.1:8440");

var converter = new HtmlToPdfConverter();
converter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
converter.PdfDocumentOptions.PdfHtmlFooter.Html =
    "Page {page_number} of {total_pages}";

// a web page, by URL
converter.ConvertUrlToFile("https://www.evopdf.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.ConvertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com");
