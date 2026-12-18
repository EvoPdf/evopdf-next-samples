from evopdf_next_client import PdfOptimizer, PdfStandardConverter, PdfStandard

optimizer = PdfOptimizer()
optimizer.optimize_to_file("report.pdf", "report-small.pdf")
saved = optimizer.result.original_size - optimizer.result.optimized_size

converter = PdfStandardConverter()
converter.pdf_standard = PdfStandard.PdfA3b
converter.convert_to_file("invoice.pdf", "invoice-archive.pdf")
for issue in converter.result.remaining_issues:
    print(issue)
