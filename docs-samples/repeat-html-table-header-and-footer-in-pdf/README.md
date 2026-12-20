# Repeat HTML Table Header and Footer in PDF Pages

The EvoPdf Next HTML to PDF Converter provides the `PdfDocumentOptions.RepeatTableHeaderFooter` property, which enables the automatic repetition of HTML table header (thead) and footer (tfoot) sections on each page when converting HTML to PDF. This is particularly useful for long tables that span multiple pages, ensuring that headers and footers remain visible throughout the document. The default value is false. An object of type `PdfDocumentOptions` is accessible through the `HtmlToPdfConverter.PdfDocumentOptions` property.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/repeat-html-table-header-and-footer-in-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Repeat HTML Table Header and Footer in PDF Pages | 97 |
| `Sample2.html` | HTML Table with THEAD and TFOOT | 568 |

## Code Sample - Repeat HTML Table Header and Footer in PDF Pages (Sample1.cs)

```csharp
using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.HTML_to_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.HTML_to_PDF
{
    public class Repeat_HTML_Table_Header_FooterController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Repeat_HTML_Table_Header_FooterController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToPdf(Repeat_HTML_Table_Header_Footer_ViewModel model)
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

            // Repeat table header and footer option
            htmlToPdfConverter.PdfDocumentOptions.RepeatTableHeaderFooter = model.RepeatTableHeaderFooter;

            byte[] outPdfBuffer = null;

            if (model.HtmlPageSource == "Html")
            {
                string htmlWithForm = model.HtmlString;
                string baseUrl = model.BaseUrl;

                // Convert the HTML string with repeated table header/footer option to a PDF document in a memory buffer
                outPdfBuffer = htmlToPdfConverter.ConvertHtml(htmlWithForm, baseUrl);
            }
            else
            {
                string url = model.Url;

                // Convert the HTML page with repeated table header/footer option to a PDF document in a memory buffer
                outPdfBuffer = htmlToPdfConverter.ConvertUrl(url);
            }

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "Repeat_HTML_Table_Header_Footer.pdf";

            return fileResult;
        }

        private Repeat_HTML_Table_Header_Footer_ViewModel SetViewModel()
        {
            var model = new Repeat_HTML_Table_Header_Footer_ViewModel();

            var contentRootPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot");

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Repeat_HTML_Table_Header_Footer".Length);

            model.HtmlString = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoAppFiles/Input/HTML_Files/Repeat_HTML_Header_Footer.html"));
            model.BaseUrl = rootUrl + "DemoAppFiles/Input/HTML_Files/";
            model.Url = rootUrl + "DemoAppFiles/Input/HTML_Files/Repeat_HTML_Header_Footer.html";

            return model;
        }
    }
}
```

## HTML Table with THEAD and TFOOT (Sample2.html)

The HTML page of this sample has 568 lines and is kept as a file: [`Sample2.html`](Sample2.html).
