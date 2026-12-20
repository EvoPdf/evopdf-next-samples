# Getting Started with EvoPdf Next in Node.js

This topic shows how to use EvoPdf Next in a Node.js application: how to add the library, how to connect it to your EvoPdf Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-nodejs.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Install the Package | 1 |
| `Sample2.js` | Set the Address of the Service | 4 |
| `Sample3.js` | Convert HTML to PDF | 13 |
| `Sample4.js` | Convert a Page That Lives on Your Computer | 2 |
| `Sample5.js` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample6.js` | Convert HTML to Markdown | 2 |
| `Sample7.js` | Create a PDF Document | 4 |
| `Sample8.js` | Merge PDF Documents | 4 |
| `Sample9.js` | Reduce the Size of PDF Documents and Convert Them to PDF/A | 9 |
| `Sample10.js` | Extract Text and Markdown from a PDF | 3 |
| `Sample11.js` | Tag a PDF for Accessibility | 4 |
| `Sample12.js` | Asynchronous Methods | 2 |
| `Sample13.js` | Handle the Errors | 11 |

## Install the Package (Sample1.sh)

```bash
npm install @evopdf/next-client
```

## Set the Address of the Service (Sample2.js)

```javascript
import { ServiceConnection } from "@evopdf/next-client";

ServiceConnection.setDefault(
    new ServiceConnection("http://127.0.0.1:8440"));
```

## Convert HTML to PDF (Sample3.js)

```javascript
import { HtmlToPdfConverter, PdfPageSize } from "@evopdf/next-client";

const converter = new HtmlToPdfConverter();
converter.pdfDocumentOptions.pdfPageSize = PdfPageSize.A4;
converter.pdfDocumentOptions.pdfHtmlFooter.html =
    "Page {page_number} of {total_pages}";

// a web page, by URL
await converter.convertUrlToFile("https://www.evopdf.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
const pdf = await converter.convertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com");
```

## Convert a Page That Lives on Your Computer (Sample4.js)

```javascript
const converter = new HtmlToPdfConverter({ sendLocalResources: true });
await converter.convertUrlToFile("/home/user/site/index.html", "site.pdf");
```

## Convert Word, Excel, RTF and Markdown to PDF (Sample5.js)

```javascript
const converter = new WordToPdfConverter();
await converter.convertToPdfFile("contract.docx", "contract.pdf");
```

## Convert HTML to Markdown (Sample6.js)

```javascript
const converter = new HtmlToMarkdownConverter();
const markdown = await converter.convertUrl("https://www.evopdf.com");
```

## Create a PDF Document (Sample7.js)

```javascript
const document = new PdfDocument();
const font = PdfFontManager.createStandardFont("Helvetica", 14);
document.addText({ text: "Created from Node.js", font });
await document.saveToFile("created.pdf");
```

## Merge PDF Documents (Sample8.js)

```javascript
const merge = new PdfMerge();
await merge.addPdf("page.pdf");
await merge.addPdf("contract.pdf");
await merge.saveToFile("merged.pdf");
```

## Reduce the Size of PDF Documents and Convert Them to PDF/A (Sample9.js)

```javascript
const optimizer = new PdfOptimizer();
await optimizer.optimizeToFile("report.pdf", "report-small.pdf");
const saved = (optimizer.result?.originalSize ?? 0) - (optimizer.result?.optimizedSize ?? 0);

const converter = new PdfStandardConverter({ pdfStandard: "PdfA3b" });
await converter.convertToFile("invoice.pdf", "invoice-archive.pdf");
for (const issue of converter.result?.remainingIssues ?? []) {
    console.log(issue);
}
```

## Extract Text and Markdown from a PDF (Sample10.js)

```javascript
const pdf = await readFile("merged.pdf");
const text = await new PdfToTextConverter().convertToText(pdf);
const markdown = await new PdfToMarkdownConverter().convertToMarkdown(pdf);
```

## Tag a PDF for Accessibility (Sample11.js)

```javascript
const tagger = new PdfTagger("report.pdf");
tagger.language = "en-US";
await tagger.autoTag();
await tagger.saveToFile("report-tagged.pdf");
```

## Asynchronous Methods (Sample12.js)

```javascript
const converter = new HtmlToPdfConverter();
const pdf = await converter.convertHtml("<h1>Hello World</h1>");
```

## Handle the Errors (Sample13.js)

```javascript
try {
    const text = await new PdfToTextConverter().convertToText(pdf);
} catch (error) {
    if (error instanceof EvoPdfNextSourcePdfError) {
        // the document is not a PDF or it cannot be opened
    } else if (error instanceof EvoPdfNextClientError) {
        console.error(error.code, error.httpStatus, error.detail, error.requestId);
    } else {
        throw error;
    }
}
```
