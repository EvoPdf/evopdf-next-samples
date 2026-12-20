# Convert PDF to Text

The PDF to Text Converter component allows you to extract the text from PDF documents. This component is distributed as part of the EvoPdf.Next.PdfProcessor.Windows https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the EvoPdf.Next.PdfProcessor.Linux https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the EvoPdf.Next.Windows https://www.nuget.org/packages/EvoPdf.Next.Windows metapackage and the Linux x64 package is referenced by the EvoPdf.Next.Linux https://www.nuget.org/packages/EvoPdf.Next.Linux metapackage.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-pdf-to-text.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a PDF to Text Converter Instance | 2 |
| `Sample2.cs` | Set Extracted Text Layout | 1 |
| `Sample3.cs` | Mark Page Breaks in Extracted Text | 1 |
| `Sample4.cs` | Set User and Owner Passwords | 2 |
| `Sample5.cs` | Unlimited Extracted PDF Page Range | 1 |
| `Sample6.cs` | Limit the Extracted PDF Page Range to 10 Pages | 1 |
| `Sample7.cs` | Convert All Pages in a PDF from Memory to a String | 1 |
| `Sample8.cs` | Convert Pages in a PDF from Memory to a String Starting at a Given Page Number | 1 |
| `Sample9.cs` | Convert a Range of Pages in a PDF from Memory to a String | 1 |
| `Sample10.cs` | Convert All Pages in a PDF from a Stream or File to a String | 2 |
| `Sample11.cs` | Convert Pages in a PDF from a Stream or File to a String Starting at a Given Page Number | 2 |
| `Sample12.cs` | Convert a Range of Pages in a PDF from a Stream or File to a String | 2 |
| `Sample13.cs` | Asynchronously Convert All Pages in a PDF from Memory to a String | 1 |
| `Sample14.cs` | Asynchronously Convert Pages in a PDF from Memory to a String Starting at a Given Page Number | 1 |
| `Sample15.cs` | Asynchronously Convert a Range of Pages in a PDF from Memory to a String | 1 |
| `Sample16.cs` | Asynchronously Convert All Pages in a PDF from a Stream or File to a String | 2 |
| `Sample17.cs` | Asynchronously Convert Pages in a PDF from a Stream or File to a String Starting at a Given Page Number | 2 |
| `Sample18.cs` | Asynchronously Convert a Range of Pages in a PDF from a Stream or File to a String | 2 |
| `Sample19.cs` | Gets the Number of PDF Pages Converted to Text | 1 |
| `Sample20.cs` | Convert PDF to Text in ASP.NET Core | 148 |

## Create a PDF to Text Converter Instance (Sample1.cs)

```csharp
// Create a new PDF to Text converter instance
PdfToTextConverter pdfToTextConverter = new PdfToTextConverter();
```

## Set Extracted Text Layout (Sample2.cs)

```csharp
pdfToTextConverter.TextLayout = PdfToTextLayout.Original;
```

## Mark Page Breaks in Extracted Text (Sample3.cs)

```csharp
pdfToTextConverter.MarkPageBreaks = true;
```

## Set User and Owner Passwords (Sample4.cs)

```csharp
pdfToTextConverter.UserPassword = userPasswordString;
pdfToTextConverter.OwnerPassword = ownerPasswordString;
```

## Unlimited Extracted PDF Page Range (Sample5.cs)

```csharp
pdfToTextConverter.MaxPageCount = 0;
```

## Limit the Extracted PDF Page Range to 10 Pages (Sample6.cs)

```csharp
pdfToTextConverter.MaxPageCount = 10;
```

## Convert All Pages in a PDF from Memory to a String (Sample7.cs)

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes);
```

## Convert Pages in a PDF from Memory to a String Starting at a Given Page Number (Sample8.cs)

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes, startPageNumber);
```

## Convert a Range of Pages in a PDF from Memory to a String (Sample9.cs)

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes, startPageNumber, endPageNumber);
```

## Convert All Pages in a PDF from a Stream or File to a String (Sample10.cs)

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfStream);
string extractedText = pdfToTextConverter.ConvertToText(inputPdfFile);
```

