using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfProcessor.PdfToMarkdown [arguments]
    public static class PdfProcessor_PdfToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string pdfFile = args.Length > 0 ? args[0] : SampleFiles.Input("PDF_Document.pdf");

            var converter = new PdfToMarkdownConverter();
            // Tables, links and the removal of the page headers and footers are enabled by default
            converter.DetectTables = true;
            converter.RemoveHeadersAndFooters = true;
            // Save the images as PNG files in a folder; the Markdown text links to them
            converter.ImageMode = PdfToMarkdownImageMode.File;
            converter.ImagesFolder = SampleFiles.Output("pdf_images");
            converter.ImagesLinkPath = "pdf_images";

            string markdown = converter.ConvertToMarkdown(pdfFile);     // all pages; overloads take (startPage[, endPage])
            File.WriteAllText(SampleFiles.Output("pdf.md"), markdown);
            Console.WriteLine($"output/pdf.md: {markdown.Length:N0} characters");
        }
    }
}
