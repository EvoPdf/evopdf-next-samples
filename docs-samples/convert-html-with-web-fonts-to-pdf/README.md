# Convert HTML with Web Fonts to PDF 

EVO HTML to PDF Converter offers full support for web fonts. The web fonts are referenced in a HTML page using @font-face rules and they don't have to be installed on the computer were the converter runs. The converter will automatically download the fonts and use them in the generated PDF document.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-html-with-web-fonts-to-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Convert HTML with Web Fonts to PDF | 51 |

## Code Sample - Convert HTML with Web Fonts to PDF (Sample1.cs)

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.HTML_to_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.HTML_to_PDF
{
    public class Web_Fonts_to_PDFController : Controller
    {
        // GET: Web_Fonts_to_PDF
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToPdf(Web_Fonts_to_PDF_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create a HTML to PDF converter object with default settings
            HtmlToPdfConverter htmlToPdfConverter = new HtmlToPdfConverter();

            // Convert the HTML page with Web Fonts to a PDF document in a memory buffer
            byte[] outPdfBuffer = htmlToPdfConverter.ConvertUrl(model.Url);

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "Web_Fonts_to_PDF.pdf";

            return fileResult;
        }

        private Web_Fonts_to_PDF_ViewModel SetViewModel()
        {
            var model = new Web_Fonts_to_PDF_ViewModel();
            return model;
        }
    }
}
```
