import { HtmlToPdfConverter, PdfPageSize } from "@evopdf/next-client";

const converter = new HtmlToPdfConverter();
converter.pdfDocumentOptions.pdfPageSize = PdfPageSize.A4;
converter.pdfDocumentOptions.pdfHtmlFooter.html =
    "Page {page_number} of {total_pages}";

// a web page, by URL
await converter.convertUrlToFile("https://www.evopdf.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
const pdf = await converter.convertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com");
