converter := evopdfnext.NewHtmlToPdfConverter()
converter.PdfDocumentOptions.PdfPageSize = evopdfnext.PdfPageSizeA4
converter.PdfDocumentOptions.PdfPageOrientation = evopdfnext.PdfPageOrientationLandscape
converter.PdfDocumentOptions.TopMargin = 20
converter.PdfSecurityOptions.UserPassword = "user"
pdf, err := converter.ConvertUrl("https://www.evopdf.com")
