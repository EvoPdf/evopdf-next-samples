HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.getPdfDocumentOptions().setPdfPageSize(PdfPageSize.A4);
converter.getPdfDocumentOptions().setPdfPageOrientation(PdfPageOrientation.Landscape);
converter.getPdfDocumentOptions().setTopMargin(20);
converter.getPdfSecurityOptions().setUserPassword("user");
byte[] pdf = converter.convertUrl("https://www.evopdf.com");
