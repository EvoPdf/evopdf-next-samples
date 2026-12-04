// Create a HTML to Markdown converter object with default settings
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the web page to a Markdown string
string markdown = htmlToMarkdownConverter.ConvertUrl("https://www.example.com");
