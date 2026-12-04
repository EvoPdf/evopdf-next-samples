using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- WordToMarkdown [arguments]
    public static class WordToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string docx = args.Length > 0 ? args[0] : SampleFiles.Input("Word_Document.docx");

            var converter = new WordToMarkdownConverter();
            // Save the pictures as files in a folder next to the Markdown file; Embed writes them in the text
            converter.ImageMode = WordToMarkdownImageMode.File;
            converter.ImagesFolder = SampleFiles.Output("word_images");
            converter.ImagesLinkPath = "word_images";

            // The Markdown text is written to a file encoded as UTF-8
            converter.ConvertToMarkdownFile(docx, SampleFiles.Output("word.md"));
            Console.WriteLine("output/word.md written");
        }
    }
}
