# Convert Multiple HTML to a Single PDF

EvoPdf Next renders several HTML documents one after the other in the same PDF document with the `PdfDocument.AddHtml(PdfHtmlElement)` method of the `PdfDocument` class. Each `PdfHtmlElement` starts at the position given by its `PdfHtmlElement.Y` property in the current page and continues on as many new pages as it needs, so the second document can continue on the page where the first one ends, at the bottom of the `PdfContentRenderInfo.LastPageRectangle` reported for the first one, or start on a new page added with `PdfDocument.AddPage(PdfPageSize, PdfPageOrientation)`. A new page is the usual choice: a document whose background covers its pages to the bottom would otherwise share its last page with the next one. The page size, the orientation and the margins of the document apply to all the documents; the HTML to PDF converter of each element, exposed by `PdfHtmlElement.Converter`, keeps its other options.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/merge-multiple-html-to-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Convert Multiple HTML to a Single PDF | 264 |
