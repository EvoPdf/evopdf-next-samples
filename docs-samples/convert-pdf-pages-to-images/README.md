# Convert PDF Pages to Images

The PDF to Image Converter component allows you to convert PDF pages into PNG images. This component is distributed as part of the EvoPdf.Next.PdfProcessor.Windows https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the EvoPdf.Next.PdfProcessor.Linux https://www.nuget.org/packages/EvoPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the EvoPdf.Next.Windows https://www.nuget.org/packages/EvoPdf.Next.Windows metapackage and the Linux x64 package is referenced by the EvoPdf.Next.Linux https://www.nuget.org/packages/EvoPdf.Next.Linux metapackage.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-pdf-pages-to-images.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a PDF to Image Converter Instance | 2 |
| `Sample2.cs` | Set Color Space of Resulting Images | 1 |
| `Sample3.cs` | Set Resolution of Resulting Images | 1 |
| `Sample4.cs` | Enable Background Transparency of the Resulting Images | 1 |
| `Sample5.cs` | Set User and Owner Passwords | 2 |
| `Sample6.cs` | Unlimited Converted PDF Page Range | 1 |
| `Sample7.cs` | Limit the Converted PDF Page Range to 10 Pages | 1 |
| `Sample8.cs` | Convert All Pages in a PDF from Memory to Images | 1 |
| `Sample9.cs` | Convert Pages in a PDF from Memory to Images Starting at a Given Page Number | 1 |
| `Sample10.cs` | Convert a Range of Pages in a PDF from Memory to Images | 1 |
| `Sample11.cs` | Convert All Pages in a PDF from a Stream or File to Images | 2 |
| `Sample12.cs` | Convert Pages in a PDF from a Stream or File to Images Starting at a Given Page Number | 2 |
| `Sample13.cs` | Convert a Range of Pages in a PDF from a Stream or File to Images | 2 |
| `Sample14.cs` | Convert All Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample15.cs` | Convert Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number | 3 |
| `Sample16.cs` | Convert a Range of Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample17.cs` | Asynchronously Convert All Pages in a PDF from Memory to Images | 1 |
| `Sample18.cs` | Asynchronously Convert Pages in a PDF from Memory to Images Starting at a Given Page Number | 1 |
| `Sample19.cs` | Asynchronously Convert a Range of Pages in a PDF from Memory to Images | 1 |
| `Sample20.cs` | Asynchronously Convert All Pages in a PDF from a Stream or File to Images | 2 |
| `Sample21.cs` | Asynchronously Convert Pages in a PDF from a Stream or File to Images Starting at a Given Page Number | 2 |
| `Sample22.cs` | Asynchronously Convert a Range of Pages in a PDF from a Stream or File to Images | 2 |
| `Sample23.cs` | Asynchronously Convert All Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample24.cs` | Asynchronously Convert Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number | 3 |
| `Sample25.cs` | Asynchronously Convert a Range of Pages in a PDF from Memory, Stream or File to Image Files | 3 |
| `Sample26.cs` | Gets the Number of PDF Pages Converted to Images | 1 |
| `Sample27.cs` | Convert PDF Pages to Images in ASP.NET Core | 190 |

## Create a PDF to Image Converter Instance (Sample1.cs)

```csharp
// Create a new PDF to Image converter instance
PdfToImageConverter pdfToImageConverter = new PdfToImageConverter();
```

## Set Color Space of Resulting Images (Sample2.cs)

```csharp
pdfToImageConverter.ColorSpace = PdfPageImageColorSpace.RGB;
```

## Set Resolution of Resulting Images (Sample3.cs)

```csharp
pdfToImageConverter.Resolution = 150;
```

## Enable Background Transparency of the Resulting Images (Sample4.cs)

```csharp
pdfToImageConverter.TransparencyEnabled = true;
```

## Set User and Owner Passwords (Sample5.cs)

```csharp
pdfToImageConverter.UserPassword = userPasswordString;
pdfToImageConverter.OwnerPassword = ownerPasswordString;
```

## Unlimited Converted PDF Page Range (Sample6.cs)

```csharp
pdfToImageConverter.MaxPageCount = 0;
```

## Limit the Converted PDF Page Range to 10 Pages (Sample7.cs)

```csharp
pdfToImageConverter.MaxPageCount = 10;
```

## Convert All Pages in a PDF from Memory to Images (Sample8.cs)

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes);
```

## Convert Pages in a PDF from Memory to Images Starting at a Given Page Number (Sample9.cs)

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes, startPageNumber);
```

## Convert a Range of Pages in a PDF from Memory to Images (Sample10.cs)

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes, startPageNumber, endPageNumber);
```

## Convert All Pages in a PDF from a Stream or File to Images (Sample11.cs)

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfStream);
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfFile);
```

## Convert Pages in a PDF from a Stream or File to Images Starting at a Given Page Number (Sample12.cs)

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfStream, startPageNumber);
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfFile, startPageNumber);
```

