merge = PdfMerge()
merge.add_pdf("page.pdf")
merge.add_pdf("contract.pdf")
merge.save_to_file("merged.pdf")
