# Getting Started with EvoPdf Next for .NET on Linux

EvoPdf Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-on-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Include EvoPdf.Next Namespace | 2 |
| `Sample2.sh` | Install Dependency Packages | 1 |
| `Sample3.sh` | Install Dependency Packages | 1 |
| `Sample4.sh` | Set Execution Permissions for HTML to PDF Converter | 1 |
| `Sample5.sh` | Set Execution Permissions for PDF Processor | 1 |
| `Sample6.cs` | Convert an HTML string to PDF | 8 |
| `Sample7.cs` | Convert a URL to PDF | 9 |
| `Sample8.cs` | Convert an HTML string to PDF in ASP.NET | 9 |
| `Sample9.cs` | Convert a URL to PDF in ASP.NET | 10 |

## Include EvoPdf.Next Namespace (Sample1.cs)

```csharp
// add this using statement at the top of your C# file
using EvoPdf.Next;
```

## Install Dependency Packages (Sample2.sh)

```bash
sudo apt update && sudo apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0
```

## Install Dependency Packages (Sample3.sh)

```bash
sudo dnf install -y nss at-spi2-atk cairo pango
```

## Set Execution Permissions for HTML to PDF Converter (Sample4.sh)

```bash
chmod +x evopdf_runtimes/linux-x64/native/evopdf_loadhtml
```

## Set Execution Permissions for PDF Processor (Sample5.sh)

```bash
chmod +x evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor
```

## Convert an HTML string to PDF (Sample6.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from EVO PDF !", null);

// write the memory buffer to a PDF file
System.IO.File.WriteAllBytes("HtmlToMemory.pdf", htmlToPdfBuffer);
```

## Convert a URL to PDF (Sample7.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.evopdf.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

// write the memory buffer to a PDF file
System.IO.File.WriteAllBytes("UrlToMemory.pdf", urlToPdfBuffer);
```

## Convert an HTML string to PDF in ASP.NET (Sample8.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from EVO PDF !", null);

FileResult fileResult = new FileContentResult(htmlToPdfBuffer, "application/pdf");
fileResult.FileDownloadName = "HtmlToPdf.pdf";
return fileResult;
```

## Convert a URL to PDF in ASP.NET (Sample9.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.evopdf.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

FileResult fileResult = new FileContentResult(urlToPdfBuffer, "application/pdf");
fileResult.FileDownloadName = "UrlToPdf.pdf";
return fileResult;
```
