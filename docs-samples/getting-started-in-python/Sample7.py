document = PdfDocument()
font = PdfFontManager.create_standard_font(
    PdfStandardFont.Helvetica, 14)
document.add_text(
    PdfTextElement(text="Created from Python", font=font))
document.save_to_file("created.pdf")
