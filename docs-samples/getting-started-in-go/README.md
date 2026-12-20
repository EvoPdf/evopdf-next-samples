# Getting Started with EvoPdf Next in Go

This topic shows how to use EvoPdf Next in a Go application: how to add the library, how to connect it to your EvoPdf Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-go.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Add the Module | 1 |
| `Sample2.go` | Add the Module | 1 |
| `Sample3.go` | Set the Address of the Service | 2 |
| `Sample4.go` | Convert HTML to PDF | 11 |
| `Sample5.go` | Convert a Page That Lives on Your Computer | 3 |
| `Sample6.go` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample7.go` | Convert HTML to Markdown | 2 |
| `Sample8.go` | Create a PDF Document | 8 |
| `Sample9.go` | Merge PDF Documents | 4 |
| `Sample10.go` | Reduce the Size of PDF Documents and Convert Them to PDF/A | 10 |
| `Sample11.go` | Extract Text and Markdown from a PDF | 3 |
| `Sample12.go` | Tag a PDF for Accessibility | 5 |
| `Sample13.go` | Cancellation and Deadlines | 5 |
| `Sample14.go` | Handle the Errors | 9 |

## Add the Module (Sample1.sh)

```bash
go get github.com/evopdf/evopdf-next-client-go/v15
```

## Add the Module (Sample2.go)

```go
import "github.com/evopdf/evopdf-next-client-go/v15/evopdfnext"
```

## Set the Address of the Service (Sample3.go)

```go
evopdfnext.SetDefaultConnection(
    evopdfnext.NewServiceConnection("http://127.0.0.1:8440", ""))
```

## Convert HTML to PDF (Sample4.go)

```go
converter := evopdfnext.NewHtmlToPdfConverter()
options := converter.PdfDocumentOptions
options.PdfPageSize = evopdfnext.PdfPageSizeA4
options.PdfHtmlFooter.Html = "Page {page_number} of {total_pages}"

// a web page, by URL
err := converter.ConvertUrlToFile("https://www.evopdf.com", "page.pdf")

// an HTML string, with the base URL of its images and CSS
pdf, err := converter.ConvertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com")
```

## Convert a Page That Lives on Your Computer (Sample5.go)

```go
converter := evopdfnext.NewHtmlToPdfConverter()
converter.SendLocalResources = true
err := converter.ConvertUrlToFile("/home/user/site/index.html", "site.pdf")
```

## Convert Word, Excel, RTF and Markdown to PDF (Sample6.go)

```go
converter := evopdfnext.NewWordToPdfConverter()
err := converter.ConvertFileToPdfFile("contract.docx", "contract.pdf")
```

## Convert HTML to Markdown (Sample7.go)

```go
converter := evopdfnext.NewHtmlToMarkdownConverter()
markdown, err := converter.ConvertUrl("https://www.evopdf.com")
```

## Create a PDF Document (Sample8.go)

```go
document := evopdfnext.NewPdfDocument(
    evopdfnext.NewPdfDocumentCreateSettings())
font := evopdfnext.PdfFontManager.CreateStandardFont(
    evopdfnext.PdfStandardFontHelvetica, 14,
    evopdfnext.PdfFontStyleNormal, evopdfnext.PdfColorBlack)
document.AddText(
    evopdfnext.NewPdfTextElementWithFont("Created from Go", font))
err := document.SaveToFile("created.pdf")
```

## Merge PDF Documents (Sample9.go)

```go
merge := evopdfnext.NewPdfMerge()
merge.AddPdfFromFile("page.pdf", "")
merge.AddPdfFromFile("contract.pdf", "")
err := merge.SaveToFile("merged.pdf")
```

## Reduce the Size of PDF Documents and Convert Them to PDF/A (Sample10.go)

```go
optimizer := evopdfnext.NewPdfOptimizer()
err := optimizer.OptimizeFileToFile("report.pdf", "report-small.pdf", "")
saved := optimizer.Result().OriginalSize - optimizer.Result().OptimizedSize

converter := evopdfnext.NewPdfStandardConverter()
converter.PdfStandard = evopdfnext.PdfStandardPdfA3b
err = converter.ConvertFileToFile("invoice.pdf", "invoice-archive.pdf", "")
for _, issue := range converter.Result().RemainingIssues {
    fmt.Println(issue)
}
```

## Extract Text and Markdown from a PDF (Sample11.go)

```go
pdf, err := os.ReadFile("merged.pdf")
text, err := evopdfnext.NewPdfToTextConverter().ConvertToText(pdf)
markdown, err := evopdfnext.NewPdfToMarkdownConverter().ConvertToMarkdown(pdf)
```

## Tag a PDF for Accessibility (Sample12.go)

```go
tagger, err := evopdfnext.NewPdfTaggerFromFile("report.pdf", "")
defer tagger.Dispose()
tagger.Language = "en-US"
err = tagger.AutoTag()
err = tagger.SaveToFile("report-tagged.pdf")
```

## Cancellation and Deadlines (Sample13.go)

```go
ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
defer cancel()

converter := evopdfnext.NewHtmlToPdfConverter()
pdf, err := converter.ConvertHtmlContext(ctx, "<h1>Hello World</h1>", "")
```

## Handle the Errors (Sample14.go)

```go
text, err := evopdfnext.NewPdfToTextConverter().ConvertToText(pdf)
var serviceError *evopdfnext.ServiceError
switch {
case errors.Is(err, evopdfnext.ErrSourcePdf):
    // the document is not a PDF or it cannot be opened
case errors.As(err, &serviceError):
    fmt.Println(serviceError.Code, serviceError.HTTPStatus,
        serviceError.Detail, serviceError.RequestID)
}
```
