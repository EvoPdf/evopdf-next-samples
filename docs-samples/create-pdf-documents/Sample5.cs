// A page of 210 x 99 mm, converted to points
const float pointsPerMillimeter = 72f / 25.4f;
PdfPageSize customSize = new PdfPageSize(210 * pointsPerMillimeter, 99 * pointsPerMillimeter);

pdfDocument.AddPage(customSize, PdfPageOrientation.Portrait);
Console.WriteLine("Page size: {0} x {1} points", customSize.WidthF, customSize.HeightF);
