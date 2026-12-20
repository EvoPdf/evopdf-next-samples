# Select Media Type for Screen or Print

In the HTML document you can define different styles for different media types using @media rules. For example you can have a style for screen with background colors and images and a style for printing without background colors or images to save ink. EVO HTML to PDF Converter allows you to select the media type for which you want to render the HTML document using the `HtmlToPdfConverter.MediaType` property.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/select-media-type-for-screen-or-print.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Select Media Type When Converting HTML to PDF | 99 |
| `Sample2.html` | HTML Code with @media Rules | 76 |

## Code Sample - Select Media Type When Converting HTML to PDF (Sample1.cs)

```csharp
using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.HTML_to_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.HTML_to_PDF
{
    public class Select_Screen_or_Print_Media_TypeController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Select_Screen_or_Print_Media_TypeController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: Select_Screen_or_Print_Media_Type
        public ActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToPdf(Select_Screen_or_Print_Media_Type_ViewModel model)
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

            // Set the media type for which to render HTML to PDF
            htmlToPdfConverter.MediaType = model.MediaType == "Print" ? "print" : "screen";

            byte[] outPdfBuffer = null;

            if (model.HtmlPageSource == "Html")
            {
                string htmlWithForm = model.HtmlString;
                string baseUrl = model.BaseUrl;

                // Convert a HTML string to a PDF document for the selected media type
                outPdfBuffer = htmlToPdfConverter.ConvertHtml(htmlWithForm, baseUrl);
            }
            else
            {
                string url = model.Url;

                // Convert the HTML page to a PDF document for the selected media type
                outPdfBuffer = htmlToPdfConverter.ConvertUrl(url);
            }

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "Select_Screen_or_Print_Media_Type.pdf";

            return fileResult;
        }

        private Select_Screen_or_Print_Media_Type_ViewModel SetViewModel()
        {
            var model = new Select_Screen_or_Print_Media_Type_ViewModel();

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
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Select_Screen_or_Print_Media_Type".Length);

            model.HtmlString = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoAppFiles/Input/HTML_Files/Media_Type_Rules.html"));
            model.BaseUrl = rootUrl + "DemoAppFiles/Input/HTML_Files/";
            model.Url = rootUrl + "DemoAppFiles/Input/HTML_Files/Media_Type_Rules.html";

            return model;
        }
    }
}
```

## HTML Code with @media Rules (Sample2.html)

```html
<!DOCTYPE html>
<html>
<head>
    <title>Media Type Rules</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
    <style type="text/css">
        /* Set the body text family and font size both for screen and print*/
        body {
            width: 1000px;
            margin: 10px;
            font-family: Verdana, sans-serif;
            font-size: 18px;
        }

        /* Set the title text font size and weight both for screen and print*/
        .title {
            font-size: 24px;
            font-weight: bold;
        }

        @media screen {
            /* Set a background color only when the HTML page is displayed on screen*/
            body {
                background-color: aliceblue;
            }

            /* Use blue to write the text on screen*/
            p {
                color: darkblue;
            }
        }

        @media print {
            /* Hide images when priting*/
            img {
                display: none;
            }

            /* Use black to write the text on screen*/
            p {
                color: black;
            }
        }


        @media screen,print {
            /* Set the paragraph text family and font size both for screen and print*/
            p {
                font-family: Verdana, sans-serif;
                font-size: 20px;
            }
        }
    </style>
</head>
<body>
    <span class="title">Media Type Rules</span><br />
    <br />
    This document have different styles when it is displayed on the screen and when it is printed.
    You can instruct the converter to use the style you want setting its <i>MediaType</i> property.<br />
    <br />
    <b>The image below is visible only when the selected media type is 'screen' and is hidden when the selected media type is 'print'</b>:<br />
    <br />
    <img alt="Logo Image" src="img/logo.jpg" />
    <br />
    <br />
    <b>The text below will be dark blue when the selected media type is 'screen' and black when the selected media type is 'print':</b>
    <p>
        Lorem ipsum dolor sit amet, consectetuer adipiscing elit, sed diam nonummy nibh euismod tincidunt ut
        laoreet dolore magna aliquam erat volutpat. Ut wisi enim ad minim veniam, quis nostrud exerci tation
        ullamcorper suscipit lobortis nisl ut aliquip ex ea commodo consequat. Duis autem vel eum iriure
        dolor in hendrerit in vulputate velit esse molestie consequat, vel illum dolore eu feugiat nulla
        facilisis at vero eros et accumsan et iusto odio dignissim qui blandit praesent luptatum zzril delenit
        augue duis dolore te feugait nulla facilisi.
    </p>
</body>
</html>
```
