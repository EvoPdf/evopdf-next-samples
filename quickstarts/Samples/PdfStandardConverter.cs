using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfStandardConverter [pdf file]
    public static class PdfStandardConverter_PdfA
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the output is watermarked (demo mode).
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string pdfFile = args.Length > 0 ? args[0] : SampleFiles.Input("PDF_Document.pdf");

            var converter = new PdfStandardConverter();

            // PDF/A-2b is the default; PDF/A-3b also keeps the files attached to the document
            converter.PdfStandard = PdfStandard.PdfA2b;

            byte[] archivePdf = converter.Convert(File.ReadAllBytes(pdfFile), null);
            File.WriteAllBytes(SampleFiles.Output("archive.pdf"), archivePdf);

            PdfStandardConversionResult result = converter.Result;
            Console.WriteLine($"output/archive.pdf written as {result.PdfStandard}; fonts embedded: {result.FontsEmbedded.Length}");

            // the document is returned even when something could not be brought to the standard
            foreach (string issue in result.RemainingIssues)
                Console.WriteLine("remaining issue: " + issue);
        }
    }
}
