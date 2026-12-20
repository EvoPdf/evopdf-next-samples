# Convert HTML to Markdown

EvoPdf Next for .NET can convert HTML pages and HTML strings to Markdown text. The headings, paragraphs, lists, tables, code blocks, links and images of the HTML document are written with the Markdown syntax, which makes the content easy to store, to index and to pass to AI tools.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-html-to-markdown.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Convert an URL to Markdown | 5 |
| `Sample2.cs` | Convert a HTML String to Markdown | 6 |
| `Sample3.cs` | Convert an URL to a Markdown File | 4 |
| `Sample4.cs` | Set the Markdown Options | 5 |
| `Sample5.cs` | Select the HTML Elements to Convert | 5 |
| `Sample6.cs` | Wait for the Content Before the Conversion | 2 |
| `Sample7.cs` | Asynchronously Convert an URL to Markdown | 3 |
| `Sample8.cs` | Convert HTML to Markdown in ASP.NET Core | 95 |

## Convert an URL to Markdown (Sample1.cs)

```csharp
// Create a HTML to Markdown converter object with default settings
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the web page to a Markdown string
string markdown = htmlToMarkdownConverter.ConvertUrl("https://www.example.com");
```

## Convert a HTML String to Markdown (Sample2.cs)

```csharp
// Create a HTML to Markdown converter object with default settings
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the HTML string to a Markdown string
// The base URL is used to resolve the relative URLs found in the HTML string
string markdown = htmlToMarkdownConverter.ConvertHtml("<h1>Title</h1><p>The first paragraph</p>", "https://www.example.com/");
```

## Convert an URL to a Markdown File (Sample3.cs)

```csharp
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the web page and write the Markdown text to a file
htmlToMarkdownConverter.ConvertUrlToFile("https://www.example.com", "page.md");
```

## Set the Markdown Options (Sample4.cs)

```csharp
// Write the text of the links without their addresses
htmlToMarkdownConverter.IncludeLinks = false;

// Embed the images in the Markdown text
htmlToMarkdownConverter.ImageMode = MarkdownImageMode.Embed;
```

## Select the HTML Elements to Convert (Sample5.cs)

```csharp
// Convert only the main content of the page
htmlToMarkdownConverter.ConvertedElementsSelector = "main";

// Leave the navigation and the footer out of the Markdown
htmlToMarkdownConverter.ExcludedElementsSelector = "nav, footer";
```

## Wait for the Content Before the Conversion (Sample6.cs)

```csharp
// Start the conversion after the element with the given CSS selector is present in the page
htmlToMarkdownConverter.WaitForSelector = "#content-loaded";
```

## Asynchronously Convert an URL to Markdown (Sample7.cs)

```csharp
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

string markdown = await htmlToMarkdownConverter.ConvertUrlAsync("https://www.example.com", cancellationToken);
```

## Convert HTML to Markdown in ASP.NET Core (Sample8.cs)

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.HTML_to_Markdown;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.HTML_to_Markdown
{
    public class HTML_to_MarkdownController : Controller
    {
        public IActionResult Index()
        {
            var model = new HTML_to_Markdown_ViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToMarkdown(HTML_to_Markdown_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create a HTML to Markdown converter object with default settings
            HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

            // Set HTML Viewer width in pixels which is the equivalent in converter of the browser window width
            htmlToMarkdownConverter.HtmlViewerWidth = model.HtmlViewerWidth;

            // Write the links of the HTML document as Markdown links
            htmlToMarkdownConverter.IncludeLinks = model.IncludeLinks;

            // Set how the images of the HTML document are written in Markdown
            htmlToMarkdownConverter.ImageMode = SelectedImageMode(model.ImageMode);

            // Set the maximum time in seconds to wait for HTML page to be loaded
            // Leave it not set for a default 120 seconds maximum wait time
            htmlToMarkdownConverter.NavigationTimeout = model.NavigationTimeout;

            // Set an additional delay in seconds to wait for JavaScript or AJAX calls after page load completed
            // Set this property to 0 if you don't need to wait for such asynchronous operations to finish
            if (model.ConversionDelay.HasValue)
                htmlToMarkdownConverter.ConversionDelay = model.ConversionDelay.Value;

            string markdown = null;
            if (model.HtmlPageSource == "Url")
            {
                string url = model.Url;

                // Convert the HTML page given by an URL to Markdown
                markdown = htmlToMarkdownConverter.ConvertUrl(url);
            }
            else
            {
                string htmlString = model.HtmlString;
                string baseUrl = model.BaseUrl;

                // Convert a HTML string with a base URL to Markdown
                markdown = htmlToMarkdownConverter.ConvertHtml(htmlString ?? string.Empty, baseUrl);
            }

            // Send the Markdown file to browser
            FileResult fileResult = new FileContentResult(Encoding.UTF8.GetBytes(markdown), "text/markdown; charset=utf-8");
            fileResult.FileDownloadName = "HTML_to_Markdown.md";

            return fileResult;
        }

        private MarkdownImageMode SelectedImageMode(string selectedValue)
        {
            switch (selectedValue)
            {
                case "None":
                    return MarkdownImageMode.None;
                case "KeepSource":
                    return MarkdownImageMode.KeepSource;
                case "Embed":
                    return MarkdownImageMode.Embed;
                default:
                    return MarkdownImageMode.Link;
            }
        }
    }
}
```
