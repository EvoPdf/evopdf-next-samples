# EvoPdf Next Client for .NET

A .NET application on Windows, Linux or macOS references the EvoPdf Next library and the engine runs inside the application. The EvoPdf Next Client for .NET is a second package with the same API for the .NET applications that run where the library is not available, such as a container based on Alpine Linux, which is not based on glibc. The client sends each operation to an EvoPdf Next Self-hosted Service that you run in a Docker container or on another machine.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/evopdf-next-client-for-dotnet.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Use the Client | 1 |
| `Sample2.cs` | Use the Client | 16 |
| `Sample3.cs` | Convert a Page That Lives on Your Computer | 2 |

## Use the Client (Sample1.sh)

```bash
dotnet add package EvoPdf.Next.Client
```

## Use the Client (Sample2.cs)

```csharp
using EvoPdf.Next.Client;

ServiceConnection.Default =
    new ServiceConnection("http://127.0.0.1:8440");

var converter = new HtmlToPdfConverter();
converter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
converter.PdfDocumentOptions.PdfHtmlFooter.Html =
    "Page {page_number} of {total_pages}";

// a web page, by URL
converter.ConvertUrlToFile("https://www.evopdf.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.ConvertHtml(
    "<h1>Hello World</h1>", "https://www.evopdf.com");
```

## Convert a Page That Lives on Your Computer (Sample3.cs)

```csharp
var converter = new HtmlToPdfConverter { SendLocalResources = true };
converter.ConvertUrlToFile(@"C:\site\index.html", "Site.pdf");
```
