// Create a tagged PDF to Markdown converter instance
TaggedPdfToMarkdownConverter taggedPdfToMarkdownConverter = new TaggedPdfToMarkdownConverter();

// Convert the PDF file to a Markdown string
string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown("document.pdf");
