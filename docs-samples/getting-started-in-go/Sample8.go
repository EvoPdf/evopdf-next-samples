merge := evopdfnext.NewPdfMerge()
merge.AddPdfFromFile("page.pdf", "")
merge.AddPdfFromFile("contract.pdf", "")
err := merge.SaveToFile("merged.pdf")
