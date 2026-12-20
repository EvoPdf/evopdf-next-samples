# Convert PDF to Markdown

The PDF to Markdown Converter component writes the content of PDF documents as Markdown text. The headings, lists, tables, code and links are found from the text of the pages and from the lines drawn on them, so the PDF document does not have to be tagged.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-pdf-to-markdown.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a PDF to Markdown Converter Instance | 2 |
| `Sample2.cs` | Set the Markdown Options | 8 |
| `Sample3.cs` | Embed the Images in the Markdown Text | 1 |
| `Sample4.cs` | Save the Images as Files | 8 |
| `Sample5.cs` | Set User and Owner Passwords | 2 |
| `Sample6.cs` | Limit the Conversion to 10 Pages | 1 |
| `Sample7.cs` | Convert All Pages of a PDF from Memory to Markdown | 1 |
| `Sample8.cs` | Convert a Range of Pages of a PDF File to Markdown | 2 |
| `Sample9.cs` | Asynchronously Convert a PDF from Memory to Markdown | 3 |
| `Sample10.cs` | Convert PDF to Markdown in ASP.NET Core | 154 |

## Create a PDF to Markdown Converter Instance (Sample1.cs)

```csharp
// Create a new PDF to Markdown converter instance
PdfToMarkdownConverter pdfToMarkdownConverter = new PdfToMarkdownConverter();
```

## Set the Markdown Options (Sample2.cs)

```csharp
// Write the tables as plain text
pdfToMarkdownConverter.DetectTables = false;

// Write the text of the links without their addresses
pdfToMarkdownConverter.IncludeLinks = false;

// Keep the page headers and footers in the Markdown text
pdfToMarkdownConverter.RemoveHeadersAndFooters = false;
```

## Embed the Images in the Markdown Text (Sample3.cs)

```csharp
pdfToMarkdownConverter.ImageMode = PdfToMarkdownImageMode.Embed;
```

## Save the Images as Files (Sample4.cs)

```csharp
pdfToMarkdownConverter.ImageMode = PdfToMarkdownImageMode.File;

// The folder where the PNG files are saved
pdfToMarkdownConverter.ImagesFolder = "output/report_images";

// Optionally set the path used by the links of the Markdown text and the name of the files
pdfToMarkdownConverter.ImagesLinkPath = "report_images";
pdfToMarkdownConverter.ImageFileName = "figure";
```

## Set User and Owner Passwords (Sample5.cs)

```csharp
pdfToMarkdownConverter.UserPassword = "user-password";
pdfToMarkdownConverter.OwnerPassword = "owner-password";
```

## Limit the Conversion to 10 Pages (Sample6.cs)

```csharp
pdfToMarkdownConverter.MaxPageCount = 10;
```

## Convert All Pages of a PDF from Memory to Markdown (Sample7.cs)

```csharp
string markdown = pdfToMarkdownConverter.ConvertToMarkdown(pdfBytes);
```

## Convert a Range of Pages of a PDF File to Markdown (Sample8.cs)

```csharp
// Convert the pages 2 to 5
string markdown = pdfToMarkdownConverter.ConvertToMarkdown("document.pdf", 2, 5);
```

## Asynchronously Convert a PDF from Memory to Markdown (Sample9.cs)

```csharp
PdfToMarkdownConverter pdfToMarkdownConverter = new PdfToMarkdownConverter();

string markdown = await pdfToMarkdownConverter.ConvertToMarkdownAsync(pdfBytes, cancellationToken);
```

## Convert PDF to Markdown in ASP.NET Core (Sample10.cs)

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
using EvoPdf_Next_AspNetDemo.Models.PDF_to_Markdown;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.PDF_to_Markdown
{
    public class PDF_to_MarkdownController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public PDF_to_MarkdownController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToMarkdown(PDF_to_Markdown_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create the PDF to Markdown converter instance with default options
            PdfToMarkdownConverter pdfToMarkdownConverter = new PdfToMarkdownConverter();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                pdfToMarkdownConverter.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                pdfToMarkdownConverter.OwnerPassword = model.OwnerPassword;

            // Write the text arranged in rows and columns as Markdown tables
            pdfToMarkdownConverter.DetectTables = model.DetectTables;

            // Write the links of the PDF document as Markdown links
            pdfToMarkdownConverter.IncludeLinks = model.IncludeLinks;

            // Leave out the text repeated at the top and at the bottom of the pages
            pdfToMarkdownConverter.RemoveHeadersAndFooters = model.RemoveHeadersAndFooters;

            // Leave the images out or embed them in the Markdown text
            pdfToMarkdownConverter.ImageMode = model.ImageMode == "Embed" ? PdfToMarkdownImageMode.Embed : PdfToMarkdownImageMode.None;

            // PDF page number to start the conversion from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end the conversion at
            // If 0, the conversion continues to the end of the document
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + ".md";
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl) + ".md";
            }

            // Convert the specified PDF page range to Markdown
            string markdown = pdfToMarkdownConverter.ConvertToMarkdown(inputPdfBytes, startPageNumber, endPageNumber);

            // Encode the Markdown text as UTF-8 bytes
            byte[] outputMarkdownBytes = Encoding.UTF8.GetBytes(markdown);

            // Return the Markdown text as a downloadable file
            return File(outputMarkdownBytes, "text/markdown; charset=utf-8", outputFileName);
        }

        private PDF_to_Markdown_ViewModel SetViewModel()
        {
            var model = new PDF_to_Markdown_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PDF_to_Markdown".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PDF_Files/Personal_Data_Document.pdf";

            return model;
        }
    }
}
```
