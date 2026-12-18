try:
    text = PdfToTextConverter().convert_to_text(pdf)
except EvoPdfNextSourcePdfError:
    # the document is not a PDF or it cannot be opened
    raise
except EvoPdfNextClientError as error:
    print(error.code, error.http_status, error.detail, error.request_id)
