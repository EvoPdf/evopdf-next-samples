<?php
// EvoPdf Next in PHP: the main operations, one after another.
//
// Usage: php quickstart.php [address of the service]
// The files are written in the output folder.
require __DIR__ . '/vendor/autoload.php';

use EvoPdf\Next\Client\EvoPdfNextClientException;
use EvoPdf\Next\Client\EvoPdfNextSourcePdfException;
use EvoPdf\Next\Client\HtmlToImageConverter;
use EvoPdf\Next\Client\HtmlToMarkdownConverter;
use EvoPdf\Next\Client\HtmlToPdfConverter;
use EvoPdf\Next\Client\ImageType;
use EvoPdf\Next\Client\MarkdownToPdfConverter;
use EvoPdf\Next\Client\PdfDocument;
use EvoPdf\Next\Client\PdfEditor;
use EvoPdf\Next\Client\PdfFontManager;
use EvoPdf\Next\Client\PdfMerge;
use EvoPdf\Next\Client\PdfOptimizer;
use EvoPdf\Next\Client\PdfPageOrientation;
use EvoPdf\Next\Client\PdfPageSize;
use EvoPdf\Next\Client\PdfRedactor;
use EvoPdf\Next\Client\PdfSplit;
use EvoPdf\Next\Client\PdfStandard;
use EvoPdf\Next\Client\PdfStandardConverter;
use EvoPdf\Next\Client\PdfStandardFont;
use EvoPdf\Next\Client\PdfTagger;
use EvoPdf\Next\Client\PdfTextElement;
use EvoPdf\Next\Client\PdfToImageConverter;
use EvoPdf\Next\Client\PdfToMarkdownConverter;
use EvoPdf\Next\Client\PdfToTextConverter;
use EvoPdf\Next\Client\ServiceConnection;
use EvoPdf\Next\Client\WordToPdfConverter;

// the address of your EvoPdf Next Self-hosted Service
$address = $argv[1] ?? 'http://127.0.0.1:8440';

// once, when the application starts; the API key only when the service has one
$apiKey = getenv('EVOPDF_API_KEY') ?: null;
ServiceConnection::setDefault(new ServiceConnection($address, $apiKey));

if (!is_dir('output')) {
    mkdir('output');
}

// HTML to PDF
$converter = new HtmlToPdfConverter();
$options = $converter->pdfDocumentOptions;
$options->pdfPageSize = PdfPageSize::a4();
$options->pdfPageOrientation = PdfPageOrientation::Landscape;
$options->pdfHtmlFooter->html = 'Page {page_number} of {total_pages}';

// a web page, by URL
$converter->convertUrlToFile('https://www.evopdf.com', 'output/page.pdf');

// an HTML string, with the base URL of its images and CSS; the PDF is a string of bytes
$pdf = $converter->convertHtml('<h1>Hello World</h1>', 'https://www.evopdf.com');
echo 'HTML to PDF: output/page.pdf; size of the PDF of the HTML string:', ' ', strlen($pdf), "\n";

// a PDF protected with a password
$protected = new HtmlToPdfConverter();
$protected->pdfDocumentOptions->topMargin = 20;
$protected->pdfSecurityOptions->userPassword = 'user';
$protected->convertHtmlToFile('<h1>Confidential</h1>', null, 'output/protected.pdf');
echo 'Protected PDF: output/protected.pdf', "\n";

// Word and Markdown to PDF
// a Word document; ExcelToPdfConverter is used the same way
(new WordToPdfConverter())->convertFileToPdfFile('../data/contract.docx', 'output/contract.pdf');

// a Markdown string
$notes = (new MarkdownToPdfConverter())->convertStringToPdf("# Notes\n\nCreated from **Markdown**.");
echo 'Word to PDF: output/contract.pdf; size of the PDF of the Markdown string:', ' ', strlen($notes), "\n";

// HTML to Markdown
$pageMarkdown = (new HtmlToMarkdownConverter())->convertUrl('https://www.evopdf.com');
echo 'HTML to Markdown, characters:', ' ', strlen($pageMarkdown), "\n";

