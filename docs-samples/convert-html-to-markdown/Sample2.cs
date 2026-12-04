// Create a HTML to Markdown converter object with default settings
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the HTML string to a Markdown string
// The base URL is used to resolve the relative URLs found in the HTML string
string markdown = htmlToMarkdownConverter.ConvertHtml("<h1>Title</h1><p>The first paragraph</p>", "https://www.example.com/");