## Convert Pages in a PDF from a Stream or File to a String Starting at a Given Page Number (Sample11.cs)

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfStream, startPageNumber);
string extractedText = pdfToTextConverter.ConvertToText(inputPdfFile, startPageNumber);
```

## Convert a Range of Pages in a PDF from a Stream or File to a String (Sample12.cs)

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfStream, startPageNumber, endPageNumber);
string extractedText = pdfToTextConverter.ConvertToText(inputPdfFile, startPageNumber, endPageNumber);
```

## Asynchronously Convert All Pages in a PDF from Memory to a String (Sample13.cs)

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfBytes);
```

## Asynchronously Convert Pages in a PDF from Memory to a String Starting at a Given Page Number (Sample14.cs)

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfBytes, startPageNumber);
```

## Asynchronously Convert a Range of Pages in a PDF from Memory to a String (Sample15.cs)

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfBytes, startPageNumber, endPageNumber);
```

## Asynchronously Convert All Pages in a PDF from a Stream or File to a String (Sample16.cs)

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfStream);
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfFile);
```

## Asynchronously Convert Pages in a PDF from a Stream or File to a String Starting at a Given Page Number (Sample17.cs)

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfStream, startPageNumber);
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfFile, startPageNumber);
```

## Asynchronously Convert a Range of Pages in a PDF from a Stream or File to a String (Sample18.cs)

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfStream, startPageNumber, endPageNumber);
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfFile, startPageNumber, endPageNumber);
```

## Gets the Number of PDF Pages Converted to Text (Sample19.cs)

```csharp
int numberOfPagesConverted = pdfToTextConverter.ConversionInfo.PageCount;
```

## Convert PDF to Text in ASP.NET Core (Sample20.cs)

```csharp
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.PDF_to_Text;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.PDF_to_Text
{
    public class PDF_to_TextController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public PDF_to_TextController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToText(PDF_to_Text_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create the PDF to Text converter instance with default options
            PdfToTextConverter pdfToTextConverter = new PdfToTextConverter();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                pdfToTextConverter.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                pdfToTextConverter.OwnerPassword = model.OwnerPassword;

            // Configure the output text layout
            pdfToTextConverter.TextLayout = model.TextLayout == "Original" ? PdfToTextLayout.Original : PdfToTextLayout.Reading;

            // Mark PDF page breaks with the PdfToTextConverter.PAGE_BREAK_MARK special character
            pdfToTextConverter.MarkPageBreaks = model.MarkPageBreaks;

            // PDF page number to start text extraction from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end text extraction at
            // If 0, extraction continues to the end of the document
            int endPageNumber = 0;
            if (model.EndPageNumber.HasValue)
                endPageNumber = model.EndPageNumber.Value;

            byte[] inputPdfBytes = null;
            string outputFileName = null;

            // If an uploaded file exists, use it with priority
            if (model.PdfFile != null && model.PdfFile.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream();
                    await model.PdfFile.CopyToAsync(ms);
                    inputPdfBytes = ms.ToArray();
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to read the uploaded PDF file", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + ".txt";
            }
            else
            {
                // Otherwise, fall back to the URL
                string pdfUrl = model.PdfFileUrl?.Trim();
                if (string.IsNullOrWhiteSpace(pdfUrl))
                    throw new Exception("No PDF file provided: upload a file or specify a URL");

                try
                {
                    if (pdfUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        string localPath = new Uri(pdfUrl).LocalPath;
                        inputPdfBytes = await System.IO.File.ReadAllBytesAsync(localPath);
                    }
                    else
                    {
                        using var httpClient = new System.Net.Http.HttpClient();
                        inputPdfBytes = await httpClient.GetByteArrayAsync(pdfUrl);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Could not download the PDF file from URL", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl) + ".txt";
            }

            // Extract text from the specified PDF page range
            string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes, startPageNumber, endPageNumber);

            // Encode the extracted text as UTF-8 bytes
            byte[] outputTextBytes = Encoding.UTF8.GetBytes(extractedText);

            // Return the text as a downloadable file
            return File(outputTextBytes, "text/plain; charset=utf-8", outputFileName);
        }

        private PDF_to_Text_ViewModel SetViewModel()
        {
            var model = new PDF_to_Text_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PDF_to_Text".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PdfProcessor_Files/PDF_Document.pdf";

            return model;
        }
    }
}
```