// HTML to image
(new HtmlToImageConverter())->convertUrlToFile('https://www.evopdf.com', ImageType::Png, 'output/page.png');
echo 'HTML to image: output/page.png', "\n";

// create a PDF document
$document = new PdfDocument();
$font = PdfFontManager::createStandardFont(PdfStandardFont::Helvetica, 14);
$document->addText(new PdfTextElement('Created from PHP', $font));
$document->saveToFile('output/created.pdf');
echo 'Created PDF: output/created.pdf', "\n";

// edit a PDF document
$editor = PdfEditor::fromFile('output/page.pdf');
$pages = $editor->pageCount;
$editor->addText(1, new PdfTextElement('Reviewed', $font));
$editor->saveToFile('output/page-reviewed.pdf');
echo 'Edited PDF: output/page-reviewed.pdf', "\n";

// merge PDF documents
$merge = new PdfMerge();
$merge->addPdfFromFile('output/page.pdf');
$merge->addPdfFromFile('output/contract.pdf');
$merge->saveToFile('output/merged.pdf');
echo 'Merged PDF: output/merged.pdf', "\n";

// split a PDF document
$merged = file_get_contents('output/merged.pdf');
$parts = (new PdfSplit($merged))->splitByPageCount(2);
echo 'Split PDF, documents:', ' ', count($parts), "\n";

// PDF to text and to Markdown
$text = (new PdfToTextConverter())->convertToText($merged);
$markdown = (new PdfToMarkdownConverter())->convertToMarkdown($merged);
echo 'PDF to text and to Markdown, characters:', ' ', strlen($text), ' ', strlen($markdown), "\n";

// the pages of a PDF to images
// one image file for each page, named with the prefix and the page number; the folder must exist
if (!is_dir('output/images')) {
    mkdir('output/images');
}
(new PdfToImageConverter())->convertToImageFiles($pdf, 'output/images', 'page');
echo 'PDF to images: output/images', "\n";

// redact text in a PDF
$redactor = new PdfRedactor($pdf);
$found = $redactor->redactText('Hello World');
$redactor->saveToFile('output/redacted.pdf');
echo 'Redacted PDF: output/redacted.pdf', "\n";

// tag a PDF for accessibility
$tagger = PdfTagger::fromFile('output/created.pdf');
$tagger->language = 'en-US';
$tagger->autoTag();
$tagger->saveToFile('output/created-tagged.pdf');
echo 'Tagged PDF: output/created-tagged.pdf', "\n";

// reduce the size of a PDF
$optimizer = new PdfOptimizer();
$optimizer->optimizeFileToFile('output/merged.pdf', 'output/merged-small.pdf');
$saved = $optimizer->result->originalSize - $optimizer->result->optimizedSize;
echo 'Smaller PDF: output/merged-small.pdf; bytes saved:', ' ', $saved, "\n";

// convert a PDF to PDF/A
$archiver = new PdfStandardConverter();
$archiver->pdfStandard = PdfStandard::PdfA2b;
$archiver->convertFileToFile('output/created.pdf', 'output/created-archive.pdf');
$issues = $archiver->result->remainingIssues;
echo 'PDF/A: output/created-archive.pdf; issues left:', ' ', count($issues), "\n";

// the timeout of a request and a busy service
// every method returns when the service has answered; a longer timeout, in seconds,
// and a request refused by a busy service sent again
$connection = new ServiceConnection($address, $apiKey, 600, true);
$report = (new HtmlToPdfConverter($connection))->convertHtml('<h1>A long report</h1>');
echo 'Conversion with its own connection, size:', ' ', strlen($report), "\n";

// errors
// a file that is not a PDF
$uploaded = 'this is not a PDF';
try {
    $text = (new PdfToTextConverter())->convertToText($uploaded);
} catch (EvoPdfNextSourcePdfException $error) {
    echo 'The document is not a PDF or it cannot be opened', "\n";
} catch (EvoPdfNextClientException $error) {
    echo $error->getErrorCode(), ' ', $error->getHttpStatus(), ' ',
        $error->getDetail(), ' ', $error->getRequestId();
}
