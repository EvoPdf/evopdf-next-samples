byte[] pdf = Files.readAllBytes(Paths.get("report.pdf"));
try (PdfTagger tagger = new PdfTagger(pdf)) {
    tagger.setLanguage("en-US");
    tagger.autoTag();
    tagger.saveToFile("report-tagged.pdf");
}
