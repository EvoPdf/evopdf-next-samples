# Convert Word to PDF with Document Headers and Footers

The Word to PDF Converter renders the running header and footer of the Word document on the PDF pages, with the page number and page count fields they contain and with a different first page when the document has one. The feature is controlled by the `WordToPdfDocumentOptions.UseHeaderFooterFromWord` property, which is true by default.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-word-to-pdf-with-document-headers-and-footers.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Use the Header and Footer of the Word Document | 1 |
| `Sample2.cs` | Replace the Document Footer | 3 |
| `Sample3.cs` | Code Sample - Convert Word to PDF with Document Headers and Footers | 39 |

## Use the Header and Footer of the Word Document (Sample1.cs)

```csharp
wordToPdfConverter.PdfDocumentOptions.UseHeaderFooterFromWord = true;
```

## Replace the Document Footer (Sample2.cs)

```csharp
wordToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.Html = footerHtml;
wordToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.HtmlBaseUrl = footerHtmlBaseUrl;
wordToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.AutoSizeContentHeight = true;
```

## Code Sample - Convert Word to PDF with Document Headers and Footers (Sample3.cs)

```csharp
// Use EVO PDF Namespace
using EvoPdf.Next;

public byte[] ConvertWordToPdfWithDocumentHeaders(byte[] inputWordBytes, bool useHeaderFooterFromWord,
    string headerHtml, string footerHtml, string htmlBaseUrl)
{
    // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
    // Licensing.LicenseKey = "your-license-key";

    // Create a Word to PDF converter object with default settings
    WordToPdfConverter wordToPdfConverter = new WordToPdfConverter();

    // Render the header and the footer of the Word document on the PDF pages, with the page
    // number and page count fields they contain and with a different first page when the
    // document has one. A HTML header or footer set in the converter takes the place of the
    // document one
    wordToPdfConverter.PdfDocumentOptions.UseHeaderFooterFromWord = useHeaderFooterFromWord;

    if (!string.IsNullOrEmpty(headerHtml))
    {
        // A HTML header set in the converter takes the place of the document header
        wordToPdfConverter.PdfDocumentOptions.PdfHtmlHeader.Html = headerHtml;
        wordToPdfConverter.PdfDocumentOptions.PdfHtmlHeader.HtmlBaseUrl = htmlBaseUrl;
        wordToPdfConverter.PdfDocumentOptions.PdfHtmlHeader.AutoSizeContentHeight = true;
    }

    if (!string.IsNullOrEmpty(footerHtml))
    {
        // A HTML footer set in the converter takes the place of the document footer
        wordToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.Html = footerHtml;
        wordToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.HtmlBaseUrl = htmlBaseUrl;
        wordToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.AutoSizeContentHeight = true;
    }

    // The buffer to receive the generated PDF document
    byte[] outPdfBuffer = wordToPdfConverter.ConvertToPdf(inputWordBytes);

    return outPdfBuffer;
}
```
