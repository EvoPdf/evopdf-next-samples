# Convert Word to PDF with Outline, Open Action and Attachments

The Word to PDF Converter can create the outline of the generated PDF document from the headings of the Word document, add your own bookmarks to it, set the action executed when the document is opened and attach files to the document. The options are exposed by the `WordToPdfDocumentOptions` object of the `WordToPdfConverter.PdfDocumentOptions` property. The bookmarks, open action and attachment options are also available in the Excel, RTF and Markdown to PDF converters and the outline created from the headings in the RTF and Markdown to PDF converters.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-word-to-pdf-with-outline-open-action-and-attachments.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create the Outline from the Document Headings | 1 |
| `Sample2.cs` | Add Custom Bookmarks | 9 |
| `Sample3.cs` | Set the Open Action | 3 |
| `Sample4.cs` | Attach the Source Word Document | 8 |
| `Sample5.cs` | Code Sample - Convert Word to PDF with Outline, Open Action and Attachments | 54 |

## Create the Outline from the Document Headings (Sample1.cs)

```csharp
wordToPdfConverter.PdfDocumentOptions.GenerateDocumentOutline = true;
```

## Add Custom Bookmarks (Sample2.cs)

```csharp
// Bookmarks added to the outline after the ones created from the headings: a bookmark to
// a page location with a child bookmark and a bookmark opening a web address
PdfBookmark contentBookmark = wordToPdfConverter.PdfDocumentOptions.Bookmarks.Add(
    "Converted Word document", firstContentPage, PdfLinkPageLocation.FitWidth(0));
contentBookmark.Bold = true;
contentBookmark.Color = PdfColor.DarkBlue;
contentBookmark.Children.Add("Top of the first page, zoomed", firstContentPage, PdfLinkPageLocation.AtCoordinates(0, 0, 1.5f));

wordToPdfConverter.PdfDocumentOptions.Bookmarks.AddUrl("Library web site", "https://www.evopdf.com");
```

## Set the Open Action (Sample3.cs)

```csharp
// The action executed when the document is opened: go to the first page of the
// converted content, fit to the page width
wordToPdfConverter.PdfDocumentOptions.OpenAction = new PdfGoToPageAction(firstContentPage, PdfLinkPageLocation.FitWidth(0));
```

## Attach the Source Word Document (Sample4.cs)

```csharp
// Attach the source Word document to the generated PDF. The attachment appears in the
// Attachments panel of the PDF viewer
PdfFileAttachment attachment = PdfFileAttachment.FromBytes(inputWordBytes, "Source_Document.docx");
attachment.Description = "The Word document the PDF was generated from";
wordToPdfConverter.PdfDocumentOptions.AddFileAttachment(attachment);

// The panel shown by the viewer when the document is opened
wordToPdfConverter.PdfViewerPreferences.PageMode = ViewerPageMode.UseAttachments;
```

## Code Sample - Convert Word to PDF with Outline, Open Action and Attachments (Sample5.cs)

```csharp
// Use EVO PDF Namespace
using EvoPdf.Next;

public byte[] ConvertWordToPdfWithOutlineAndAttachments(byte[] inputWordBytes, string startPdfPath)
{
    // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
    // Licensing.LicenseKey = "your-license-key";

    // Create a Word to PDF converter object with default settings
    WordToPdfConverter wordToPdfConverter = new WordToPdfConverter();

    // The same bookmarks, open action and attachments options are available in the Excel, RTF
    // and Markdown to PDF converters

    // Create the outline of the PDF document from the headings of the Word document, with a
    // bookmark for each heading, nested by the heading level
    wordToPdfConverter.PdfDocumentOptions.GenerateDocumentOutline = true;

    // The pages of an existing PDF document are placed before the converted content. The
    // page numbers of the bookmarks and of the open action count these pages
    wordToPdfConverter.PdfDocumentOptions.AddStartPdf(startPdfPath);

    int firstContentPage = 1;
    using (PdfSplit startPdf = new PdfSplit(startPdfPath))
        firstContentPage += startPdf.PageCount;

    // Bookmarks added to the outline after the ones created from the headings: a bookmark to
    // a page location with a child bookmark and a bookmark opening a web address
    PdfBookmark contentBookmark = wordToPdfConverter.PdfDocumentOptions.Bookmarks.Add(
        "Converted Word document", firstContentPage, PdfLinkPageLocation.FitWidth(0));
    contentBookmark.Bold = true;
    contentBookmark.Color = PdfColor.DarkBlue;
    contentBookmark.Children.Add("Top of the first page, zoomed", firstContentPage, PdfLinkPageLocation.AtCoordinates(0, 0, 1.5f));

    wordToPdfConverter.PdfDocumentOptions.Bookmarks.AddUrl("Library web site", "https://www.evopdf.com");

    // The action executed when the document is opened: go to the first page of the
    // converted content, fit to the page width
    wordToPdfConverter.PdfDocumentOptions.OpenAction = new PdfGoToPageAction(firstContentPage, PdfLinkPageLocation.FitWidth(0));

    // Attach the source Word document to the generated PDF. The attachment appears in the
    // Attachments panel of the PDF viewer
    PdfFileAttachment attachment = PdfFileAttachment.FromBytes(inputWordBytes, "Source_Document.docx");
    attachment.Description = "The Word document the PDF was generated from";
    wordToPdfConverter.PdfDocumentOptions.AddFileAttachment(attachment);

    // The panel shown by the viewer when the document is opened: the outline or the attachments
    wordToPdfConverter.PdfViewerPreferences.PageMode = ViewerPageMode.UseOutlines;

    // The buffer to receive the generated PDF document
    byte[] outPdfBuffer = wordToPdfConverter.ConvertToPdf(inputWordBytes);

    return outPdfBuffer;
}
```
