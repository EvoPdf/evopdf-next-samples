try {
    String text = new PdfToTextConverter().convertToText(pdf);
} catch (EvoPdfNextSourcePdfException e) {
    // the document is not a PDF or it cannot be opened
} catch (EvoPdfNextClientException e) {
    System.err.println(e.getCode() + " " + e.getHttpStatus()
        + " " + e.getDetail() + " " + e.getRequestId());
}
