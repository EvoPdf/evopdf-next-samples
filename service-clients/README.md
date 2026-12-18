# EvoPdf Next in Java, Python, Node.js, PHP, Go and the .NET client

EvoPdf Next is a .NET library that runs inside a .NET application. Applications written in Java, Python, Node.js, PHP and Go use the same engine through the [EvoPdf Next Self-hosted Service](https://www.evopdf.com/evopdf-next-service) and a library for their language. The libraries have the classes of the .NET library, with the same options and the same results.

The service is a program that you start yourself, as a Docker container or installed on Windows, Linux or macOS. The library connects only to the address you give it and your HTML, your documents and the PDF files stay on your machines.

Each folder here is one program in one language. It runs the main operations of EvoPdf Next one after another, each of them a few lines that you can copy into your application:

1. convert a web page and an HTML string to PDF, with the page size, the orientation and a footer with page numbers
2. create a PDF protected with a password
3. convert a Word document and a Markdown string to PDF
4. convert a web page to Markdown
5. convert a web page to an image
6. create a PDF document from text
7. add text to a page of an existing PDF document
8. merge PDF documents
9. split a PDF document
10. extract the text of a PDF document, as text and as Markdown
11. convert the pages of a PDF document to images
12. redact a text in a PDF document
13. tag a PDF document for accessibility
14. reduce the file size of a PDF document
15. convert a PDF document to PDF/A
16. run conversions asynchronously (in Go with a deadline, in PHP with the timeout of the request)
17. handle the error of a document that is not a PDF

## 1. Start the service

```bash
docker run -d --name evopdf -p 127.0.0.1:8440:8440 evopdf/evopdf-next-service:15.4.1
curl http://127.0.0.1:8440/version
```

Without a license key the service runs in evaluation mode: it is the full product and the documents carry a demo watermark. Add `-e EVOPDF_LICENSE_KEY=your-license-key` to run it licensed. Without Docker, [download the service](https://www.evopdf.com/download) for Windows, Linux or macOS and start it with `.\manage.ps1 run` or `./manage.sh run`.

## 2. Run the sample of your language

| Folder | Library | Requires | Run |
|---|---|---|---|
| [`java/`](java) | [`com.evopdf:evopdf-next-client`](https://central.sonatype.com/artifact/com.evopdf/evopdf-next-client) on Maven Central | Java 8 or later, Maven | `mvn` |
| [`python/`](python) | [`evopdf-next-client`](https://pypi.org/project/evopdf-next-client/) on PyPI | Python 3.8 or later | `pip install -r requirements.txt` then `python quickstart.py` |
| [`nodejs/`](nodejs) | [`@evopdf/next-client`](https://www.npmjs.com/package/@evopdf/next-client) on npm | Node.js 18 or later | `npm install` then `node quickstart.mjs` |
| [`php/`](php) | [`evopdf/next-client`](https://packagist.org/packages/evopdf/next-client) on Packagist | PHP 8.1 or later, Composer | `composer install` then `php quickstart.php` |
| [`go/`](go) | [`github.com/evopdf/evopdf-next-client-go/v15`](https://github.com/EvoPdf/evopdf-next-client-go), a Go module | Go 1.24 or later | `go run .` |
| [`dotnet-client/`](dotnet-client) | [`EvoPdf.Next.Client`](https://www.nuget.org/packages/EvoPdf.Next.Client) on NuGet | .NET 10 SDK | `dotnet run` |

Every program prints one line for each operation and writes its files to an `output` folder next to it. The Word document it converts is [`data/contract.docx`](data).

The samples connect to `http://127.0.0.1:8440`. For a service at another address pass the address as the argument: `python quickstart.py http://pdf-server:8440`, `node quickstart.mjs http://pdf-server:8440`, `php quickstart.php http://pdf-server:8440`, `go run . http://pdf-server:8440`, `dotnet run -- http://pdf-server:8440`, `mvn -Dexec.args=http://pdf-server:8440`. When the service was started with API keys, put your key in the `EVOPDF_API_KEY` environment variable before you run the sample.

## The .NET client

A .NET application on Windows, Linux or macOS references the EvoPdf Next library itself, as the [quickstarts](../quickstarts) of this repository do, and needs no service. The `EvoPdf.Next.Client` package has the same classes in the `EvoPdf.Next.Client` namespace and is for the .NET applications that run where the library is not available, such as a container based on Alpine Linux. See [EvoPdf Next Client for .NET](https://www.evopdf.com/help/evopdf-next-dotnet/html/evopdf-next-client-for-dotnet.htm).

## From the C# samples to your language

The classes and the options are the ones of the .NET library, so the C# samples of this repository and of the documentation are written in another language by applying a few naming rules:

| In C# | Java | Python | Node.js | PHP | Go |
|---|---|---|---|---|---|
| `HtmlToPdfConverter` | the same name | the same name | the same name | the same name | the same name, created with `NewHtmlToPdfConverter()` |
| `PdfPageSize` (property) | `getPdfPageSize()`, `setPdfPageSize(value)` | `pdf_page_size` | `pdfPageSize` | `pdfPageSize` | `PdfPageSize` |
| `ConvertUrl(url)` | `convertUrl(url)` | `convert_url(url)` | `await convertUrl(url)` | `convertUrl($url)` | `ConvertUrl(url)`, which also returns an error |
| `PdfPageOrientation.Landscape` | `PdfPageOrientation.Landscape` | `PdfPageOrientation.Landscape` | `"Landscape"` | `PdfPageOrientation::Landscape` | `PdfPageOrientationLandscape` |
| `PdfPageSize.A4` | `PdfPageSize.A4` | `PdfPageSize.A4` | `PdfPageSize.A4` | `PdfPageSize::a4()` | `PdfPageSizeA4` |

The same sample written in all the languages: [Use the Code Samples of the Documentation in Java, Python, Node.js, PHP and Go](../docs-samples/use-the-code-samples-in-other-languages).

## Documentation

- Getting started, with the samples of each topic in [`docs-samples/`](../docs-samples): [Java](https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-java.htm), [Python](https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-python.htm), [Node.js](https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-nodejs.htm), [PHP](https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-php.htm), [Go](https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-go.htm)
- The service: [Run the Service with Docker](https://www.evopdf.com/help/evopdf-next-dotnet/html/run-the-service-with-docker.htm), [Install the Service on Windows, Linux and macOS](https://www.evopdf.com/help/evopdf-next-dotnet/html/install-the-service.htm), [Service Settings](https://www.evopdf.com/help/evopdf-next-dotnet/html/service-settings.htm)
- API reference of the libraries: [Java](https://www.evopdf.com/help/evopdf-next-client-java/index.html), [Python](https://www.evopdf.com/help/evopdf-next-client-python/index.html), [Node.js](https://www.evopdf.com/help/evopdf-next-client-nodejs/index.html), [PHP](https://www.evopdf.com/help/evopdf-next-client-php/index.html), [Go](https://www.evopdf.com/help/evopdf-next-client-go/index.html), [.NET client](https://www.evopdf.com/help/evopdf-next-client-dotnet/index.html)
- Product pages: [Self-hosted Service](https://www.evopdf.com/evopdf-next-service), [Java](https://www.evopdf.com/evopdf-next-client-java), [Python](https://www.evopdf.com/evopdf-next-client-python), [Node.js](https://www.evopdf.com/evopdf-next-client-node), [PHP](https://www.evopdf.com/evopdf-next-client-php), [Go](https://www.evopdf.com/evopdf-next-client-go), [.NET client](https://www.evopdf.com/evopdf-next-client-dotnet)
