# Set the Page Boxes of Existing PDF

A PDF page has up to five boxes that describe its areas. The `PdfEditor` class sets or removes a box of a page of an existing document with `PdfEditor.SetPageBox(Int32, PdfPageBox, PdfRectangleF)`, for example the crop box to show and print only a part of the page, or the trim and bleed boxes required by a print shop. The content of the page is not changed.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/set-pdf-page-boxes.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set the Crop Box and Remove the Art Box | 12 |
| `Sample2.cs` | Code Sample - Set the Boxes of the Pages for Printing | 40 |
