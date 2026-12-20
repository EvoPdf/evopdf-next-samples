# Use the Code Samples of the Documentation in Java, Python, Node.js, PHP and Go

The topics of this documentation describe the classes and the options of EvoPdf Next with code samples in C#. The libraries for Java, Python, Node.js, PHP and Go have the same classes and the same options, so a sample is written in another language by applying a few naming rules.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/use-the-code-samples-in-other-languages.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | A Sample in Each Language | 6 |
| `Sample2.java` | A Sample in Each Language | 6 |
| `Sample3.py` | A Sample in Each Language | 6 |
| `Sample4.js` | A Sample in Each Language | 6 |
| `Sample5.php` | A Sample in Each Language | 6 |
| `Sample6.go` | A Sample in Each Language | 6 |

## A Sample in Each Language (Sample1.cs)

```csharp
HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
converter.PdfDocumentOptions.PdfPageOrientation = PdfPageOrientation.Landscape;
converter.PdfDocumentOptions.TopMargin = 20;
converter.PdfSecurityOptions.UserPassword = "user";
byte[] pdf = converter.ConvertUrl("https://www.evopdf.com");
```

## A Sample in Each Language (Sample2.java)

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.getPdfDocumentOptions().setPdfPageSize(PdfPageSize.A4);
converter.getPdfDocumentOptions().setPdfPageOrientation(PdfPageOrientation.Landscape);
converter.getPdfDocumentOptions().setTopMargin(20);
converter.getPdfSecurityOptions().setUserPassword("user");
byte[] pdf = converter.convertUrl("https://www.evopdf.com");
```

## A Sample in Each Language (Sample3.py)

```python
converter = HtmlToPdfConverter()
converter.pdf_document_options.pdf_page_size = PdfPageSize.A4
converter.pdf_document_options.pdf_page_orientation = PdfPageOrientation.Landscape
converter.pdf_document_options.top_margin = 20
converter.pdf_security_options.user_password = "user"
pdf = converter.convert_url("https://www.evopdf.com")
```

## A Sample in Each Language (Sample4.js)

```javascript
const converter = new HtmlToPdfConverter();
converter.pdfDocumentOptions.pdfPageSize = PdfPageSize.A4;
converter.pdfDocumentOptions.pdfPageOrientation = "Landscape";
converter.pdfDocumentOptions.topMargin = 20;
converter.pdfSecurityOptions.userPassword = "user";
const pdf = await converter.convertUrl("https://www.evopdf.com");
```

## A Sample in Each Language (Sample5.php)

```php
$converter = new HtmlToPdfConverter();
$converter->pdfDocumentOptions->pdfPageSize = PdfPageSize::a4();
$converter->pdfDocumentOptions->pdfPageOrientation = PdfPageOrientation::Landscape;
$converter->pdfDocumentOptions->topMargin = 20;
$converter->pdfSecurityOptions->userPassword = 'user';
$pdf = $converter->convertUrl('https://www.evopdf.com');
```

## A Sample in Each Language (Sample6.go)

```go
converter := evopdfnext.NewHtmlToPdfConverter()
converter.PdfDocumentOptions.PdfPageSize = evopdfnext.PdfPageSizeA4
converter.PdfDocumentOptions.PdfPageOrientation = evopdfnext.PdfPageOrientationLandscape
converter.PdfDocumentOptions.TopMargin = 20
converter.PdfSecurityOptions.UserPassword = "user"
pdf, err := converter.ConvertUrl("https://www.evopdf.com")
```
