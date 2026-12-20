# Getting Started with EvoPdf Next in PHP

This topic shows how to use EvoPdf Next in a PHP application: how to add the library, how to connect it to your EvoPdf Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-php.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Install the Package | 1 |
| `Sample2.php` | Set the Address of the Service | 4 |
| `Sample3.php` | Convert HTML to PDF | 14 |
| `Sample4.php` | Convert a Page That Lives on Your Computer | 3 |
| `Sample5.php` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample6.php` | Convert HTML to Markdown | 2 |
| `Sample7.php` | Create a PDF Document | 6 |
| `Sample8.php` | Merge PDF Documents | 4 |
| `Sample9.php` | Reduce the Size of PDF Documents and Convert Them to PDF/A | 14 |
| `Sample10.php` | Extract Text and Markdown from a PDF | 3 |
| `Sample11.php` | Tag a PDF for Accessibility | 4 |
| `Sample12.php` | Documents and Files | 2 |
| `Sample13.php` | Handle the Errors | 9 |

## Install the Package (Sample1.sh)

```bash
composer require evopdf/next-client
```

## Set the Address of the Service (Sample2.php)

```php
use EvoPdf\Next\Client\ServiceConnection;

ServiceConnection::setDefault(
    new ServiceConnection('http://127.0.0.1:8440'));
```

## Convert HTML to PDF (Sample3.php)

```php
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
```

## Convert a Page That Lives on Your Computer (Sample4.php)

```php
$converter = new HtmlToPdfConverter();
$converter->sendLocalResources = true;
$converter->convertUrlToFile('/home/user/site/index.html', 'site.pdf');
```

## Convert Word, Excel, RTF and Markdown to PDF (Sample5.php)

```php
$converter = new WordToPdfConverter();
$converter->convertFileToPdfFile('contract.docx', 'contract.pdf');
```

## Convert HTML to Markdown (Sample6.php)

```php
$converter = new HtmlToMarkdownConverter();
$markdown = $converter->convertUrl('https://www.evopdf.com');
```

## Create a PDF Document (Sample7.php)

```php
$document = new PdfDocument();
$font = PdfFontManager::createStandardFont(
    PdfStandardFont::Helvetica, 14);
$document->addText(
    new PdfTextElement('Created from PHP', $font));
$document->saveToFile('created.pdf');
```

## Merge PDF Documents (Sample8.php)

```php
$merge = new PdfMerge();
$merge->addPdfFromFile('page.pdf');
$merge->addPdfFromFile('contract.pdf');
$merge->saveToFile('merged.pdf');
```

## Reduce the Size of PDF Documents and Convert Them to PDF/A (Sample9.php)

```php
use EvoPdf\Next\Client\PdfOptimizer;
use EvoPdf\Next\Client\PdfStandard;
use EvoPdf\Next\Client\PdfStandardConverter;

$optimizer = new PdfOptimizer();
$optimizer->optimizeFileToFile('report.pdf', 'report-small.pdf');
$saved = $optimizer->result->originalSize - $optimizer->result->optimizedSize;

$converter = new PdfStandardConverter();
$converter->pdfStandard = PdfStandard::PdfA3b;
$converter->convertFileToFile('invoice.pdf', 'invoice-archive.pdf');
foreach ($converter->result->remainingIssues as $issue) {
    echo $issue, PHP_EOL;
}
```

## Extract Text and Markdown from a PDF (Sample10.php)

```php
$pdf = file_get_contents('merged.pdf');
$text = (new PdfToTextConverter())->convertToText($pdf);
$markdown = (new PdfToMarkdownConverter())->convertToMarkdown($pdf);
```

## Tag a PDF for Accessibility (Sample11.php)

```php
$tagger = PdfTagger::fromFile('report.pdf');
$tagger->language = 'en-US';
$tagger->autoTag();
$tagger->saveToFile('report-tagged.pdf');
```

## Documents and Files (Sample12.php)

```php
ServiceConnection::setDefault(
    new ServiceConnection($address, $apiKey, 600, true));
```

## Handle the Errors (Sample13.php)

```php
try {
    $text = (new PdfToTextConverter())->convertToText($pdf);
} catch (EvoPdfNextSourcePdfException $error) {
    // the document is not a PDF or it cannot be opened
    throw $error;
} catch (EvoPdfNextClientException $error) {
    echo $error->getErrorCode(), ' ', $error->getHttpStatus(), ' ',
        $error->getDetail(), ' ', $error->getRequestId();
}
```
