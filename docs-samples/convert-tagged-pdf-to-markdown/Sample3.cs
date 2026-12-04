// Convert the pages from 2 to 5
string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown("document.pdf", 2, 5);

// Convert from the page 3 to the end of the document
string markdownFromPage = taggedPdfToMarkdownConverter.ConvertToMarkdown("document.pdf", 3);
