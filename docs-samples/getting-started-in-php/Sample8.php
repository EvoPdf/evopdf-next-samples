$pdf = file_get_contents('merged.pdf');
$text = (new PdfToTextConverter())->convertToText($pdf);
$markdown = (new PdfToMarkdownConverter())->convertToMarkdown($pdf);
