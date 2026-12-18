PdfMerge merge = new PdfMerge();
merge.addPdf("page.pdf");
merge.addPdf("contract.pdf");
merge.saveToFile("merged.pdf");
