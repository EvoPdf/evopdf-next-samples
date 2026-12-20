# Search for Text in PDF

The PDF to Text Converter component allows you to search for text in PDF documents and retrieve the text location and bounding rectangle information in PDF documents. This component is distributed as part of the EvoPdf.Next.PdfProcessor.Windows https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the EvoPdf.Next.PdfProcessor.Linux https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the EvoPdf.Next.Windows https://www.nuget.org/packages/EvoPdf.Next.Windows metapackage and the Linux x64 package is referenced by the EvoPdf.Next.Linux https://www.nuget.org/packages/EvoPdf.Next.Linux metapackage.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/search-for-text-in-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a PDF to Text Converter Instance | 2 |
| `Sample2.cs` | Set User and Owner Passwords | 2 |
| `Sample3.cs` | Unlimited Searched PDF Page Range | 1 |
| `Sample4.cs` | Limit the Searched PDF Page Range to 10 Pages | 1 |
| `Sample5.cs` | Find Text in All Pages in a PDF from Memory | 1 |
| `Sample6.cs` | Search Pages in a PDF from Memory Starting at a Given Page Number | 1 |
| `Sample7.cs` | Search a Range of Pages in a PDF from Memory | 1 |
| `Sample8.cs` | Search All Pages in a PDF from a Stream or File | 2 |
| `Sample9.cs` | Search Pages in a PDF from a Stream or File Starting at a Given Page Number | 2 |
| `Sample10.cs` | Search a Range of Pages in a PDF from a Stream or File | 2 |
| `Sample11.cs` | Asynchronously Find Text in All Pages in a PDF from Memory | 1 |
| `Sample12.cs` | Asynchronously Search Pages in a PDF from Memory Starting at a Given Page Number | 1 |
| `Sample13.cs` | Asynchronously Search a Range of Pages in a PDF from Memory | 1 |
| `Sample14.cs` | Asynchronously Search All Pages in a PDF from a Stream or File | 2 |
| `Sample15.cs` | Asynchronously Search Pages in a PDF from a Stream or File Starting at a Given Page Number | 2 |
| `Sample16.cs` | Asynchronously Search a Range of Pages in a PDF from a Stream or File | 2 |
| `Sample17.cs` | Gets the Number of PDF Pages Searched for Text | 1 |
| `Sample18.cs` | Find a Text with the PDF Redactor | 5 |
| `Sample19.cs` | Find Text in PDF in ASP.NET Core | 156 |

## Create a PDF to Text Converter Instance (Sample1.cs)

```csharp
// Create a new PDF to Text converter instance
PdfToTextConverter pdfToTextConverter = new PdfToTextConverter();
```

## Set User and Owner Passwords (Sample2.cs)

```csharp
pdfToTextConverter.UserPassword = userPasswordString;
pdfToTextConverter.OwnerPassword = ownerPasswordString;
```

## Unlimited Searched PDF Page Range (Sample3.cs)

```csharp
pdfToTextConverter.MaxPageCount = 0;
```

## Limit the Searched PDF Page Range to 10 Pages (Sample4.cs)

```csharp
pdfToTextConverter.MaxPageCount = 10;
```

## Find Text in All Pages in a PDF from Memory (Sample5.cs)

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, textToFindString, caseSensitive, wholeWord);
```

## Search Pages in a PDF from Memory Starting at a Given Page Number (Sample6.cs)

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Search a Range of Pages in a PDF from Memory (Sample7.cs)

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Search All Pages in a PDF from a Stream or File (Sample8.cs)

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfStream, textToFindString, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfFile, textToFindString, caseSensitive, wholeWord);
```

## Search Pages in a PDF from a Stream or File Starting at a Given Page Number (Sample9.cs)

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfStream, textToFindString, startPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfFile, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Search a Range of Pages in a PDF from a Stream or File (Sample10.cs)

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfStream, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfFile, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Asynchronously Find Text in All Pages in a PDF from Memory (Sample11.cs)

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfBytes, textToFindString, caseSensitive, wholeWord);
```

## Asynchronously Search Pages in a PDF from Memory Starting at a Given Page Number (Sample12.cs)

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfBytes, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Asynchronously Search a Range of Pages in a PDF from Memory (Sample13.cs)

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfBytes, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Asynchronously Search All Pages in a PDF from a Stream or File (Sample14.cs)

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfStream, textToFindString, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfFile, textToFindString, caseSensitive, wholeWord);
```

## Asynchronously Search Pages in a PDF from a Stream or File Starting at a Given Page Number (Sample15.cs)

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfStream, textToFindString, startPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfFile, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Asynchronously Search a Range of Pages in a PDF from a Stream or File (Sample16.cs)

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfStream, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfFile, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Gets the Number of PDF Pages Searched for Text (Sample17.cs)

```csharp
int numberOfPagesSearched = pdfToTextConverter.ConversionInfo.PageCount;
```

## Find a Text with the PDF Redactor (Sample18.cs)

```csharp
using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

List<PdfTextMatch> matches = await pdfRedactor.FindTextAsync("invoice", false, true, cancellationToken);
foreach (PdfTextMatch match in matches)
    Console.WriteLine("Page {0}: {1}", match.PageNumber, match.Text);
```

## Find Text in PDF in ASP.NET Core (Sample19.cs)

```csharp
using System;
using System.IO;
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
    public class Find_PDF_TextController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Find_PDF_TextController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> FindPdfText(Find_PDF_Text_ViewModel model)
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

            // PDF page number to start text search from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end text search at
            // If 0, search continues to the end of the document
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + "_Highlighted.pdf";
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl) + "_Highlighted.pdf";
            }

            // Search text in PDF
            FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, model.TextToFind,
                        startPageNumber, endPageNumber, model.CaseSensitive, model.WholeWord);

            // Open the PDF in editor
            string password = string.IsNullOrEmpty(model.OwnerPassword)? model.UserPassword : model.OwnerPassword;
            using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, password);

            // Highlight the found text in PDF
            foreach (FindTextLocation findTextLocation in findTextLocations)
            {
                PdfRectangleElement highlightRectangle = new PdfRectangleElement(findTextLocation.X, findTextLocation.Y,
                    findTextLocation.Width, findTextLocation.Height);
                highlightRectangle.BorderColor = PdfColor.Yellow;

                pdfEditor.AddRectangle(findTextLocation.PageNumber, highlightRectangle);
            }

            // Save the highlighted PDF in a memory buffer
            byte[] outPdfBuffer = pdfEditor.Save();

            // Return the highlighted PDF as a downloadable file
            return File(outPdfBuffer, "application/pdf", outputFileName);
        }

        private Find_PDF_Text_ViewModel SetViewModel()
        {
            var model = new Find_PDF_Text_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Find_PDF_Text".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PdfProcessor_Files/PDF_Document.pdf";

            return model;
        }
    }
}
```
