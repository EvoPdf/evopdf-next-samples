using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- ExcelToMarkdown [arguments]
    public static class ExcelToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string xlsx = args.Length > 0 ? args[0] : SampleFiles.Input("Excel_Document.xlsx");

            var converter = new ExcelToMarkdownConverter();
            // All the worksheets, each one under a heading with its name
            converter.ConvertOnlyFirstWorksheet = false;
            converter.DisplayWorksheetTitle = true;

            string markdown = converter.ConvertToMarkdown(xlsx);
            File.WriteAllText(SampleFiles.Output("excel.md"), markdown);
            Console.WriteLine($"output/excel.md: {markdown.Length:N0} characters");
        }
    }
}
