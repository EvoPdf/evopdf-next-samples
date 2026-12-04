using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToMarkdown [arguments]
    public static class HtmlToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string url = args.Length > 0 ? args[0] : "https://www.evopdf.com";

            var converter = new HtmlToMarkdownConverter();
            // The images are written with their alternative text and URL by default; None, KeepSource and Embed are the other modes
            converter.ImageMode = MarkdownImageMode.Link;
            string markdown = converter.ConvertUrl(url);
            File.WriteAllText(SampleFiles.Output("url.md"), markdown);
            Console.WriteLine($"output/url.md: {markdown.Length:N0} characters");

            // Converter instances are not reusable: create a new one for every conversion.
            // HTML string; the base URL resolves the relative links and images
            converter = new HtmlToMarkdownConverter();
            // Convert only the article and leave its navigation out
            converter.ConvertedElementsSelector = "article";
            converter.ExcludedElementsSelector = "nav";
            string html = "<html><body><nav>Home</nav><article><h1>Hello from EvoPdf Next</h1><nav>Section links</nav>"
                + "<p>A paragraph with a <a href=\"/evopdf-next-dotnet\">link</a>.</p><ul><li>First item</li><li>Second item</li></ul>"
                + "<table><tr><th>Name</th><th>Value</th></tr><tr><td>Pages</td><td>12</td></tr></table></article></body></html>";
            markdown = converter.ConvertHtml(html, "https://www.evopdf.com");
            File.WriteAllText(SampleFiles.Output("string.md"), markdown);
            Console.WriteLine($"output/string.md: {markdown.Length:N0} characters");
        }
    }
}
