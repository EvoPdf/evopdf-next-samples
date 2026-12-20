# Create PDF Documents with Text

The `PdfDocument` class lets you build a PDF from scratch and add content elements through a small object-oriented API.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/create-pdf-documents-with-text.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a standard PDF font | 5 |
| `Sample2.cs` | Create a Unicode TrueType PDF font (two-step) | 9 |
| `Sample3.cs` | Choose a Font that Has the Characters of the Text | 11 |
| `Sample4.cs` | Create a text element at a specific position | 5 |
| `Sample5.cs` | Yellow highlight band | 7 |
| `Sample6.cs` | Render text and update the layout cursor | 4 |
| `Sample7.cs` | Continue text on the next page and draw a border per page | 22 |
| `Sample8.cs` | Render right-to-left Arabic text | 18 |
| `Sample9.cs` | Set the Line Spacing and Add the Page Numbers | 22 |
| `Sample10.cs` | Write a Text Typed by a User Exactly as Given | 5 |
| `Sample11.cs` | Embed the Font | 3 |
| `Sample12.cs` | Code Sample - Create PDF Documents with Text Elements | 345 |

## Create a standard PDF font (Sample1.cs)

```csharp
// Bold italic green Courier at 16 points
PdfFont fontCourier = PdfFontManager.CreateStandardFont(
    PdfStandardFont.Courier, 16f,
    PdfFontStyle.Bold | PdfFontStyle.Italic,
    PdfColor.Green);
```

## Create a Unicode TrueType PDF font (two-step) (Sample2.cs)

```csharp
string fontFilePath = Path.Combine(fontsPath, "DejaVuSerif.ttf");

// Load the font file into a base font (cached by physical path)
PdfBaseFont baseFont = PdfFontManager.CreateBaseFont(fontFilePath);

// Derive a styled PdfFont from the base font
PdfFont trueTypeFont = PdfFontManager.CreateFont(
    baseFont, 16f,
    PdfFontStyle.Normal, PdfColor.Black);
```

## Choose a Font that Has the Characters of the Text (Sample3.cs)

```csharp
PdfFont textFont = PdfFontManager.CreateFont(Path.Combine(fontsPath, "DejaVuSerif.ttf"), 12f);

string missingCharacters = textFont.GetMissingCharacters(text);
if (missingCharacters.Length > 0)
{
    // Use another font that has the characters of the text
    Console.WriteLine("Missing characters: {0}", missingCharacters);
    textFont = PdfFontManager.CreateFont(Path.Combine(fontsPath, "NotoSansSymbols.ttf"), 12f);
}

pdfDocument.AddText(new PdfTextElement(text, textFont));
```

## Create a text element at a specific position (Sample4.cs)

```csharp
PdfTextElement pdfText = new PdfTextElement("The text element string", fontCourier)
{
    X = crtXPos,
    Y = crtYPos
};
```

## Yellow highlight band (Sample5.cs)

```csharp
PdfTextElement highlighted = new PdfTextElement(text, bodyFont)
{
    X = 0, Y = crtYPos, Width = pdfDocument.ContentWidth,
    BackgroundColor = PdfColor.Yellow,
    BackgroundOpacity = 0.4f
};
pdfDocument.AddText(highlighted);
```

## Render text and update the layout cursor (Sample6.cs)

```csharp
PdfTextRenderInfo textRenderInfo = pdfDocument.AddText(pdfText);

// Use the rendered geometry to position the next element
crtYPos = (int)textRenderInfo.LastPageRectangle.Bounds.Bottom + ySeparator;
```

## Continue text on the next page and draw a border per page (Sample7.cs)

```csharp
PdfTextElement pdfText1 = new PdfTextElement(alfabetString, trueTypeFont)
{
    X = crtXPos,
    Y = crtYPos,
    Alignment = PdfTextAlignment.Left,
    ContinueOnNextPage = true
};

// Draw a blue border around the text rendered on each page
pdfText1.OnAfterPageRender = info =>
{
    var bounds = info.RenderedRectangle.Bounds;
    PdfRectangleElement border = new PdfRectangleElement(
        bounds.X, bounds.Y,
        bounds.Width, bounds.Height + 5)
    {
        BorderColor = PdfColor.Blue,
    };
    pdfDocument.AddRectangle(border);
};

pdfDocument.AddText(pdfText1);
```

