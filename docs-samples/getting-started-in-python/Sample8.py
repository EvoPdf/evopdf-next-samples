with open("merged.pdf", "rb") as file:
    pdf = file.read()
text = PdfToTextConverter().convert_to_text(pdf)
markdown = PdfToMarkdownConverter().convert_to_markdown(pdf)
