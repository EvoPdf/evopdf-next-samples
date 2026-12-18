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
