with open("report.pdf", "rb") as file:
    tagger = PdfTagger(file.read())
tagger.language = "en-US"
tagger.auto_tag()
tagger.save_to_file("report-tagged.pdf")
