# EvoPdf Next for .NET Overview

EvoPdf Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/evopdf-next-user-guide.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | EvoPdf.Next Namespace | 2 |
| `Sample2.cs` | Sample C# Code to Convert an HTML String to PDF | 8 |
| `Sample3.cs` | Convert a URL to PDF | 9 |

## EvoPdf.Next Namespace (Sample1.cs)

```csharp
// add this using statement at the top of your C# file
using EvoPdf.Next;
```

## Sample C# Code to Convert an HTML String to PDF (Sample2.cs)

```csharp
// create the converter object in your code where you want to run conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from EVO PDF !", null);

// write the data from the memory buffer to a PDF file
System.IO.File.WriteAllBytes("HtmlToMemory.pdf", htmlToPdfBuffer);
```

## Convert a URL to PDF (Sample3.cs)

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.evopdf.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

// write the data from the memory buffer to a PDF file
System.IO.File.WriteAllBytes("UrlToMemory.pdf", urlToPdfBuffer);
```
