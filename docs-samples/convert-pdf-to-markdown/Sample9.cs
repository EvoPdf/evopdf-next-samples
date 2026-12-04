PdfToMarkdownConverter pdfToMarkdownConverter = new PdfToMarkdownConverter();

string markdown = await pdfToMarkdownConverter.ConvertToMarkdownAsync(pdfBytes, cancellationToken);
