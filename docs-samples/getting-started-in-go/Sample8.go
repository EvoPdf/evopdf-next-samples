document := evopdfnext.NewPdfDocument(
    evopdfnext.NewPdfDocumentCreateSettings())
font := evopdfnext.PdfFontManager.CreateStandardFont(
    evopdfnext.PdfStandardFontHelvetica, 14,
    evopdfnext.PdfFontStyleNormal, evopdfnext.PdfColorBlack)
document.AddText(
    evopdfnext.NewPdfTextElementWithFont("Created from Go", font))
err := document.SaveToFile("created.pdf")
