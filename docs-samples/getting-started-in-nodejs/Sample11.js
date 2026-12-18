const tagger = new PdfTagger("report.pdf");
tagger.language = "en-US";
await tagger.autoTag();
await tagger.saveToFile("report-tagged.pdf");
