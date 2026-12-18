using EvoPdf.Next.Samples;

// One project for all quickstarts: the NuGet package copies the native runtimes (hundreds of MB per platform)
// into the output folder of every project that references it, so one shared project keeps the build small.
// Usage: dotnet run --project Quickstarts_<Platform>.csproj -- <SampleName> [input]   or   Quickstarts.exe <SampleName> [input]

var samples = new Dictionary<string, Action<string[]>>(StringComparer.OrdinalIgnoreCase)
{
    ["ExcelToMarkdown"] = ExcelToMarkdown.Run,
    ["ExcelToPdf"] = ExcelToPdf.Run,
    ["HtmlToImage"] = HtmlToImage.Run,
    ["HtmlToMarkdown"] = HtmlToMarkdown.Run,
    ["HtmlToPdf.Basic"] = HtmlToPdf_Basic.Run,
    ["HtmlToPdf.DigitalSignature"] = HtmlToPdf_DigitalSignature.Run,
    ["HtmlToPdf.DynamicContent"] = HtmlToPdf_DynamicContent.Run,
    ["HtmlToPdf.ElectronicInvoice"] = HtmlToPdf_ElectronicInvoice.Run,
    ["HtmlToPdf.HeadersFooters"] = HtmlToPdf_HeadersFooters.Run,
    ["HtmlToPdf.PageSetup"] = HtmlToPdf_PageSetup.Run,
    ["HtmlToPdf.Parallel"] = HtmlToPdf_Parallel.Run,
    ["HtmlToPdf.RenderingModes"] = HtmlToPdf_RenderingModes.Run,
    ["HtmlToPdf.Security"] = HtmlToPdf_Security.Run,
    ["HtmlToPdf.Standards"] = HtmlToPdf_Standards.Run,
    ["MarkdownToPdf"] = MarkdownToPdf.Run,
    ["PdfDocument.MultipleHtml"] = PdfDocument_MultipleHtml.Run,
    ["PdfEditor.EditPages"] = PdfEditor_EditPages.Run,
    ["PdfEditor.FillForm"] = PdfEditor_FillForm.Run,
    ["PdfEditor.SignatureFields"] = PdfEditor_SignatureFields.Run,
    ["PdfEditor.Stamp"] = PdfEditor_Stamp.Run,
    ["PdfMerge.PageRanges"] = PdfMerge_PageRanges.Run,
    ["PdfProcessor.ExtractImages"] = PdfProcessor_ExtractImages.Run,
    ["PdfProcessor.FindText"] = PdfProcessor_FindText.Run,
    ["PdfProcessor.PdfToImage"] = PdfProcessor_PdfToImage.Run,
    ["PdfProcessor.PdfToMarkdown"] = PdfProcessor_PdfToMarkdown.Run,
    ["PdfProcessor.PdfToText"] = PdfProcessor_PdfToText.Run,
    ["PdfRedactor.Redact"] = PdfRedactor_Redact.Run,
    ["PdfSplit"] = PdfSplit_Pages.Run,
    ["PdfTagger.AutoTag"] = PdfTagger_AutoTag.Run,
    ["RtfToMarkdown"] = RtfToMarkdown.Run,
    ["RtfToPdf"] = RtfToPdf.Run,
    ["TaggedPdfToMarkdown"] = TaggedPdfToMarkdown.Run,
    ["WordToMarkdown"] = WordToMarkdown.Run,
    ["WordToPdf"] = WordToPdf.Run,
    ["PdfOptimizer"] = PdfOptimizer_Reduce.Run,
    ["PdfStandardConverter"] = PdfStandardConverter_PdfA.Run,
    ["PdfEditor.ReadDetails"] = PdfEditor_ReadDetails.Run,
    ["PdfRedactor.TextLines"] = PdfRedactor_TextLines.Run,
    ["PdfProcessor.Printers"] = PdfProcessor_Printers.Run,
};

if (args.Length == 0 || !samples.TryGetValue(args[0], out Action<string[]>? run))
{
    Console.WriteLine("EvoPdf Next quickstarts. Pass the name of a sample, optionally followed by its input:");
    Console.WriteLine();
    Console.WriteLine("  from the project folder:   dotnet run --project Quickstarts_Windows.csproj -- HtmlToPdf.Basic https://www.evopdf.com");
    Console.WriteLine("                             (Quickstarts_Linux.csproj, Quickstarts_MacOS.csproj, ... for other platforms)");
    Console.WriteLine("  from the build output:     Quickstarts.exe ExcelToPdf            (uses Files\\Excel_Document.xlsx)");
    Console.WriteLine("                             Quickstarts.exe ExcelToPdf my.xlsx    (your own file)");
    Console.WriteLine();
    Console.WriteLine("Results are written to the output folder next to the executable. Samples:");
    foreach (string name in samples.Keys)
        Console.WriteLine("  " + name);
    return;
}

run(args.Skip(1).ToArray());
