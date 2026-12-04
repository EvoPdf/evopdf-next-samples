using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfTagger.AutoTag [arguments]
    public static class PdfTagger_AutoTag
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the library runs in demo mode.
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string pdfFile = args.Length > 0 ? args[0] : SampleFiles.Input("Untagged_Report.pdf");

            using var tagger = new PdfTagger(pdfFile);
            Console.WriteLine($"{tagger.PageCount} pages loaded, already tagged: {tagger.IsTagged}");

            tagger.PdfStandard = PdfStandard.PdfUa1;   // or PdfStandard.PdfUa2
            // Tag the charts and the diagrams as figures and give each figure its own alternative text
            tagger.DrawingsAsFigures = true;
            tagger.ImageAlternativeTextProvider = figure =>
                (figure.IsDrawing ? "Chart" : "Image") + " on page " + figure.PageNumber;

            // Find the structure of the document and tag its content
            tagger.AutoTag();

            PdfTaggingResult result = tagger.Result;
            Console.WriteLine($"Headings: {result.Headings}, paragraphs: {result.Paragraphs}, lists: {result.Lists}, tables: {result.Tables}, "
                + $"figures: {result.Images.Length}, links: {result.Links}, bookmarks added: {result.Bookmarks}");
            foreach (PdfTaggedImage figure in result.Images)
                Console.WriteLine($"  figure on page {figure.PageNumber}: {figure.AlternativeText}");

            tagger.SaveToFile(SampleFiles.Output("tagged.pdf"));
            // The title and the language written in the saved document
            Console.WriteLine($"output/tagged.pdf written, title: {tagger.Result.Title}, language: {tagger.Result.Language}");
        }
    }
}
