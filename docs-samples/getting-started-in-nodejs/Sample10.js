const pdf = await readFile("merged.pdf");
const text = await new PdfToTextConverter().convertToText(pdf);
const markdown = await new PdfToMarkdownConverter().convertToMarkdown(pdf);
