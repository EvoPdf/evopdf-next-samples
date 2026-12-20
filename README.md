<p align="center">
  <a href="https://www.evopdf.com/evopdf-next-dotnet"><img src="https://raw.githubusercontent.com/EvoPdf/evopdf-files/main/next/evopdf-next-pdf-library-logo.png" alt="EvoPdf Next" height="72"></a>
</p>

<h1 align="center">EvoPdf Next Samples</h1>

<p align="center">Runnable C# samples and the complete demo application for <b>EvoPdf Next</b>, the .NET PDF library: HTML, Word, Excel, RTF and Markdown to PDF, HTML, Office documents and PDF to Markdown, PDF to text, search, images, PDF creation and editing, PDF/UA and PDF/A, tagging PDF for accessibility. With quickstarts for the EvoPdf Next libraries for <b>Java, Python, Node.js, PHP and Go</b> and for the .NET client.</p>

<p align="center">
  <a href="https://www.nuget.org/packages/EvoPdf.Next"><img src="https://img.shields.io/nuget/v/EvoPdf.Next?label=EvoPdf.Next&logo=nuget" alt="NuGet"></a>
  <a href="https://github.com/EvoPdf/evopdf-next-samples/actions/workflows/build.yml"><img src="https://github.com/EvoPdf/evopdf-next-samples/actions/workflows/build.yml/badge.svg" alt="build"></a>
  <a href="https://www.evopdf.com/help/evopdf-next-dotnet/"><img src="https://img.shields.io/badge/docs-evopdf.com-1E6FB8" alt="Documentation"></a>
  <img src="https://img.shields.io/badge/Windows%20%7C%20Linux%20%7C%20macOS-x64%20%7C%20ARM64-555" alt="Platforms">
  <a href="https://deepwiki.com/EvoPdf/evopdf-next-samples"><img src="https://img.shields.io/badge/Ask-DeepWiki-blue" alt="Ask DeepWiki"></a>
</p>

---

## Five kinds of samples

