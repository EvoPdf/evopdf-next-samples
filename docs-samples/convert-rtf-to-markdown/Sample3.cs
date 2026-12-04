// Convert the RTF document read from a stream
string markdownFromStream = rtfToMarkdownConverter.ConvertStreamToMarkdown(rtfStream);

// Convert the RTF content given as a string
string markdownFromString = rtfToMarkdownConverter.ConvertStringToMarkdown(rtfContent);
