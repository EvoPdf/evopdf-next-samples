byte[] pdf = Files.readAllBytes(Paths.get("merged.pdf"));
String text = new PdfToTextConverter().convertToText(pdf);
String markdown = new PdfToMarkdownConverter().convertToMarkdown(pdf);
