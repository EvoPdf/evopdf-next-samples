using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(1).MediaBox;

// Show and print only the part of the first page inside a border of 36 points
pdfEditor.SetPageBox(1, PdfPageBox.CropBox,
    new PdfRectangleF(36, 36, mediaBox.Width - 72, mediaBox.Height - 72));

// Remove the art box of the first page
pdfEditor.SetPageBox(1, PdfPageBox.ArtBox, null);

byte[] outPdfBuffer = pdfEditor.Save();