## Convert a Range of Pages in a PDF from a Stream or File to Images (Sample13.cs)

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfStream, startPageNumber, endPageNumber);
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfFile, startPageNumber, endPageNumber);
```

## Convert All Pages in a PDF from Memory, Stream or File to Image Files (Sample14.cs)

```csharp
pdfToImageConverter.ConvertToImageFiles(inputPdfBytes, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfStream, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfFile, outputDirectory, imageFileName);
```

## Convert Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number (Sample15.cs)

```csharp
pdfToImageConverter.ConvertToImageFiles(inputPdfBytes, startPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfStream, startPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfFile, startPageNumber, outputDirectory, imageFileName);
```

## Convert a Range of Pages in a PDF from Memory, Stream or File to Image Files (Sample16.cs)

```csharp
pdfToImageConverter.ConvertToImageFiles(inputPdfBytes, startPageNumber, endPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfStream, startPageNumber, endPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfFile, startPageNumber, endPageNumber, outputDirectory, imageFileName);
```

## Asynchronously Convert All Pages in a PDF from Memory to Images (Sample17.cs)

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfBytes);
```

## Asynchronously Convert Pages in a PDF from Memory to Images Starting at a Given Page Number (Sample18.cs)

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfBytes, startPageNumber);
```

## Asynchronously Convert a Range of Pages in a PDF from Memory to Images (Sample19.cs)

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfBytes, startPageNumber, endPageNumber);
```

## Asynchronously Convert All Pages in a PDF from a Stream or File to Images (Sample20.cs)

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfStream);
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfFile);
```

## Asynchronously Convert Pages in a PDF from a Stream or File to Images Starting at a Given Page Number (Sample21.cs)

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfStream, startPageNumber);
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfFile, startPageNumber);
```

## Asynchronously Convert a Range of Pages in a PDF from a Stream or File to Images (Sample22.cs)

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfStream, startPageNumber, endPageNumber);
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfFile, startPageNumber, endPageNumber);
```

## Asynchronously Convert All Pages in a PDF from Memory, Stream or File to Image Files (Sample23.cs)

```csharp
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfBytes, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfStream, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfFile, outputDirectory, imageFileName);
```

## Asynchronously Convert Pages in a PDF from Memory, Stream or File to Image Files Starting at a Given Page Number (Sample24.cs)

```csharp
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfBytes, startPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfStream, startPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfFile, startPageNumber, outputDirectory, imageFileName);
```

## Asynchronously Convert a Range of Pages in a PDF from Memory, Stream or File to Image Files (Sample25.cs)

```csharp
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfBytes, startPageNumber, endPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfStream, startPageNumber, endPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfFile, startPageNumber, endPageNumber, outputDirectory, imageFileName);
```

## Gets the Number of PDF Pages Converted to Images (Sample26.cs)

```csharp
int numberOfPagesConverted = pdfToImageConverter.ConversionInfo.PageCount;
```

## Convert PDF Pages to Images in ASP.NET Core (Sample27.cs)

```csharp
using System;
using System.IO;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.PDF_to_Image;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.PDF_to_Image
{
    public class PDF_to_ImageController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public PDF_to_ImageController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToImage(PDF_to_Image_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create the PDF to Image converter instance with default options
            PdfToImageConverter pdfToImageConverter = new PdfToImageConverter();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                pdfToImageConverter.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                pdfToImageConverter.OwnerPassword = model.OwnerPassword;

            // Set the color space of the resulting images
            pdfToImageConverter.ColorSpace = SelectedColorSpace(model.ColorSpace);

            // Set the resolution of the resulting images
            pdfToImageConverter.Resolution = model.Resolution;

            // Set whether image background transparency is enabled
            pdfToImageConverter.TransparencyEnabled = model.TransparencyEnabled;

            // PDF page number to start conversion from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end conversion at
            // If 0, conversion continues to the end of the document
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

            // Convert to images the specified PDF page range
            PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes, startPageNumber, endPageNumber);

            if (pdfPageImages.Length == 1)
            {
                // Return the single image as a downloadable file
                outputFileName += ".png";
                return File(pdfPageImages[0].ImageData, "image/png", outputFileName);
            }
            else
            {
                // Build an in-memory ZIP with all page images
                using var zipMs = new MemoryStream();
                using (var zip = new System.IO.Compression.ZipArchive(zipMs, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
                {
                    foreach (var pdfPageImage in pdfPageImages)
                    {
                        var entry = zip.CreateEntry($"page-{pdfPageImage.PageNumber:000000}.png", System.IO.Compression.CompressionLevel.Fastest);

                        // Write the image bytes into the ZIP entry
                        using var entryStream = entry.Open();
                        entryStream.Write(pdfPageImage.ImageData, 0, pdfPageImage.ImageData.Length);
                    }
                }

                outputFileName += ".zip";

                // Copy ZIP memory stream to a byte array
                byte[] outputZipBytes = zipMs.ToArray();

                // Return the ZIP as a downloadable file
                return File(outputZipBytes, "application/zip", outputFileName);
            }
        }

        private PdfPageImageColorSpace SelectedColorSpace(string colorSpace)
        {
            switch (colorSpace)
            {
                case "RGB":
                    return PdfPageImageColorSpace.RGB;
                case "Mono":
                    return PdfPageImageColorSpace.Mono;
                case "Gray":
                    return PdfPageImageColorSpace.Gray;
                default:
                    return PdfPageImageColorSpace.RGB;
            }
        }

        private PDF_to_Image_ViewModel SetViewModel()
        {
            var model = new PDF_to_Image_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PDF_to_Image".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PdfProcessor_Files/PDF_Document.pdf";

            return model;
        }
    }
}
```
