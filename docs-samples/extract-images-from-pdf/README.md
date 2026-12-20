# Extract Images from PDF

The PDF Images Extractor component of the library allows you to extract images from PDF documents in PNG format. This component is distributed as part of the EvoPdf.Next.PdfProcessor.Windows https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the EvoPdf.Next.PdfProcessor.Linux https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the EvoPdf.Next.Windows https://www.nuget.org/packages/EvoPdf.Next.Windows metapackage and the Linux x64 package is referenced by the EvoPdf.Next.Linux https://www.nuget.org/packages/EvoPdf.Next.Linux metapackage.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/extract-images-from-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a PDF Images Extractor Instance | 2 |
| `Sample2.cs` | Set User and Owner Passwords | 2 |
| `Sample3.cs` | Unlimited Extracted PDF Page Range | 1 |
| `Sample4.cs` | Limit the Extracted PDF Page Range to 10 Pages | 1 |
| `Sample5.cs` | Extract Images from All Pages in a PDF from Memory | 1 |
| `Sample6.cs` | Extract Images from a PDF from Memory Starting at a Given Page Number | 1 |
| `Sample7.cs` | Extract Images from a Range of Pages in a PDF from Memory | 1 |
| `Sample8.cs` | Extract Images from All Pages in a PDF from a Stream or File | 2 |
| `Sample9.cs` | Extract Images from Pages in a PDF from a Stream or File Starting at a Given Page Number | 2 |
| `Sample10.cs` | Extract Images from a Range of Pages in a PDF from a Stream or File | 2 |
| `Sample11.cs` | Extract Images from All Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample12.cs` | Extract Images from Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number | 3 |
| `Sample13.cs` | Extract Images from a Range of Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample14.cs` | Asynchronously Extract Images from All Pages in a PDF from Memory | 1 |
| `Sample15.cs` | Asynchronously Extract Images from a PDF from Memory Starting at a Given Page Number | 1 |
| `Sample16.cs` | Asynchronously Extract Images from a Range of Pages in a PDF from Memory | 1 |
| `Sample17.cs` | Asynchronously Extract Images from All Pages in a PDF from a Stream or File | 2 |
| `Sample18.cs` | Asynchronously Extract Images from Pages in a PDF from a Stream or File Starting at a Given Page Number | 2 |
| `Sample19.cs` | Asynchronously Extract Images from a Range of Pages in a PDF from a Stream or File | 2 |
| `Sample20.cs` | Asynchronously Extract Images from All Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample21.cs` | Asynchronously Extract Images from Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number | 3 |
| `Sample22.cs` | Asynchronously Extract Images from a Range of Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample23.cs` | Gets the Number of PDF Pages from Which Images Were Extracted | 1 |
| `Sample24.cs` | Extract Images from PDF Pages in ASP.NET Core | 206 |

## Create a PDF Images Extractor Instance (Sample1.cs)

```csharp
 // Create the PDF Images Extractor instance with default options
PdfImagesExtractor pdfImagesExtractor = new PdfImagesExtractor();
```

## Set User and Owner Passwords (Sample2.cs)

```csharp
pdfImagesExtractor.UserPassword = userPasswordString;
pdfImagesExtractor.OwnerPassword = ownerPasswordString;
```

## Unlimited Extracted PDF Page Range (Sample3.cs)

```csharp
pdfImagesExtractor.MaxPageCount = 0;
```

## Limit the Extracted PDF Page Range to 10 Pages (Sample4.cs)

```csharp
pdfImagesExtractor.MaxPageCount = 10;
```

## Extract Images from All Pages in a PDF from Memory (Sample5.cs)

```csharp
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfBytes);
```

## Extract Images from a PDF from Memory Starting at a Given Page Number (Sample6.cs)

```csharp
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfBytes, startPageNumber);
```

## Extract Images from a Range of Pages in a PDF from Memory (Sample7.cs)

```csharp
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfBytes, startPageNumber, endPageNumber);
```

## Extract Images from All Pages in a PDF from a Stream or File (Sample8.cs)