## Render right-to-left Arabic text (Sample8.cs)

```csharp
string rtlFontFilePath = Path.Combine(fontsPath, "NotoSansArabic-Regular.ttf");

// Two-step font creation also works for one-off use
PdfBaseFont rtlBaseFont = PdfFontManager.CreateBaseFont(rtlFontFilePath);
PdfFont rtlTrueTypeFont = PdfFontManager.CreateFont(
    rtlBaseFont, 16f,
    PdfFontStyle.Normal, PdfColor.Black);

string rtlString = System.IO.File.ReadAllText(
    Path.Combine(textsPath, "RightToLeft.txt"));

PdfTextElement pdfTextRtl = new PdfTextElement(rtlString, rtlTrueTypeFont)
{
    X = crtXPos,
    Y = crtYPos,
    Direction = PdfTextDirection.RightToLeft
};
pdfDocument.AddText(pdfTextRtl);
```

## Set the Line Spacing and Add the Page Numbers (Sample9.cs)

```csharp
PdfTextElement multipage = new PdfTextElement(longText, bodyFont)
{
    X = 0,
    Y = crtYPos,
    Width = pdfDocument.ContentWidth,
    ContinueOnNextPage = true,
    Leading = 1.3f,
    OnPageRendered = (pageNumber, bounds) => Console.WriteLine("page {0}: {1}", pageNumber, bounds)
};
pdfDocument.AddText(multipage);

// The page numbers in a template repeated in all the pages
PdfTemplate footerTemplate = pdfDocument.AddPdfTemplate(0, pdfDocument.PageSize.Height - 30, pdfDocument.PageSize.Width, 20);
footerTemplate.AddText(new PdfTextElement("Page {page_number} of {total_pages}", smallFont)
{
    X = 0,
    Y = 0,
    Width = pdfDocument.PageSize.Width,
    Alignment = PdfTextAlignment.Center,
    PageNumberOffset = 0,
    TotalPagesOffset = 0
});
```

## Write a Text Typed by a User Exactly as Given (Sample10.cs)

```csharp
pdfDocument.AddText(new PdfTextElement(userComment, bodyFont)
{
    // A {page_number} typed by the user stays in the text as it is
    ReplacePagePlaceholders = false
});
```

## Embed the Font (Sample11.cs)

```csharp
PdfBaseFont subsetFont = PdfFontManager.CreateBaseFont(fontFilePath);
PdfBaseFont fullFont = PdfFontManager.CreateBaseFont(fontFilePath, false);
PdfBaseFont latinFont = PdfFontManager.CreateBaseFont(fontFilePath, false, new[] { PdfUnicodeRanges.BasicLatin });
```

## Code Sample - Create PDF Documents with Text Elements (Sample12.cs)

