List<PdfTextMatch> personalData = await pdfRedactor.FindPersonalDataAsync(PdfPersonalDataTypes.All, cancellationToken);
foreach (PdfTextMatch match in personalData)
    Console.WriteLine("Page {0}, {1}: {2}", match.PageNumber, match.PersonalDataType, match.Text);

List<PdfTextMatch> names = await pdfRedactor.FindTextAsync("Jane Smith", false, true, cancellationToken);
foreach (PdfTextMatch match in names)
    pdfRedactor.AddRedaction(match);
