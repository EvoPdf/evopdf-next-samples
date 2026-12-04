using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- RtfToMarkdown [arguments]
    public static class RtfToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string rtf = args.Length > 0 ? args[0] : SampleFiles.Input("RTF_Document.rtf");

            var converter = new RtfToMarkdownConverter();
            string markdown = converter.ConvertFileToMarkdown(rtf);
            File.WriteAllText(SampleFiles.Output("rtf.md"), markdown);
            Console.WriteLine($"output/rtf.md: {markdown.Length:N0} characters");
        }
    }
}
