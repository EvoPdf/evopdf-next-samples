pdfPrinter.PrintPage += (sender, e) =>
{
    // On Windows the first sheet is taken from another tray, for example a letterhead paper
    if (e.SheetNumber == 1 && capabilities.PaperSources.Length > 1)
        e.PaperSource = capabilities.PaperSources[1].Name;

    // Stop the job when it would need more than 200 sheet sides
    if (e.SheetCount > 200)
        e.Cancel = true;
};

try
{
    PdfPrinterResult result = await pdfPrinter.PrintAsync(pdfBytes, cancellationToken);
}
catch (OperationCanceledException)
{
    Console.WriteLine("The print job was cancelled");
}
