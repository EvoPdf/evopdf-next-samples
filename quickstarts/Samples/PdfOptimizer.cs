using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfOptimizer [pdf file]
    public static class PdfOptimizer_Reduce
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the output is watermarked (demo mode).
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string pdfFile = args.Length > 0 ? args[0] : SampleFiles.Input("PDF_Document.pdf");

            var optimizer = new PdfOptimizer();

            // also remove the page thumbnails and the private data of the applications that made the document
            optimizer.RemovePrivateData = true;

            byte[] optimizedPdf = optimizer.Optimize(File.ReadAllBytes(pdfFile), null);
            File.WriteAllBytes(SampleFiles.Output("optimized.pdf"), optimizedPdf);

            PdfOptimizationResult result = optimizer.Result;
            Console.WriteLine($"output/optimized.pdf written: {result.OriginalSize} bytes before, {result.OptimizedSize} bytes after, " +
                $"{result.DuplicatesMerged} duplicates merged, {result.StreamsCompressed} streams compressed");
        }
    }
}
