const optimizer = new PdfOptimizer();
await optimizer.optimizeToFile("report.pdf", "report-small.pdf");
const saved = (optimizer.result?.originalSize ?? 0) - (optimizer.result?.optimizedSize ?? 0);

const converter = new PdfStandardConverter({ pdfStandard: "PdfA3b" });
await converter.convertToFile("invoice.pdf", "invoice-archive.pdf");
for (const issue of converter.result?.remainingIssues ?? []) {
    console.log(issue);
}
