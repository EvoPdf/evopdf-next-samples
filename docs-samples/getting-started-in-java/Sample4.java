HtmlToPdfConverter converter = new HtmlToPdfConverter();
PdfDocumentOptions options = converter.getPdfDocumentOptions();
options.setPdfPageSize(PdfPageSize.A4);
options.getPdfHtmlFooter().setHtml("Page {page_number} of {total_pages}");

// a web page, by URL
converter.convertUrlToFile("https://www.evopdf.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.convertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com");
