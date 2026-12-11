const converter = new HtmlToPdfConverter();
converter.pdfDocumentOptions.pdfPageSize = PdfPageSize.A4;
converter.pdfDocumentOptions.pdfPageOrientation = "Landscape";
converter.pdfDocumentOptions.topMargin = 20;
converter.pdfSecurityOptions.userPassword = "user";
const pdf = await converter.convertUrl("https://www.evopdf.com");
