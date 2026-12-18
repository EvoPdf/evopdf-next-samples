using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfRedactor.TextLines [pdf file] [page number]
    public static class PdfRedactor_TextLines
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the output is watermarked (demo mode).
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string pdfFile = args.Length > 0 ? args[0] : SampleFiles.Input("PDF_Document.pdf");
            int pageNumber = args.Length > 1 ? int.Parse(args[1]) : 1;

            using var redactor = new PdfRedactor(File.ReadAllBytes(pdfFile), null);

            // the lines of the page in reading order; the positions are in points from the top left corner of the page
            int count = 0;
            foreach (PdfTextLine line in redactor.GetTextLines(pageNumber))
            {
                count++;
                if (count <= 10)
                    Console.WriteLine($"{line.Text}  [x {line.Bounds.X:0.#}, y {line.Bounds.Y:0.#}, {line.Words.Count} words]");
            }

            Console.WriteLine($"{count} lines of text on page {pageNumber} of {redactor.PageCount}");
        }
    }
}