| Folder | What it is | How to use it |
|---|---|---|
| [`quickstarts/`](quickstarts) | 39 minimal samples, one feature each, shared by one .NET 10 console project per platform | `dotnet run --project Quickstarts_<Platform>.csproj -- <SampleName>`: the fastest way to see a feature work |
| [`docs-samples/`](docs-samples) | The 786 code samples of 139 documentation topics, verbatim, each file in its own language (C#, Java, Python, JavaScript, PHP, Go, shell, PowerShell, Dockerfile, HTML, XML, YAML, JSON) and linked to its topic | Copy into your project; read the topic for the explanation |
| [`demo/`](demo) | The demo applications from the official download package: the ASP.NET Core demo that runs at [evopdf.com](https://www.evopdf.com/evopdf-next-aspnet-demo/) with the source of every demo page, plus the console demo; one source tree each, a project per platform | open the platform solution and run |
| [`classic-demo/`](classic-demo) | The Classic demo application on the Next engine: the ASP.NET Core demo of EvoPdf Classic (`EvoPdf` namespace) on the `EvoPdf.HtmlToPdf.<Platform>` packages, the Classic API rendered by the Chromium engine of EvoPdf Next; a project per platform | open the platform solution and run; see [`classic-demo/README.md`](classic-demo/README.md) |
| [`service-clients/`](service-clients) | One program in each of the other languages: Java, Python, Node.js, PHP and Go, plus the .NET client. Each one runs the main operations one after another: HTML, Word and Markdown to PDF, HTML to Markdown and to image, creating, editing, merging, splitting, redacting and tagging PDF documents, reducing their file size and converting them to PDF/A. They use EvoPdf Next through the EvoPdf Next Self-hosted Service, which you run on your own machines | start the service, then run the sample of your language; see [`service-clients/README.md`](service-clients/README.md) |

The C# samples use the current API (`EvoPdf.Next` namespace, version 15.4) and read the license key from the `EVOPDF_LICENSE_KEY` environment variable; without it they run in demo mode (watermarked output). The samples in the other languages take the license key from the service they connect to.

## Quickstarts

```bash
git clone https://github.com/EvoPdf/evopdf-next-samples
cd evopdf-next-samples/quickstarts
dotnet run --project Quickstarts_Windows.csproj -- HtmlToPdf.Basic https://www.evopdf.com   # or _Linux, _MacOS, _Windows.Arm64, ...
dotnet run --project Quickstarts_Windows.csproj                                             # lists the sample names
```
The samples (`quickstarts/Samples/<Name>.cs`) are shared by seven platform projects in the same folder (`Quickstarts_<Platform>.csproj`), one per NuGet package, each with its own `obj`/`bin`: the same layout as the demo applications. One project per platform keeps the build small: the package copies the native rendering runtimes into the output folder of every project that references it. Each sample file is self-contained; copy `Run` into your own project.

Every sample runs without arguments: the input documents (`Files/`: the Word, Excel, RTF, Markdown and PDF documents of the demo application, a report without tags, a Factur-X invoice with its HTML page, the signature fields page and the sample certificate of the demo) are copied next to the executable, and results are written to an `output` folder there. Pass your own file or URL as the argument to convert something else: `Quickstarts.exe WordToPdf C:\docs\report.docx`.

| Project | Shows |
|---|---|
| [`HtmlToPdf.Basic`](quickstarts/Samples/HtmlToPdf.Basic.cs) | Convert a URL and an HTML string to PDF |
| [`HtmlToPdf.PageSetup`](quickstarts/Samples/HtmlToPdf.PageSetup.cs) | The page layouts: A4 with the desktop layout of the page, a template at the page width, Save as PDF in Chrome, a receipt on one page, a page as wide as the browser window |
| [`HtmlToPdf.HeadersFooters`](quickstarts/Samples/HtmlToPdf.HeadersFooters.cs) | HTML header and footer with page numbers |
| [`HtmlToPdf.DynamicContent`](quickstarts/Samples/HtmlToPdf.DynamicContent.cs) | Wait for JavaScript content: conversion delay, waiting for an element and manual triggering |
| [`HtmlToPdf.RenderingModes`](quickstarts/Samples/HtmlToPdf.RenderingModes.cs) | The persistent renderer process: global settings, start before the first conversion, replacements and status |
| [`HtmlToPdf.Parallel`](quickstarts/Samples/HtmlToPdf.Parallel.cs) | Convert several URLs in parallel and merge them into one PDF |
| [`HtmlToPdf.Standards`](quickstarts/Samples/HtmlToPdf.Standards.cs) | PDF/UA and PDF/A output |
| [`HtmlToPdf.Security`](quickstarts/Samples/HtmlToPdf.Security.cs) | Passwords, permissions and document metadata |
| [`HtmlToPdf.DigitalSignature`](quickstarts/Samples/HtmlToPdf.DigitalSignature.cs) | PAdES digital signature with a visible appearance; B-B, or B-T with a timestamp server URL as second argument |
| [`HtmlToPdf.ElectronicInvoice`](quickstarts/Samples/HtmlToPdf.ElectronicInvoice.cs) | Factur-X / ZUGFeRD electronic invoice: the invoice page from HTML with the invoice XML embedded, PDF/A-3 and PDF/UA-1 |
| [`HtmlToImage`](quickstarts/Samples/HtmlToImage.cs) | HTML page to PNG screenshot |
| [`HtmlToMarkdown`](quickstarts/Samples/HtmlToMarkdown.cs) | Convert a web page and an HTML string to Markdown, with the main content selected by a CSS selector |
| [`WordToPdf`](quickstarts/Samples/WordToPdf.cs) | Word DOCX to PDF |
| [`ExcelToPdf`](quickstarts/Samples/ExcelToPdf.cs) | Excel XLSX to PDF |
| [`RtfToPdf`](quickstarts/Samples/RtfToPdf.cs) | RTF to PDF |
| [`MarkdownToPdf`](quickstarts/Samples/MarkdownToPdf.cs) | Markdown to PDF |
| [`WordToMarkdown`](quickstarts/Samples/WordToMarkdown.cs) | Word DOCX to Markdown, with the pictures saved as files |
| [`ExcelToMarkdown`](quickstarts/Samples/ExcelToMarkdown.cs) | Excel XLSX to Markdown: each worksheet as tables under a heading with its name |
| [`RtfToMarkdown`](quickstarts/Samples/RtfToMarkdown.cs) | RTF to Markdown |
| [`PdfProcessor.PdfToText`](quickstarts/Samples/PdfProcessor.PdfToText.cs) | Extract text from a PDF, original layout or reading order |
| [`PdfProcessor.PdfToMarkdown`](quickstarts/Samples/PdfProcessor.PdfToMarkdown.cs) | PDF to Markdown with headings, lists, tables and links found from the page content, the images saved as PNG files |
| [`PdfProcessor.FindText`](quickstarts/Samples/PdfProcessor.FindText.cs) | Search text in a PDF and print the position of every match |
| [`PdfProcessor.PdfToImage`](quickstarts/Samples/PdfProcessor.PdfToImage.cs) | Render PDF pages to PNG images |
| [`PdfProcessor.ExtractImages`](quickstarts/Samples/PdfProcessor.ExtractImages.cs) | Extract the images embedded in a PDF |
| [`PdfEditor.Stamp`](quickstarts/Samples/PdfEditor.Stamp.cs) | Stamp an existing PDF with an HTML template |
| [`PdfEditor.SignatureFields`](quickstarts/Samples/PdfEditor.SignatureFields.cs) | Signature fields where the HTML page marks each signer, then the first field signed |
| [`PdfDocument.MultipleHtml`](quickstarts/Samples/PdfDocument.MultipleHtml.cs) | Several HTML documents rendered one after the other in one PDF with `PdfDocument.AddHtml` |
| [`PdfEditor.EditPages`](quickstarts/Samples/PdfEditor.EditPages.cs) | Insert a cover page with HTML content, rotate a page and add a bookmark in an existing PDF |
| [`PdfEditor.FillForm`](quickstarts/Samples/PdfEditor.FillForm.cs) | Create a PDF form from code, then fill it in an existing document; `flatten` as argument makes the fields static |
| [`PdfMerge.PageRanges`](quickstarts/Samples/PdfMerge.PageRanges.cs) | Merge documents, a blank page and selected pages, with bookmarks for the parts |
| [`PdfSplit`](quickstarts/Samples/PdfSplit.cs) | Extract pages by page ranges and split a PDF into single page documents |
| [`PdfRedactor.Redact`](quickstarts/Samples/PdfRedactor.Redact.cs) | Permanently remove a name, email addresses, phone numbers and IBANs from a PDF |
| [`PdfTagger.AutoTag`](quickstarts/Samples/PdfTagger.AutoTag.cs) | Tag a PDF without tags for accessibility, save it as PDF/UA-1 and print what was tagged |
| [`TaggedPdfToMarkdown`](quickstarts/Samples/TaggedPdfToMarkdown.cs) | Tagged PDF to Markdown using the structure of the document; the sample report is tagged first |
| [`PdfOptimizer`](quickstarts/Samples/PdfOptimizer.cs) | Make a PDF smaller and print the size before and after |
| [`PdfStandardConverter`](quickstarts/Samples/PdfStandardConverter.cs) | Convert an existing PDF to PDF/A-2b and print the issues that remain |
| [`PdfEditor.ReadDetails`](quickstarts/Samples/PdfEditor.ReadDetails.cs) | List the signatures, the attached files and the annotations of a PDF |
| [`PdfRedactor.TextLines`](quickstarts/Samples/PdfRedactor.TextLines.cs) | Print the text lines of a page with their positions |
| [`PdfProcessor.Printers`](quickstarts/Samples/PdfProcessor.Printers.cs) | List the printers of the system and what the default printer can do, without printing |

## Java, Python, Node.js, PHP and Go

EvoPdf Next is a .NET library that runs inside a .NET application. Applications written in Java, Python, Node.js, PHP and Go use the same engine through the [EvoPdf Next Self-hosted Service](https://www.evopdf.com/evopdf-next-service), a program that you start on your own machines as a Docker container or installed on Windows, Linux or macOS, and a library for their language. The libraries have the classes of the .NET library, with the same options and the same results.

```bash
docker run -d --name evopdf -p 127.0.0.1:8440:8440 evopdf/evopdf-next-service:15.4.1
cd evopdf-next-samples/service-clients/python
pip install -r requirements.txt
python quickstart.py
```

| Language | Library | Requires | Quickstart | Getting started samples |
|---|---|---|---|---|
| Java | [`com.evopdf:evopdf-next-client`](https://central.sonatype.com/artifact/com.evopdf/evopdf-next-client) on Maven Central | Java 8 or later | [`service-clients/java`](service-clients/java) | [`getting-started-in-java`](docs-samples/getting-started-in-java) |
| Python | [`evopdf-next-client`](https://pypi.org/project/evopdf-next-client/) on PyPI | Python 3.8 or later | [`service-clients/python`](service-clients/python) | [`getting-started-in-python`](docs-samples/getting-started-in-python) |
| Node.js | [`@evopdf/next-client`](https://www.npmjs.com/package/@evopdf/next-client) on npm | Node.js 18 or later | [`service-clients/nodejs`](service-clients/nodejs) | [`getting-started-in-nodejs`](docs-samples/getting-started-in-nodejs) |
| PHP | [`evopdf/next-client`](https://packagist.org/packages/evopdf/next-client) on Packagist | PHP 8.1 or later | [`service-clients/php`](service-clients/php) | [`getting-started-in-php`](docs-samples/getting-started-in-php) |
| Go | [`github.com/evopdf/evopdf-next-client-go/v15`](https://github.com/EvoPdf/evopdf-next-client-go), a Go module | Go 1.24 or later | [`service-clients/go`](service-clients/go) | [`getting-started-in-go`](docs-samples/getting-started-in-go) |
| .NET client | [`EvoPdf.Next.Client`](https://www.nuget.org/packages/EvoPdf.Next.Client) on NuGet | .NET Standard 2.0 | [`service-clients/dotnet-client`](service-clients/dotnet-client) | [`evopdf-next-client-for-dotnet`](docs-samples/evopdf-next-client-for-dotnet) |

A .NET application on Windows, Linux or macOS references the EvoPdf Next library itself and needs no service. The .NET client has the same classes in the `EvoPdf.Next.Client` namespace and is for the .NET applications that run where the library is not available, such as a container based on Alpine Linux.

The C# samples of this repository are written in another language by applying a few naming rules: [`service-clients/README.md`](service-clients/README.md) has the rules and [`use-the-code-samples-in-other-languages`](docs-samples/use-the-code-samples-in-other-languages) has one sample written in all the languages. The samples of the service are in [`run-the-service-with-docker`](docs-samples/run-the-service-with-docker), [`install-the-service-on-windows`](docs-samples/install-the-service-on-windows), [`install-the-service-on-linux`](docs-samples/install-the-service-on-linux), [`install-the-service-on-macos`](docs-samples/install-the-service-on-macos) and [`service-settings`](docs-samples/service-settings).

## Running the demo applications

- **ASP.NET Core demo**: run it from Visual Studio (open the platform solution, set `EvoPdf_Next_AspNetDemo_<Platform>` as startup project, F5) or from the CLI in its project folder (`dotnet run --project EvoPdf_Next_AspNetDemo_<Platform>.csproj`), or publish it (`dotnet publish -c Release -o publish`) and run from the `publish` folder. Starting the executable from `bin` does not work: a build does not copy `wwwroot` there, so styles, images and the demo input files are not found. Details in [`demo/README.md`](demo/README.md).
- **Console demo**: runs straight from the build output; `EvoPdf_Next_ConsoleDemo_<Platform> /outFileName:output.pdf https://www.evopdf.com`. Run it without arguments to see all the options.
- **Quickstarts**: `Quickstarts.exe <SampleName> [input]` from the build output (`quickstarts/bin/<Platform>/...`), or `dotnet run --project Quickstarts_<Platform>.csproj -- <SampleName>`; the input documents ship with the build.

## Solutions, one per platform

| Solution | Package | Runs on |
|---|---|---|
| `EvoPdf.Next.Samples.Windows.sln` | `EvoPdf.Next.Windows` | Windows x64 |
| `EvoPdf.Next.Samples.Windows.Arm64.sln` | `EvoPdf.Next.Windows.Arm64` | Windows ARM64 |
| `EvoPdf.Next.Samples.Linux.sln` | `EvoPdf.Next.Linux` | Linux x64 |
| `EvoPdf.Next.Samples.Linux.Arm64.sln` | `EvoPdf.Next.Linux.Arm64` | Linux ARM64 |
| `EvoPdf.Next.Samples.MacOS.sln` | `EvoPdf.Next.MacOS` | macOS (Apple Silicon) |
| `EvoPdf.Next.Samples.MultiPlatform.sln` | `EvoPdf.Next` | Windows x64 + Linux x64 |
| `EvoPdf.Next.Samples.MultiPlatform.Arm64.sln` | `EvoPdf.Next.Windows.Arm64` + `EvoPdf.Next.Linux.Arm64` | Windows ARM64 + Linux ARM64 |

Each solution holds the quickstarts, the ASP.NET Core demo, the console demo and the Classic demo on the Next engine of its platform; the Classic demo references the `EvoPdf.HtmlToPdf.<Platform>` packages of the same platform. The CI builds all seven on Windows, Linux and macOS runners. On Linux install the [system packages](https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-on-linux.htm) first.

## Documentation samples

The `README.md` of a topic folder shows the code of every sample of the topic, under the name of its file and of its section.

| Documentation topic | Samples |
|---|---|
| [Access a HTML Page Using GET and POST HTTP Methods](docs-samples/access-html-pages-with-get-and-post) | 1 |
| [Add a Digital Signature to Generated PDF Document](docs-samples/digitally-sign-the-generated-pdf) | 2 |
| [Add Attachments to Generated PDF](docs-samples/add-attachments-to-generated-pdf) | 3 |
| [Add Bookmarks and Open Action to Generated PDF](docs-samples/add-bookmarks-and-open-action) | 3 |
| [Add Cookies to HTML Page Request](docs-samples/add-cookies-to-html-page-request) | 1 |
| [Add Excel Workbooks to PDF Documents](docs-samples/add-excel-workbooks-to-pdf-documents) | 2 |
| [Add File Attachments to Existing PDF](docs-samples/add-file-attachments-to-existing-pdf) | 3 |
| [Add Header and Footer to PDF from Multiple HTML](docs-samples/header-and-footer-on-pdf-from-multiple-html) | 3 |
| [Add HTML as Image to Existing PDF](docs-samples/add-html-as-image-to-existing-pdf) | 2 |
| [Add HTML in Header and Footer Using Browser Mode](docs-samples/html-header-and-footer-in-browser-mode) | 3 |
| [Add HTML in Header and Footer with Page Numbers](docs-samples/html-header-and-footer-with-page-numbers) | 5 |
| [Add HTML Stamp with Page Numbering to Existing PDF](docs-samples/add-html-stamp-to-existing-pdf) | 8 |
| [Add HTML Stamp with Page Numbering to Generated PDF](docs-samples/add-html-stamp-to-generated-pdf) | 4 |
| [Add HTML to Existing PDF](docs-samples/add-html-to-existing-pdf) | 4 |
| [Add HTTP Headers to HTML Page Request](docs-samples/add-http-headers-to-html-page-request) | 1 |
| [Add Images to Existing PDF](docs-samples/add-images-to-existing-pdf) | 1 |
| [Add Link Annotations to Existing PDF](docs-samples/add-link-annotations-to-existing-pdf) | 2 |
| [Add Markdown Content to PDF Documents](docs-samples/add-markdown-content-to-pdf-documents) | 3 |
| [Add Pages of Other PDF Documents to Existing PDF](docs-samples/add-pdf-pages-to-existing-pdf) | 2 |
| [Add Polylines, Polygons and Paths to Existing PDF](docs-samples/add-paths-and-polygons-to-existing-pdf) | 1 |
| [Add RTF Documents to PDF Documents](docs-samples/add-rtf-documents-to-pdf-documents) | 3 |
| [Add Shapes to Existing PDF](docs-samples/add-shapes-to-existing-pdf) | 1 |
| [Add Signature Fields from HTML Elements](docs-samples/add-signature-fields-from-html-elements) | 1 |
| [Add Text Annotations to Existing PDF](docs-samples/add-text-annotations-to-existing-pdf) | 2 |
| [Add Text to Existing PDF](docs-samples/add-text-to-existing-pdf) | 4 |
| [Add Word Documents to PDF Documents](docs-samples/add-word-documents-to-pdf-documents) | 3 |
| [Add, Insert, Move, Rotate and Remove PDF Pages](docs-samples/add-insert-move-rotate-and-remove-pdf-pages) | 5 |
| [Apply Redaction Annotations in PDF](docs-samples/apply-redaction-annotations-in-pdf) | 3 |
| [Auto Create Hierarchical Bookmarks](docs-samples/auto-create-hierarchical-bookmarks) | 3 |
| [Auto Create Table of Contents](docs-samples/auto-create-table-of-contents) | 10 |
| [Auto Tag PDF for Accessibility](docs-samples/auto-tag-pdf-for-accessibility) | 5 |
| [Avoid Page Breaks Inside HTML Elements Using CSS](docs-samples/avoid-page-break-inside-elements-uising-css) | 2 |
| [Build and Publish Demo Applications](docs-samples/build-and-publish-demo-applications) | 33 |
| [Convert a HTML Page to PDF in Same Session](docs-samples/convert-html-page-to-pdf-in-same-session) | 2 |
| [Convert Excel XLSX to Markdown](docs-samples/convert-excel-xlsx-to-markdown) | 9 |
| [Convert Excel XLSX to PDF](docs-samples/convert-excel-xlsx-to-pdf) | 26 |
| [Convert Existing PDF to PDF/A](docs-samples/convert-existing-pdf-to-pdfa) | 4 |
| [Convert HTML Pages with Authentication](docs-samples/convert-html-pages-with-authentication) | 2 |
| [Convert HTML through a Proxy Server](docs-samples/convert-html-through-proxy-server) | 1 |
| [Convert HTML to Markdown](docs-samples/convert-html-to-markdown) | 8 |
| [Convert HTML with SVG to PDF](docs-samples/convert-html-with-svg-to-pdf) | 1 |
| [Convert HTML with Web Fonts to PDF](docs-samples/convert-html-with-web-fonts-to-pdf) | 1 |
| [Convert Internal Links from HTML to PDF](docs-samples/convert-internal-links-from-html-to-pdf) | 1 |
| [Convert Markdown to PDF](docs-samples/convert-markdown-to-pdf) | 16 |
| [Convert Multiple HTML Pages to PDF in Parallel](docs-samples/convert-multiple-html-to-pdf-in-parallel) | 1 |
| [Convert Multiple HTML to a Single PDF](docs-samples/merge-multiple-html-to-pdf) | 1 |
| [Convert PDF Pages to Images](docs-samples/convert-pdf-pages-to-images) | 27 |
| [Convert PDF to Markdown](docs-samples/convert-pdf-to-markdown) | 10 |
| [Convert PDF to Text](docs-samples/convert-pdf-to-text) | 20 |
| [Convert RTF to Markdown](docs-samples/convert-rtf-to-markdown) | 7 |
| [Convert RTF to PDF](docs-samples/convert-rtf-to-pdf) | 26 |
| [Convert RTF to PDF with Document Headers and Footers](docs-samples/convert-rtf-to-pdf-with-document-headers-and-footers) | 3 |
| [Convert Tagged PDF to Markdown](docs-samples/convert-tagged-pdf-to-markdown) | 10 |
| [Convert the Current HTML Page to PDF](docs-samples/convert-current-html-page-to-pdf) | 1 |
| [Convert Word DOCX to Markdown](docs-samples/convert-word-docx-to-markdown) | 7 |
| [Convert Word DOCX to PDF](docs-samples/convert-word-docx-to-pdf) | 19 |
| [Convert Word to PDF with Document Fonts](docs-samples/convert-word-to-pdf-with-document-fonts) | 4 |
| [Convert Word to PDF with Document Headers and Footers](docs-samples/convert-word-to-pdf-with-document-headers-and-footers) | 3 |
| [Convert Word to PDF with Outline, Open Action and Attachments](docs-samples/convert-word-to-pdf-with-outline-open-action-and-attachments) | 5 |
| [Create Electronic Invoices from Word](docs-samples/create-electronic-invoices-from-word) | 1 |
| [Create Factur-X, ZUGFeRD and XRechnung Electronic Invoices](docs-samples/create-electronic-invoice-pdf) | 1 |
| [Create PDF Documents](docs-samples/create-pdf-documents) | 12 |
| [Create PDF Documents with File Attachments](docs-samples/create-pdf-documents-with-file-attachments) | 4 |
| [Create PDF Documents with Gradient Fills](docs-samples/create-pdf-documents-with-gradient-fills) | 3 |
| [Create PDF Documents with HTML as Image](docs-samples/create-pdf-documents-with-html-as-image) | 4 |
| [Create PDF Documents with HTML Content](docs-samples/create-pdf-documents-with-html-content) | 6 |
| [Create PDF Documents with Images](docs-samples/create-pdf-documents-with-images) | 5 |
| [Create PDF Documents with Link Annotations](docs-samples/create-pdf-documents-with-link-annotations) | 3 |
| [Create PDF Documents with Pages of Other PDF Documents](docs-samples/create-pdf-documents-with-pdf-pages) | 2 |
| [Create PDF Documents with Polylines, Polygons and Paths](docs-samples/create-pdf-documents-with-paths-and-polygons) | 2 |
| [Create PDF Documents with Shapes](docs-samples/create-pdf-documents-with-shapes) | 2 |
| [Create PDF Documents with Text](docs-samples/create-pdf-documents-with-text) | 12 |
| [Create PDF Documents with Text Annotations](docs-samples/create-pdf-documents-with-text-annotations) | 3 |
| [Create PDF Forms from Code](docs-samples/create-pdf-forms-from-code) | 3 |
| [Create PDF Forms from HTML Forms](docs-samples/create-pdf-forms-from-html-forms) | 2 |
| [Create PDF/UA and PDF/A Compliant Documents](docs-samples/create-pdfua-and-pdfa-documents) | 1 |
| [Create PDF/UA and PDF/A Documents](docs-samples/create-pdf-documents-with-standards) | 2 |
| [Digitally Sign Existing PDF](docs-samples/digitally-sign-existing-pdf) | 3 |
| [EvoPdf Next Client for .NET](docs-samples/evopdf-next-client-for-dotnet) | 3 |
| [EvoPdf Next for .NET Overview](docs-samples/evopdf-next-overview) | 3 |
| [EvoPdf Next for .NET Overview](docs-samples/evopdf-next-user-guide) | 3 |
| [Extract Images from PDF](docs-samples/extract-images-from-pdf) | 24 |
| [Fill, Flatten and Edit PDF Forms](docs-samples/fill-flatten-and-edit-pdf-forms) | 4 |
| [Get the Text Lines and Words of PDF with Their Positions](docs-samples/get-pdf-text-lines-and-words) | 3 |
| [Getting Started with EvoPdf Next for .NET on Linux](docs-samples/getting-started-on-linux) | 9 |
| [Getting Started with EvoPdf Next for .NET on macOS](docs-samples/getting-started-on-macos) | 5 |
| [Getting Started with EvoPdf Next for .NET on Windows](docs-samples/getting-started-on-windows) | 5 |
| [Getting Started with EvoPdf Next in Go](docs-samples/getting-started-in-go) | 14 |
| [Getting Started with EvoPdf Next in Java](docs-samples/getting-started-in-java) | 14 |
| [Getting Started with EvoPdf Next in Node.js](docs-samples/getting-started-in-nodejs) | 13 |
| [Getting Started with EvoPdf Next in PHP](docs-samples/getting-started-in-php) | 13 |
| [Getting Started with EvoPdf Next in Python](docs-samples/getting-started-in-python) | 13 |
| [HTML to Image Converter Overview](docs-samples/html-to-image-converter-overview) | 1 |
| [HTML To PDF Converter Options](docs-samples/html-to-pdf-converter-options) | 2 |
| [HTML to PDF Converter Overview](docs-samples/html-to-pdf-converter-overview) | 1 |
| [HTML to PDF Page Setup and Scaling](docs-samples/html-to-pdf-page-setup-and-scaling) | 15 |
| [HTML to PDF Rendering Modes and the Persistent Rendering Engine](docs-samples/html-to-pdf-rendering-modes) | 3 |
| [Insert Page Breaks in PDF Using CSS in HTML](docs-samples/insert-page-breaks-in-pdf-using-css) | 2 |
| [Install the EvoPdf Next Self-hosted Service on Linux](docs-samples/install-the-service-on-linux) | 7 |
| [Install the EvoPdf Next Self-hosted Service on macOS](docs-samples/install-the-service-on-macos) | 7 |
| [Install the EvoPdf Next Self-hosted Service on Windows](docs-samples/install-the-service-on-windows) | 8 |
| [Licensing for EvoPdf Next](docs-samples/licensing-for-evopdf-next) | 1 |
| [List, Extract and Remove Attached Files of Existing PDF](docs-samples/list-extract-and-remove-embedded-files) | 4 |
| [Merge PDF Documents](docs-samples/merge-pdf-documents) | 5 |
| [Migrate HTML to PDF Page Setup and Headers from EvoPdf Classic](docs-samples/migrate-html-to-pdf-from-classic) | 15 |
| [Print PDF Documents](docs-samples/print-pdf-documents) | 9 |
| [Publish EvoPdf Next ASP.NET Demo to Docker on Linux](docs-samples/publish-to-docker-on-linux) | 14 |
| [Publish EvoPdf Next ASP.NET Demo to Docker on Windows](docs-samples/publish-to-docker-on-windows) | 9 |
| [Read the Digital Signatures of Existing PDF](docs-samples/read-pdf-signature-details) | 2 |
| [Read, Update and Remove Annotations of Existing PDF](docs-samples/read-update-and-remove-pdf-annotations) | 4 |
| [Redact Areas and Pages of PDF](docs-samples/redact-areas-and-pages-in-pdf) | 3 |
| [Redact Text and Personal Data in PDF](docs-samples/redact-text-and-personal-data-in-pdf) | 5 |
| [Reduce the File Size of Existing PDF](docs-samples/reduce-pdf-file-size) | 4 |
| [Repeat HTML Table Header and Footer in PDF Pages](docs-samples/repeat-html-table-header-and-footer-in-pdf) | 2 |
| [Retrieve HTML Element Positions in PDF](docs-samples/retrieve-html-element-positions-in-pdf) | 2 |
| [Retrieve HTML to PDF Conversion Information](docs-samples/retrieve-html-to-pdf-conversion-information) | 2 |
| [Run the EvoPdf Next Self-hosted Service with Docker](docs-samples/run-the-service-with-docker) | 4 |
| [Search for Text in PDF](docs-samples/search-for-text-in-pdf) | 19 |
| [Select Conversion Triggering Mode](docs-samples/select-conversion-triggering-mode) | 6 |
| [Select HTML Elements to Convert to Image](docs-samples/select-html-elements-to-convert-to-image) | 1 |
| [Select HTML Elements to Convert to PDF](docs-samples/select-html-elements-to-convert-to-pdf) | 1 |
| [Select HTML Elements to Exclude from Image](docs-samples/select-html-elements-to-exclude-from-image) | 1 |
| [Select HTML Elements to Exclude from PDF](docs-samples/select-html-elements-to-exclude-from-pdf) | 1 |
| [Select Media Type for Screen or Print](docs-samples/select-media-type-for-screen-or-print) | 2 |
| [Set PDF Viewer Preferences for the Generated PDF Document](docs-samples/set-pdf-viewer-preferences) | 3 |
| [Set Permissions and Password of the Generated PDF Document](docs-samples/set-pdf-permissions-and-password) | 2 |
| [Set the Page Boxes of Existing PDF](docs-samples/set-pdf-page-boxes) | 2 |
| [Settings of the EvoPdf Next Self-hosted Service](docs-samples/service-settings) | 4 |
| [Split PDF Documents](docs-samples/split-pdf-documents) | 4 |
| [Use the Code Samples of the Documentation in Java, Python, Node.js, PHP and Go](docs-samples/use-the-code-samples-in-other-languages) | 6 |
| [Using EvoPdf Next for .NET in Amazon ECS on AWS Fargate](docs-samples/publish-to-amazon-ecs) | 9 |
| [Using EvoPdf Next for .NET in AWS Elastic Beanstalk on Linux](docs-samples/publish-to-aws-elastic-beanstalk-linux) | 4 |
| [Using EvoPdf Next for .NET in AWS Elastic Beanstalk on Windows](docs-samples/publish-to-aws-elastic-beanstalk-windows) | 2 |
| [Using EvoPdf Next for .NET in AWS Lambda](docs-samples/publish-to-aws-lambda) | 7 |
| [Using EvoPdf Next for .NET in Azure Container Apps](docs-samples/publish-to-azure-container-apps) | 7 |
| [Using EvoPdf Next for .NET in Azure Functions on Linux](docs-samples/publish-to-azure-function-linux) | 14 |
| [Using EvoPdf Next for .NET in Google Cloud Run](docs-samples/publish-to-google-cloud-run) | 7 |
| [Using EvoPdf Next for .NET in Kubernetes](docs-samples/publish-to-kubernetes) | 7 |
| [Using EvoPdf Next for .NET on  Azure App Service for Linux](docs-samples/publish-to-azure-app-service-linux) | 5 |

## DinkToPdf code on the EvoPdf Next engine

[`migration/dinktopdf`](migration/dinktopdf) has `DinkToPdfAdapter.cs`, one source file with the class names of DinkToPdf and Haukcode.WkHtmlToPdfDotNet over EvoPdf Next: an existing project keeps its code and no longer needs wkhtmltopdf. The folder has a console sample and the list of settings and differences.

## Related
- [EvoPdf Next documentation](https://www.evopdf.com/help/evopdf-next-dotnet/), [All components](https://www.evopdf.com/evopdf-next-dotnet), [NuGet packages](https://www.nuget.org/profiles/EvoPdf)
- [Download the full demo package](https://www.evopdf.com/download) (Windows, Linux and macOS variants, .NET 8 and .NET 10), [the Classic demo on the Next engine](https://www.evopdf.com/downloaded?prodCode=evoPdfClassicOnNext)
- [Classic to Next migration guide](https://www.evopdf.com/evopdf-classic-to-next-migration)
- [EvoPdf Next Self-hosted Service](https://www.evopdf.com/evopdf-next-service) and the libraries for [Java](https://www.evopdf.com/evopdf-next-client-java), [Python](https://www.evopdf.com/evopdf-next-client-python), [Node.js](https://www.evopdf.com/evopdf-next-client-node), [PHP](https://www.evopdf.com/evopdf-next-client-php) and [Go](https://www.evopdf.com/evopdf-next-client-go), the [.NET client](https://www.evopdf.com/evopdf-next-client-dotnet)
- [Pricing & licensing](https://www.evopdf.com/buy), [Support](https://www.evopdf.com/support)

## License
The samples are MIT licensed. EvoPdf Next, with its Self-hosted Service and its libraries for other languages, is commercial software with a free, time-unlimited evaluation. The demo applications contain public evaluation keys intended only to run the demos without watermarks.
