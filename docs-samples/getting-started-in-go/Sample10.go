optimizer := evopdfnext.NewPdfOptimizer()
err := optimizer.OptimizeFileToFile("report.pdf", "report-small.pdf", "")
saved := optimizer.Result().OriginalSize - optimizer.Result().OptimizedSize

converter := evopdfnext.NewPdfStandardConverter()
converter.PdfStandard = evopdfnext.PdfStandardPdfA3b
err = converter.ConvertFileToFile("invoice.pdf", "invoice-archive.pdf", "")
for _, issue := range converter.Result().RemainingIssues {
    fmt.Println(issue)
}