```csharp
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfStream);
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfFile);
```

## Extract Images from Pages in a PDF from a Stream or File Starting at a Given Page Number (Sample9.cs)

```csharp
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfStream, startPageNumber);
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfFile, startPageNumber);
```

## Extract Images from a Range of Pages in a PDF from a Stream or File (Sample10.cs)

```csharp
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfStream, startPageNumber, endPageNumber);
ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfFile, startPageNumber, endPageNumber);
```

## Extract Images from All Pages in a PDF from Memory, Stream or File to Image Files (Sample11.cs)

```csharp
pdfImagesExtractor.ExtractImagesToFile(inputPdfBytes, outputDirectory, imageFileName);
pdfImagesExtractor.ExtractImagesToFile(inputPdfStream, outputDirectory, imageFileName);
pdfImagesExtractor.ExtractImagesToFile(inputPdfFile, outputDirectory, imageFileName);
```

## Extract Images from Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number (Sample12.cs)

```csharp
pdfImagesExtractor.ExtractImagesToFile(inputPdfBytes, startPageNumber, outputDirectory, imageFileName);
pdfImagesExtractor.ExtractImagesToFile(inputPdfStream, startPageNumber, outputDirectory, imageFileName);
pdfImagesExtractor.ExtractImagesToFile(inputPdfFile, startPageNumber, outputDirectory, imageFileName);
```

## Extract Images from a Range of Pages in a PDF from Memory, Stream or File to Image Files (Sample13.cs)

```csharp
pdfImagesExtractor.ExtractImagesToFile(inputPdfBytes, startPageNumber, endPageNumber, outputDirectory, imageFileName);
pdfImagesExtractor.ExtractImagesToFile(inputPdfStream, startPageNumber, endPageNumber, outputDirectory, imageFileName);
pdfImagesExtractor.ExtractImagesToFile(inputPdfFile, startPageNumber, endPageNumber, outputDirectory, imageFileName);
```

## Asynchronously Extract Images from All Pages in a PDF from Memory (Sample14.cs)

```csharp
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfBytes);
```

## Asynchronously Extract Images from a PDF from Memory Starting at a Given Page Number (Sample15.cs)

```csharp
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfBytes, startPageNumber);
```

## Asynchronously Extract Images from a Range of Pages in a PDF from Memory (Sample16.cs)

```csharp
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfBytes, startPageNumber, endPageNumber);
```

## Asynchronously Extract Images from All Pages in a PDF from a Stream or File (Sample17.cs)

```csharp
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfStream);
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfFile);
```

## Asynchronously Extract Images from Pages in a PDF from a Stream or File Starting at a Given Page Number (Sample18.cs)

```csharp
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfStream, startPageNumber);
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfFile, startPageNumber);
```

## Asynchronously Extract Images from a Range of Pages in a PDF from a Stream or File (Sample19.cs)

```csharp
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfStream, startPageNumber, endPageNumber);
ExtractedImage[][] extractedImages = await pdfImagesExtractor.ExtractImagesAsync(inputPdfFile, startPageNumber, endPageNumber);
```

## Asynchronously Extract Images from All Pages in a PDF from Memory, Stream or File to Image Files (Sample20.cs)

```csharp
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfBytes, outputDirectory, imageFileName);
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfStream, outputDirectory, imageFileName);
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfFile, outputDirectory, imageFileName);
```

## Asynchronously Extract Images from Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number (Sample21.cs)

```csharp
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfBytes, startPageNumber, outputDirectory, imageFileName);
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfStream, startPageNumber, outputDirectory, imageFileName);
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfFile, startPageNumber, outputDirectory, imageFileName);
```

## Asynchronously Extract Images from a Range of Pages in a PDF from Memory, Stream or File to Image Files (Sample22.cs)

```csharp
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfBytes, startPageNumber, endPageNumber, outputDirectory, imageFileName);
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfStream, startPageNumber, endPageNumber, outputDirectory, imageFileName);
await pdfImagesExtractor.ExtractImagesToFileAsync(inputPdfFile, startPageNumber, endPageNumber, outputDirectory, imageFileName);
```

