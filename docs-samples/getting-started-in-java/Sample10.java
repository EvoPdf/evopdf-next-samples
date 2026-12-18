PdfOptimizer optimizer = new PdfOptimizer();
optimizer.optimizeToFile("report.pdf", "report-small.pdf");
long saved = optimizer.getResult().getOriginalSize() - optimizer.getResult().getOptimizedSize();

PdfStandardConverter converter = new PdfStandardConverter();
converter.setPdfStandard(PdfStandard.PdfA3b);
converter.convertToFile("invoice.pdf", "invoice-archive.pdf");
for (String issue : converter.getResult().getRemainingIssues()) {
    System.out.println(issue);
}
