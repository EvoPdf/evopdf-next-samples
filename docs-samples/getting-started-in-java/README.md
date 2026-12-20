# Getting Started with EvoPdf Next in Java

This topic shows how to use EvoPdf Next in a Java application: how to add the library, how to connect it to your EvoPdf Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-java.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.xml` | Add the Library | 5 |
| `Sample2.gradle` | Add the Library | 1 |
| `Sample3.java` | Set the Address of the Service | 4 |
| `Sample4.java` | Convert HTML to PDF | 11 |
| `Sample5.java` | Convert a Page That Lives on Your Computer | 3 |
| `Sample6.java` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample7.java` | Convert HTML to Markdown | 2 |
| `Sample8.java` | Create a PDF Document | 6 |
| `Sample9.java` | Merge PDF Documents | 4 |
| `Sample10.java` | Reduce the Size of PDF Documents and Convert Them to PDF/A | 10 |
| `Sample11.java` | Extract Text and Markdown from a PDF | 3 |
| `Sample12.java` | Tag a PDF for Accessibility | 6 |
| `Sample13.java` | Asynchronous Methods | 4 |
| `Sample14.java` | Handle the Errors | 8 |

## Add the Library (Sample1.xml)

```xml
<dependency>
    <groupId>com.evopdf</groupId>
    <artifactId>evopdf-next-client</artifactId>
    <version>15.4.1</version>
</dependency>
```

## Add the Library (Sample2.gradle)

```groovy
implementation 'com.evopdf:evopdf-next-client:15.4.1'
```

## Set the Address of the Service (Sample3.java)

```java
import com.evopdf.next.client.*;

ServiceConnection.setDefault(
    new ServiceConnection("http://127.0.0.1:8440"));
```

## Convert HTML to PDF (Sample4.java)

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
PdfDocumentOptions options = converter.getPdfDocumentOptions();
options.setPdfPageSize(PdfPageSize.A4);
options.getPdfHtmlFooter().setHtml("Page {page_number} of {total_pages}");

// a web page, by URL
converter.convertUrlToFile("https://www.evopdf.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.convertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com");
```

## Convert a Page That Lives on Your Computer (Sample5.java)

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.setSendLocalResources(true);
converter.convertUrlToFile("/home/user/site/index.html", "site.pdf");
```

## Convert Word, Excel, RTF and Markdown to PDF (Sample6.java)

```java
WordToPdfConverter converter = new WordToPdfConverter();
converter.convertToPdfFile("contract.docx", "contract.pdf");
```

## Convert HTML to Markdown (Sample7.java)

```java
HtmlToMarkdownConverter converter = new HtmlToMarkdownConverter();
String markdown = converter.convertUrl("https://www.evopdf.com");
```

## Create a PDF Document (Sample8.java)

```java
try (PdfDocument document = new PdfDocument()) {
    PdfFont font = PdfFontManager.createStandardFont(
        PdfStandardFont.Helvetica, 14);
    document.addText(new PdfTextElement("Created from Java", font));
    document.saveToFile("created.pdf");
}
```

## Merge PDF Documents (Sample9.java)

```java
PdfMerge merge = new PdfMerge();
merge.addPdf("page.pdf");
merge.addPdf("contract.pdf");
merge.saveToFile("merged.pdf");
```

## Reduce the Size of PDF Documents and Convert Them to PDF/A (Sample10.java)

```java
PdfOptimizer optimizer = new PdfOptimizer();
optimizer.optimizeToFile("report.pdf", "report-small.pdf");
long saved = optimizer.getResult().getOriginalSize() - optimizer.getResult().getOptimizedSize();

PdfStandardConverter converter = new PdfStandardConverter();
converter.setPdfStandard(PdfStandard.PdfA3b);
converter.convertToFile("invoice.pdf", "invoice-archive.pdf");
for (String issue : converter.getResult().getRemainingIssues()) {
    System.out.println(issue);
}
```

## Extract Text and Markdown from a PDF (Sample11.java)

```java
byte[] pdf = Files.readAllBytes(Paths.get("merged.pdf"));
String text = new PdfToTextConverter().convertToText(pdf);
String markdown = new PdfToMarkdownConverter().convertToMarkdown(pdf);
```

## Tag a PDF for Accessibility (Sample12.java)

```java
byte[] pdf = Files.readAllBytes(Paths.get("report.pdf"));
try (PdfTagger tagger = new PdfTagger(pdf)) {
    tagger.setLanguage("en-US");
    tagger.autoTag();
    tagger.saveToFile("report-tagged.pdf");
}
```

## Asynchronous Methods (Sample13.java)

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
CompletableFuture<byte[]> future =
    converter.convertHtmlAsync("<h1>Hello World</h1>", null);
byte[] pdf = future.get();
```

## Handle the Errors (Sample14.java)

```java
try {
    String text = new PdfToTextConverter().convertToText(pdf);
} catch (EvoPdfNextSourcePdfException e) {
    // the document is not a PDF or it cannot be opened
} catch (EvoPdfNextClientException e) {
    System.err.println(e.getCode() + " " + e.getHttpStatus()
        + " " + e.getDetail() + " " + e.getRequestId());
}
```
