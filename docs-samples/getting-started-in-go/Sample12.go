text, err := evopdfnext.NewPdfToTextConverter().ConvertToText(pdf)
var serviceError *evopdfnext.ServiceError
switch {
case errors.Is(err, evopdfnext.ErrSourcePdf):
    // the document is not a PDF or it cannot be opened
case errors.As(err, &serviceError):
    fmt.Println(serviceError.Code, serviceError.HTTPStatus,
        serviceError.Detail, serviceError.RequestID)
}
