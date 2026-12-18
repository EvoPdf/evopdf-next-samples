try {
    const text = await new PdfToTextConverter().convertToText(pdf);
} catch (error) {
    if (error instanceof EvoPdfNextSourcePdfError) {
        // the document is not a PDF or it cannot be opened
    } else if (error instanceof EvoPdfNextClientError) {
        console.error(error.code, error.httpStatus, error.detail, error.requestId);
    } else {
        throw error;
    }
}
