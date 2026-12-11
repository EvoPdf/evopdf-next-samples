HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
converter.PdfDocumentOptions.PdfPageOrientation = PdfPageOrientation.Landscape;
converter.PdfDocumentOptions.TopMargin = 20;
converter.PdfSecurityOptions.UserPassword = "user";
byte[] pdf = converter.ConvertUrl("https://www.evopdf.com");
