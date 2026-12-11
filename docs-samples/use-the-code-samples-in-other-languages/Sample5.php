$converter = new HtmlToPdfConverter();
$converter->pdfDocumentOptions->pdfPageSize = PdfPageSize::a4();
$converter->pdfDocumentOptions->pdfPageOrientation = PdfPageOrientation::Landscape;
$converter->pdfDocumentOptions->topMargin = 20;
$converter->pdfSecurityOptions->userPassword = 'user';
$pdf = $converter->convertUrl('https://www.evopdf.com');
