// Create an RTF to Markdown converter instance
RtfToMarkdownConverter rtfToMarkdownConverter = new RtfToMarkdownConverter();

// Convert the RTF file to a Markdown string
string markdown = rtfToMarkdownConverter.ConvertFileToMarkdown("document.rtf");
