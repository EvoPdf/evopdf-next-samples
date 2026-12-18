PdfStandardConversionResult result = converter.Result;

Console.WriteLine("Converted to {0}", result.PdfStandard);
Console.WriteLine("Fonts embedded: {0}", string.Join(", ", result.FontsEmbedded));
Console.WriteLine("Attached files removed: {0}", string.Join(", ", result.AttachmentsRemoved));

if (result.HasRemainingIssues)
{
    // The document is returned, but it does not fully conform to the standard
    foreach (string issue in result.RemainingIssues)
        Console.WriteLine("Remaining issue: {0}", issue);
}
