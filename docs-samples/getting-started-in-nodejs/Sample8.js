const merge = new PdfMerge();
await merge.addPdf("page.pdf");
await merge.addPdf("contract.pdf");
await merge.saveToFile("merged.pdf");
