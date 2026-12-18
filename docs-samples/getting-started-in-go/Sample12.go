tagger, err := evopdfnext.NewPdfTaggerFromFile("report.pdf", "")
defer tagger.Dispose()
tagger.Language = "en-US"
err = tagger.AutoTag()
err = tagger.SaveToFile("report-tagged.pdf")