```csharp
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.PDF_Creator;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.PDF_Creator
{
    public class Create_PDF_Documents_with_TextController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;

        public Create_PDF_Documents_with_TextController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = new Create_PDF_Documents_with_Text_ViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult CreatePdf(Create_PDF_Documents_with_Text_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            PdfDocumentCreateSettings pdfCreateSettings = new PdfDocumentCreateSettings()
            {
                PageSize = PdfPageSize.A4,
                PageOrientation = PdfPageOrientation.Portrait,
                Margins = new PdfMargins(36, 36, 36, 36),
                PdfStandard = model.PdfStandard,
                Language = "en-US"
            };

            using PdfDocument pdfDocument = new PdfDocument(pdfCreateSettings);
            pdfDocument.PdfDocumentInfo.Title = "PDF Text Demo";

            string fontsPath = GetDemoFontsPath();
            string fontFilePath = Path.Combine(fontsPath, "DejaVuSerif.ttf");
            PdfBaseFont baseFont = PdfFontManager.CreateBaseFont(fontFilePath);

            PdfFont titleFont = PdfFontManager.CreateFont(baseFont, 18f,
                PdfFontStyle.Bold | PdfFontStyle.Underline, PdfColor.Black);
            PdfFont sectionFont = PdfFontManager.CreateFont(baseFont, 14f,
                PdfFontStyle.Bold, PdfColor.DarkBlue);
            PdfFont bodyFont = PdfFontManager.CreateFont(baseFont, 11f,
                PdfFontStyle.Normal, PdfColor.Black);
            PdfFont smallFont = PdfFontManager.CreateFont(baseFont, 9f,
                PdfFontStyle.Normal, PdfColor.DarkGray);

            const int xLeft = 0;
            const int ySeparator = 10;
            int crtYPos = 0;

            // ===== Section 1: Title =====
            PdfTextElement titleElement = new PdfTextElement(
                "PDF Text Demo", titleFont)
            {
                X = xLeft,
                Y = crtYPos,
                Alignment = PdfTextAlignment.Center,
                Width = pdfDocument.ContentWidth
            };
            titleElement.Accessibility.StructureType = PdfStructureType.Heading1;
            PdfTextRenderInfo titleInfo = pdfDocument.AddText(titleElement);
            crtYPos = (int)titleInfo.LastPageRectangle.Bounds.Bottom + ySeparator * 2;

            // ===== Section 2: BackgroundColor + BackgroundOpacity =====
            PdfTextElement sectionLabel1 = new PdfTextElement(
                "1. BackgroundColor + BackgroundOpacity", sectionFont)
            { X = xLeft, Y = crtYPos };
            sectionLabel1.Accessibility.StructureType = PdfStructureType.Heading2;
            crtYPos = (int)pdfDocument.AddText(sectionLabel1).LastPageRectangle.Bounds.Bottom + ySeparator;

            PdfTextElement highlighted = new PdfTextElement(
                "This paragraph has a yellow highlight background drawn behind the text. The background " +
                "covers the full column width and the height used by the text.",
                bodyFont)
            {
                X = xLeft,
                Y = crtYPos,
                Width = pdfDocument.ContentWidth,
                BackgroundColor = PdfColor.Yellow,
                BackgroundOpacity = 0.4f
            };
            crtYPos = (int)pdfDocument.AddText(highlighted).LastPageRectangle.Bounds.Bottom + ySeparator * 2;

            // ===== Section 3: OnBeforePageRender + OnAfterPageRender =====
            PdfTextElement sectionLabel2 = new PdfTextElement(
                "2. OnBeforePageRender (under) + OnAfterPageRender (over)", sectionFont)
            { X = xLeft, Y = crtYPos };
            sectionLabel2.Accessibility.StructureType = PdfStructureType.Heading2;
            crtYPos = (int)pdfDocument.AddText(sectionLabel2).LastPageRectangle.Bounds.Bottom + ySeparator;

            PdfTextElement decoratedText = new PdfTextElement(
                "Below text is drawn an under-layer rectangle in the OnBeforePageRender callback, " +
                "while the OnAfterPageRender callback adds a thin border around the rendered area. " +
                "Both callbacks receive the same PdfTextPageRenderInfo type: the rectangle in " +
                "OnBeforePageRender is the area the text is about to use and in OnAfterPageRender " +
                "it is the area the text used.",
                bodyFont)
            {
                X = xLeft,
                Y = crtYPos,
                Width = pdfDocument.ContentWidth
            };

            // Under-layer painted before the text is drawn
            decoratedText.OnBeforePageRender = preInfo =>
            {
                var col = preInfo.RenderedRectangle.Bounds;
                pdfDocument.AddRectangle(new PdfRectangleElement(
                    col.X - 2, col.Y - 2, col.Width + 4, col.Height + 4)
                {
                    FillColor = PdfColor.LightBlue,
                    FillOpacity = 0.35f,
                    BorderColor = null
                });
            };

            // Post-render hook for the border that follows the actually used area
            decoratedText.OnAfterPageRender = postInfo =>
            {
                var rect = postInfo.RenderedRectangle.Bounds;
                pdfDocument.AddRectangle(new PdfRectangleElement(
                    rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4)
                {
                    FillColor = null,
                    BorderColor = PdfColor.Blue,
                    Border = new PdfLineStyle { LineWidth = 1f }
                });
            };

            crtYPos = (int)pdfDocument.AddText(decoratedText).LastPageRectangle.Bounds.Bottom + ySeparator * 2;

            // ===== Section 4: Rotated text + QuadPoints outline =====
            EnsureSpaceOnPage(ref crtYPos, 180, pdfDocument);

            PdfTextElement sectionLabel3 = new PdfTextElement(
                "3. Rotated text with QuadPoints-based outline", sectionFont)
            { X = xLeft, Y = crtYPos };
            sectionLabel3.Accessibility.StructureType = PdfStructureType.Heading2;
            crtYPos = (int)pdfDocument.AddText(sectionLabel3).LastPageRectangle.Bounds.Bottom + ySeparator;

            PdfTextElement rotated = new PdfTextElement(
                "Rotated 25 degrees around the top-left corner. The polygon below follows the " +
                "rotation using the four-corner QuadPoints returned by PdfTextPageRenderInfo.",
                bodyFont)
            {
                X = xLeft + 60,
                Y = crtYPos + 10,
                Width = 350,
                RotationDegrees = -25,
                RotationPivot = PdfRotationPivot.TopLeft,
                BackgroundColor = PdfColor.LightYellow,
                BackgroundOpacity = 0.5f
            };

            // Trace a polygon along the rotated quad after rendering.
            rotated.OnAfterPageRender = postInfo =>
            {
                var quad = postInfo.RenderedRectangle.QuadPoints;
                pdfDocument.AddPolygon(new PdfPolygonElement(
                    quad.TopLeft, quad.TopRight, quad.BottomRight, quad.BottomLeft)
                {
                    FillColor = null,
                    BorderColor = PdfColor.Red,
                    Border = new PdfLineStyle { LineWidth = 1.2f, DashStyle = PdfLineDashStyle.Dashed }
                });
            };

            PdfTextRenderInfo rotatedInfo = pdfDocument.AddText(rotated);
            // Advance Y past the rotated area's axis-aligned bounding box.
            crtYPos = (int)rotatedInfo.LastPageRectangle.Bounds.Bottom + ySeparator * 2;

            // ===== Section 5: Multi-page continuation + per-page RenderedText =====
            pdfDocument.AddPage();
            crtYPos = 0;

            PdfTextElement sectionLabel4 = new PdfTextElement(
                "4. Multi-page continuation + per-page RenderedText", sectionFont)
            { X = xLeft, Y = crtYPos };
            sectionLabel4.Accessibility.StructureType = PdfStructureType.Heading2;
            crtYPos = (int)pdfDocument.AddText(sectionLabel4).LastPageRectangle.Bounds.Bottom + ySeparator;

            // Build a long text that will overflow several pages.
            string longTextSource = LoadAlphabetText();
            StringBuilder longBuilder = new StringBuilder();
            for (int i = 0; i < 8; i++) longBuilder.AppendLine(longTextSource);
            string longText = longBuilder.ToString();

            PdfTextElement multipage = new PdfTextElement(longText, bodyFont)
            {
                X = xLeft,
                Y = crtYPos,
                Width = pdfDocument.ContentWidth,
                Alignment = PdfTextAlignment.Left,
                ContinueOnNextPage = true,
                BackgroundColor = PdfColor.WhiteSmoke,
                BackgroundOpacity = 1f,
                // The line spacing as a multiple of the font size; 0 uses the default of 1.2
                Leading = model.Leading
            };

            // The pages and the rectangles reported by the OnPageRendered callback after each page is rendered
            List<string> renderedPages = new List<string>();
            if (model.ReportRenderedPages)
            {
                multipage.OnPageRendered = (pageNumber, bounds) =>
                    renderedPages.Add(string.Format("page {0}: ({1:F0}, {2:F0}, {3:F0}x{4:F0})", pageNumber, bounds.X, bounds.Y, bounds.Width, bounds.Height));
            }

            // Per-page hook: draw a small page-number badge using OnAfterPageRender
            multipage.OnAfterPageRender = info =>
            {
                var r = info.RenderedRectangle.Bounds;
                string badge = $"page {info.RenderedRectangle.PageNumber} - {info.RenderedText.Length} chars";

                // Place the badge to the right of the rendered text top edge
                var badgeText = new PdfTextElement(badge, smallFont)
                {
                    X = (float)r.Right - 110,
                    Y = (float)r.Y - 12,
                    Width = 110,
                    Alignment = PdfTextAlignment.Right
                };
                badgeText.Accessibility.StructureType = PdfStructureType.Artifact;
                pdfDocument.AddText(badgeText);
            };

            PdfTextRenderInfo multipageInfo = pdfDocument.AddText(multipage);

            // ===== Section 6: Summary of pages rendered =====
            pdfDocument.AddPage();
            crtYPos = 0;

            PdfTextElement summaryLabel = new PdfTextElement(
                "5. Summary: text rendered per page (from Pages list)", sectionFont)
            { X = xLeft, Y = crtYPos };
            summaryLabel.Accessibility.StructureType = PdfStructureType.Heading2;
            crtYPos = (int)pdfDocument.AddText(summaryLabel).LastPageRectangle.Bounds.Bottom + ySeparator;

            // Walk the Pages list returned by the multipage render and report
            // the first 80 characters of each page
            for (int i = 0; i < multipageInfo.Pages.Count; i++)
            {
                var page = multipageInfo.Pages[i];
                string preview = page.RenderedText.Length > 80
                    ? page.RenderedText.Substring(0, 80).Replace("\n", " ").Replace("\r", "") + "..."
                    : page.RenderedText.Replace("\n", " ").Replace("\r", "");

                string entry = $"Page {page.RenderedRectangle.PageNumber}: " +
                               $"{page.RenderedText.Length} chars, " +
                               $"bounds=({page.RenderedRectangle.Bounds.X:F0}, " +
                               $"{page.RenderedRectangle.Bounds.Y:F0}, " +
                               $"{page.RenderedRectangle.Bounds.Width:F0}x" +
                               $"{page.RenderedRectangle.Bounds.Height:F0})  -  " +
                               $"\"{preview}\"";

                PdfTextElement entryElement = new PdfTextElement(entry, smallFont)
                {
                    X = xLeft,
                    Y = crtYPos,
                    Width = pdfDocument.ContentWidth
                };
                crtYPos = (int)pdfDocument.AddText(entryElement).LastPageRectangle.Bounds.Bottom + 4;

                EnsureSpaceOnPage(ref crtYPos, 30, pdfDocument);
            }

            if (model.ReportRenderedPages)
            {
                crtYPos += ySeparator;
                PdfTextElement renderedPagesElement = new PdfTextElement(
                    "Pages reported by OnPageRendered for the multi-page text: " + string.Join("; ", renderedPages), smallFont)
                {
                    X = xLeft,
                    Y = crtYPos,
                    Width = pdfDocument.ContentWidth
                };
                pdfDocument.AddText(renderedPagesElement);
            }

            if (model.AddPageNumbers)
            {
                // A template repeated in all the pages with a text element whose {page_number} and {total_pages}
                // placeholders are replaced in each page, with the given offsets added to the numbers
                PdfTemplate footerTemplate = pdfDocument.AddPdfTemplate(0, pdfDocument.PageSize.Height - 30, pdfDocument.PageSize.Width, 20);
                PdfTextElement pageNumbersElement = new PdfTextElement("Page {page_number} of {total_pages}", smallFont)
                {
                    X = 0,
                    Y = 0,
                    Width = pdfDocument.PageSize.Width,
                    Alignment = PdfTextAlignment.Center,
                    PageNumberOffset = model.PageNumberOffset,
                    TotalPagesOffset = model.TotalPagesOffset
                };
                pageNumbersElement.Accessibility.StructureType = PdfStructureType.Artifact;
                footerTemplate.AddText(pageNumbersElement);
            }

            byte[] outPdfBuffer = pdfDocument.Save();
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PdfTextDemo.pdf";
            return fileResult;
        }

        private string LoadAlphabetText()
        {
            string textsPath = GetDemoTextsPath();
            string alphabetFilePath = Path.Combine(textsPath, "Alphabet.txt");
            return System.IO.File.ReadAllText(alphabetFilePath);
        }

        private void EnsureSpaceOnPage(ref int crtYPos, int requestedHeight, PdfDocument pdfDocument)
        {
            if (crtYPos + requestedHeight > pdfDocument.ContentHeight)
            {
                pdfDocument.AddPage();
                crtYPos = 0;
            }
        }

        private string GetDemoFilesPath() => m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoAppFiles/Input/";
        private string GetDemoImagesPath() => Path.Combine(GetDemoFilesPath(), "Image_Files");
        private string GetDemoFontsPath() => Path.Combine(GetDemoFilesPath(), "Font_Files");
        private string GetDemoTextsPath() => Path.Combine(GetDemoFilesPath(), "Text_Files");
    }
}
```
