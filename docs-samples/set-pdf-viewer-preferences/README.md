# Set PDF Viewer Preferences for the Generated PDF Document

EVO HTML to PDF Converter allows you to set various PDF viewer preferences to be used when the generated PDF document is displayed in a PDF viewer. You can hide the viewer menu and toolbar, you can instruct the viewer to initially display the bookmarks, thumbnails or attachments and you can select the page layout to one or two columns.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/set-pdf-viewer-preferences.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set the Window and Reading Options | 5 |
| `Sample2.cs` | Print the Pages at Their Actual Size | 1 |
| `Sample3.cs` | Code Sample - Set PDF Viewer Preferences for the Generated PDF Document | 114 |

## Set the Window and Reading Options (Sample1.cs)

```csharp
htmlToPdfConverter.PdfViewerPreferences.CenterWindow = true;
htmlToPdfConverter.PdfViewerPreferences.FitWindow = true;
htmlToPdfConverter.PdfViewerPreferences.PageMode = ViewerPageMode.FullScreen;
htmlToPdfConverter.PdfViewerPreferences.NonFullScreenPageMode = ViewerFullScreenExitMode.UseOutlines;
htmlToPdfConverter.PdfViewerPreferences.Direction = ViewerTextOrder.R2L;
```

## Print the Pages at Their Actual Size (Sample2.cs)

```csharp
htmlToPdfConverter.PdfViewerPreferences.PrintScaling = ViewerPrintScaling.None;
```

## Code Sample - Set PDF Viewer Preferences for the Generated PDF Document (Sample3.cs)

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.HTML_to_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.HTML_to_PDF
{
    public class PDF_Viewer_PreferencesController : Controller
    {
        public ActionResult Index()
        {
            var model = new PDF_Viewer_Preferences_ViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToPdf(PDF_Viewer_Preferences_ViewModel model)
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

            // Set the PDF Viewer Preferences

            // Set page layout to continuous one column, single page, two column left, two column right
            htmlToPdfConverter.PdfViewerPreferences.PageLayout = SelectedPageLayout(model.PageLayout);
            // Set page mode to default, display bookmarks, display thumbnails, display attachments
            htmlToPdfConverter.PdfViewerPreferences.PageMode = SelectedPageMode(model.PageMode);

            // Hide the viewer menu
            htmlToPdfConverter.PdfViewerPreferences.HideMenuBar = model.HideMenuBar;
            // Hide the viewer toolbar
            htmlToPdfConverter.PdfViewerPreferences.HideToolbar = model.HideToolbar;
            // Hide scroll bars and navigation controls
            htmlToPdfConverter.PdfViewerPreferences.HideWindowUI = model.HideWindowUI;

            // Display the document title in viewer title bar
            htmlToPdfConverter.PdfViewerPreferences.DisplayDocTitle = model.DisplayDocTitle;

            // Center the viewer window on the screen and resize it to fit the first page
            htmlToPdfConverter.PdfViewerPreferences.CenterWindow = model.CenterWindow;
            htmlToPdfConverter.PdfViewerPreferences.FitWindow = model.FitWindow;

            // The panels displayed when the viewer leaves the full screen mode
            htmlToPdfConverter.PdfViewerPreferences.NonFullScreenPageMode = (ViewerFullScreenExitMode)Enum.Parse(typeof(ViewerFullScreenExitMode), model.NonFullScreenPageMode);

            // The reading order of the pages, left to right or right to left
            htmlToPdfConverter.PdfViewerPreferences.Direction = model.Direction == "R2L" ? ViewerTextOrder.R2L : ViewerTextOrder.L2R;

            // The page scaling selected by default in the print dialog of the viewer. With None the pages are
            // printed at their actual size, as labels and forms printed on preprinted paper need
            htmlToPdfConverter.PdfViewerPreferences.PrintScaling = model.PrintScaling == "None" ? ViewerPrintScaling.None : ViewerPrintScaling.AppDefault;

            // Convert the HTML page to a PDF document in a memory buffer
            byte[] outPdfBuffer = htmlToPdfConverter.ConvertUrl(model.Url);

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "Set_PDF_Viewer_Preferences.pdf";

            return fileResult;
        }

        private ViewerPageLayout SelectedPageLayout(string selectedValue)
        {
            switch (selectedValue)
            {
                case "Single Page":
                    return ViewerPageLayout.SinglePage;
                case "One Column":
                    return ViewerPageLayout.OneColumn;
                case "Two Column Left":
                    return ViewerPageLayout.TwoColumnLeft;
                case "Two Column Right":
                    return ViewerPageLayout.TwoColumnRight;
                default:
                    return ViewerPageLayout.OneColumn;
            }
        }

        private ViewerPageMode SelectedPageMode(string selectedValue)
        {
            switch (selectedValue)
            {
                case "Default":
                    return ViewerPageMode.UseNone;
                case "Display Outlines":
                    return ViewerPageMode.UseOutlines;
                case "Display Thumbnails":
                    return ViewerPageMode.UseThumbs;
                case "Display Full Screen":
                    return ViewerPageMode.FullScreen;
                case "Display Optional Content Group":
                    return ViewerPageMode.UseOC;
                case "Display Attachments":
                    return ViewerPageMode.UseAttachments;
                default:
                    return ViewerPageMode.UseNone;
            }
        }
    }
}
```
