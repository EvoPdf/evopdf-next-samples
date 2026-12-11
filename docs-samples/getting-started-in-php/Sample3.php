use EvoPdf\Next\Client\HtmlToPdfConverter;
use EvoPdf\Next\Client\PdfPageSize;

$converter = new HtmlToPdfConverter();
$options = $converter->pdfDocumentOptions;
$options->pdfPageSize = PdfPageSize::a4();
$options->pdfHtmlFooter->html = 'Page {page_number} of {total_pages}';

// a web page, by URL
$converter->convertUrlToFile('https://www.evopdf.com', 'page.pdf');

// an HTML string, with the base URL of its images and CSS
$pdf = $converter->convertHtml(
    '<h1>Hello World</h1>', 'https://www.evopdf.com');
