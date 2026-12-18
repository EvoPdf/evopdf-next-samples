// EvoPdf Next in Node.js: the main operations, one after another.
//
// Usage: node quickstart.mjs [address of the service]
// The files are written in the output folder.
import { mkdir, readFile } from "node:fs/promises";

import {
    EvoPdfNextClientError, EvoPdfNextSourcePdfError, HtmlToImageConverter,
    HtmlToMarkdownConverter, HtmlToPdfConverter, MarkdownToPdfConverter, PdfDocument,
    PdfEditor, PdfFontManager, PdfMerge, PdfOptimizer, PdfPageSize, PdfRedactor, PdfSplit,
    PdfStandardConverter, PdfTagger, PdfToImageConverter, PdfToMarkdownConverter,
    PdfToTextConverter, ServiceConnection, WordToPdfConverter,
} from "@evopdf/next-client";

// the address of your EvoPdf Next Self-hosted Service
const address = process.argv[2] ?? "http://127.0.0.1:8440";

// once, when the application starts; the API key only when the service has one
ServiceConnection.setDefault(new ServiceConnection({
    endpoint: address,
    apiKey: process.env.EVOPDF_API_KEY,
}));

await mkdir("output", { recursive: true });

// HTML to PDF
const converter = new HtmlToPdfConverter();
const options = converter.pdfDocumentOptions;
options.pdfPageSize = PdfPageSize.A4;
options.pdfPageOrientation = "Landscape";
options.pdfHtmlFooter.html = "Page {page_number} of {total_pages}";

// a web page, by URL
await converter.convertUrlToFile("https://www.evopdf.com", "output/page.pdf");

// an HTML string, with the base URL of its images and CSS
const pdf = await converter.convertHtml("<h1>Hello World</h1>", "https://www.evopdf.com");
console.log("HTML to PDF: output/page.pdf; size of the PDF of the HTML string:", pdf.length);

// a PDF protected with a password
const protectedConverter = new HtmlToPdfConverter();
protectedConverter.pdfDocumentOptions.topMargin = 20;
protectedConverter.pdfSecurityOptions.userPassword = "user";
await protectedConverter.convertHtmlToFile("<h1>Confidential</h1>", undefined, "output/protected.pdf");
console.log("Protected PDF: output/protected.pdf");

// Word and Markdown to PDF
// a Word document; ExcelToPdfConverter is used the same way
await new WordToPdfConverter().convertToPdfFile("../data/contract.docx", "output/contract.pdf");

// a Markdown string
const notes = await new MarkdownToPdfConverter().convertStringToPdf("# Notes\n\nCreated from **Markdown**.");
console.log("Word to PDF: output/contract.pdf; size of the PDF of the Markdown string:", notes.length);

// HTML to Markdown
const pageMarkdown = await new HtmlToMarkdownConverter().convertUrl("https://www.evopdf.com");
console.log("HTML to Markdown, characters:", pageMarkdown.length);

// HTML to image
await new HtmlToImageConverter().convertUrlToFile("https://www.evopdf.com", "Png", "output/page.png");
console.log("HTML to image: output/page.png");

// create a PDF document
const document = new PdfDocument();
const font = PdfFontManager.createStandardFont("Helvetica", 14);
document.addText({ text: "Created from Node.js", font });
await document.saveToFile("output/created.pdf");
console.log("Created PDF: output/created.pdf");

// edit a PDF document
const editor = new PdfEditor("output/page.pdf");
const pages = await editor.getPageCount();
editor.addText(1, { text: "Reviewed", font });
await editor.saveToFile("output/page-reviewed.pdf");
console.log("Edited PDF: output/page-reviewed.pdf");

// merge PDF documents
const merge = new PdfMerge();
await merge.addPdf("output/page.pdf");
await merge.addPdf("output/contract.pdf");
await merge.saveToFile("output/merged.pdf");
console.log("Merged PDF: output/merged.pdf");

// split a PDF document
const merged = await readFile("output/merged.pdf");
const parts = await new PdfSplit(merged).splitByPageCount(2);
console.log("Split PDF, documents:", parts.length);

// PDF to text and to Markdown
const text = await new PdfToTextConverter().convertToText(merged);
const markdown = await new PdfToMarkdownConverter().convertToMarkdown(merged);
console.log("PDF to text and to Markdown, characters:", text.length, markdown.length);

// the pages of a PDF to images
// one image file for each page, named with the prefix and the page number; the folder must exist
await mkdir("output/images", { recursive: true });
await new PdfToImageConverter().convertToImageFiles(pdf, "output/images", "page");
console.log("PDF to images: output/images");

// redact text in a PDF
const redactor = new PdfRedactor(pdf);
const found = await redactor.redactText("Hello World");
await redactor.saveToFile("output/redacted.pdf");
console.log("Redacted PDF: output/redacted.pdf");

// tag a PDF for accessibility
const tagger = new PdfTagger("output/created.pdf");
tagger.language = "en-US";
await tagger.autoTag();
await tagger.saveToFile("output/created-tagged.pdf");
console.log("Tagged PDF: output/created-tagged.pdf");

// reduce the size of a PDF
const optimizer = new PdfOptimizer();
await optimizer.optimizeToFile("output/merged.pdf", "output/merged-small.pdf");
const saved = (optimizer.result?.originalSize ?? 0) - (optimizer.result?.optimizedSize ?? 0);
console.log("Smaller PDF: output/merged-small.pdf; bytes saved:", saved);

// convert a PDF to PDF/A
const archiver = new PdfStandardConverter({ pdfStandard: "PdfA2b" });
await archiver.convertToFile("output/created.pdf", "output/created-archive.pdf");
const issues = archiver.result?.remainingIssues ?? [];
console.log("PDF/A: output/created-archive.pdf; issues left:", issues.length);

// every call to the service returns a promise; two conversions at the same time
const [firstPdf, secondPdf] = await Promise.all([
    new HtmlToPdfConverter().convertHtml("<h1>First</h1>"),
    new HtmlToPdfConverter().convertHtml("<h1>Second</h1>"),
]);
console.log("Conversions at the same time, sizes:", firstPdf.length, secondPdf.length);

// errors
// a file that is not a PDF
const uploaded = Buffer.from("this is not a PDF");
try {
    await new PdfToTextConverter().convertToText(uploaded);
} catch (error) {
    if (error instanceof EvoPdfNextSourcePdfError) {
        console.log("The document is not a PDF or it cannot be opened");
    } else if (error instanceof EvoPdfNextClientError) {
        console.error(error.code, error.httpStatus, error.detail, error.requestId);
    } else {
        throw error;
    }
}
