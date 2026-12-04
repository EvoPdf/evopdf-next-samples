HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

string markdown = await htmlToMarkdownConverter.ConvertUrlAsync("https://www.example.com", cancellationToken);
