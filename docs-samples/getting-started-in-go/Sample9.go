pdf, err := os.ReadFile("merged.pdf")
text, err := evopdfnext.NewPdfToTextConverter().ConvertToText(pdf)
markdown, err := evopdfnext.NewPdfToMarkdownConverter().ConvertToMarkdown(pdf)
