try {
    $text = (new PdfToTextConverter())->convertToText($pdf);
} catch (EvoPdfNextSourcePdfException $error) {
    // the document is not a PDF or it cannot be opened
    throw $error;
} catch (EvoPdfNextClientException $error) {
    echo $error->getErrorCode(), ' ', $error->getHttpStatus(), ' ',
        $error->getDetail(), ' ', $error->getRequestId();
}
