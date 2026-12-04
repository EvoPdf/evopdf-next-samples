using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- TaggedPdfToMarkdown [arguments]
    public static class TaggedPdfToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            byte[] taggedPdf;
            if (args.Length > 0)
            {
                // A tagged PDF document, such as a PDF/UA document
                taggedPdf = File.ReadAllBytes(args[0]);
            }
            else
            {
                // Tag the sample report, which has no tags
                using var tagger = new PdfTagger(SampleFiles.Input("Untagged_Report.pdf"));
                tagger.AutoTag();
                taggedPdf = tagger.Save();
            }

            var converter = new TaggedPdfToMarkdownConverter();
            string markdown = converter.ConvertToMarkdown(taggedPdf);

            // False for a document without tags, which is written as paragraphs of text
            Console.WriteLine($"Tags used: {converter.DocumentStructureUsed}");
            File.WriteAllText(SampleFiles.Output("tagged.md"), markdown);
            Console.WriteLine($"output/tagged.md: {markdown.Length:N0} characters");
        }
    }
}
