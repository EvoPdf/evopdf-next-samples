# Getting Started with EvoPdf Next for .NET on Windows

EvoPdf Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-on-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Include EvoPdf.Next Namespace | 2 |
| `Sample2.cs` | Convert an HTML string to PDF | 8 |
| `Sample3.cs` | Convert a URL to PDF | 9 |
| `Sample4.cs` | Convert an HTML string to PDF in ASP.NET | 9 |
| `Sample5.cs` | Convert a URL to PDF in ASP.NET | 10 |

## Include EvoPdf.Next Namespace (Sample1.cs)

```csharp
// add this using statement at the top of your C# file
using EvoPdf.Next;
```

## Convert an HTML string to PDF (Sample2.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from EVO PDF !", null);

// write the memory buffer to a PDF file
System.IO.File.WriteAllBytes("HtmlToMemory.pdf", htmlToPdfBuffer);
```

## Convert a URL to PDF (Sample3.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.evopdf.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

// write the memory buffer to a PDF file
System.IO.File.WriteAllBytes("UrlToMemory.pdf", urlToPdfBuffer);
```

## Convert an HTML string to PDF in ASP.NET (Sample4.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from EVO PDF !", null);

FileResult fileResult = new FileContentResult(htmlToPdfBuffer, "application/pdf");
fileResult.FileDownloadName = "HtmlToPdf.pdf";
return fileResult;
```

## Convert a URL to PDF in ASP.NET (Sample5.cs)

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