## Gets the Number of PDF Pages from Which Images Were Extracted (Sample23.cs)

```csharp
int numberOfPagesExtracted = pdfImagesExtractor.ExtractionInfo.PageCount;
```

## Extract Images from PDF Pages in ASP.NET Core (Sample24.cs)

```csharp
using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.PDF_Images_Extractor;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.PDF_Images_Extractor
{
    public class Extract_PDF_ImagesController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Extract_PDF_ImagesController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ExtractPdfImages(Extract_PDF_Images_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set license key received after purchase to use the extractor in licensed mode
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create the PDF Images Extractor instance with default options
            PdfImagesExtractor pdfImagesExtractor = new PdfImagesExtractor();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                pdfImagesExtractor.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                pdfImagesExtractor.OwnerPassword = model.OwnerPassword;

            // PDF page number to start extraction from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end extraction at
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName);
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl);
            }

            // Extract the images from the specified PDF page range, grouped by page
            ExtractedImage[][] extractedImages = pdfImagesExtractor.ExtractImages(inputPdfBytes, startPageNumber, endPageNumber);

            int nPdfPages = extractedImages.Length;
            if (nPdfPages == 1 && extractedImages[0].Length > 0 && model.ExtractLargest)
            {
                // If only one page was processed and only the largest image is requested, return that image directly
                // Return the largest image as a downloadable file
                outputFileName += "-largest.png";
                ExtractedImage largestImage = GetLargestImage(extractedImages[0]);
                return File(largestImage.ImageData, "image/png", outputFileName);
            }
            else
            {
                // Build an in-memory ZIP with all page images and return it
                using var zipMs = new MemoryStream();
                using (var zip = new System.IO.Compression.ZipArchive(zipMs, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
                {
                    for (int pageIdx = 0; pageIdx < extractedImages.Length; pageIdx++)
                    {
                        var pageImages = extractedImages[pageIdx];
                        if (model.ExtractLargest)
                        {
                            // Add only the largest image from the page to the ZIP
                            ExtractedImage largestImage = GetLargestImage(pageImages);
                            if (largestImage != null)
                            {
                                var entry = zip.CreateEntry($"page-{largestImage.PageNumber:000000}-largest.png", System.IO.Compression.CompressionLevel.Fastest);
                                // Write the image bytes into the ZIP entry
                                using var entryStream = entry.Open();
                                entryStream.Write(largestImage.ImageData, 0, largestImage.ImageData.Length);
                            }
                        }
                        else
                        {
                            // Add all images from the PDF page to the ZIP
                            for (int imgIdx = 0; imgIdx < pageImages.Length; imgIdx++)
                            {
                                ExtractedImage extractedImage = pageImages[imgIdx];
                                var entry = zip.CreateEntry($"page-{extractedImage.PageNumber:000000}-{imgIdx:000000}.png", System.IO.Compression.CompressionLevel.Fastest);

                                // Write the image bytes into the ZIP entry
                                using var entryStream = entry.Open();
                                entryStream.Write(extractedImage.ImageData, 0, extractedImage.ImageData.Length);
                            }
                        }
                    }
                }

                outputFileName += ".zip";

                // Copy ZIP memory stream to a byte array
                byte[] outputZipBytes = zipMs.ToArray();

                // Return the ZIP as a downloadable file
                return File(outputZipBytes, "application/zip", outputFileName);
            }
        }

        private ExtractedImage GetLargestImage(ExtractedImage[] extractedImages)
        {
            ExtractedImage largestImage = null;
            int largestSize = 0;
            foreach (var image in extractedImages)
            {
                if (image.ImageData.Length > largestSize)
                {
                    largestImage = image;
                    largestSize = image.ImageData.Length;
                }
            }
            return largestImage;
        }

        private Extract_PDF_Images_ViewModel SetViewModel()
        {
            var model = new Extract_PDF_Images_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Extract_PDF_Images".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PdfProcessor_Files/PDF_Document.pdf";

            return model;
        }
    }
}
```
