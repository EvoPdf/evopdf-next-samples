using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfProcessor.Printers
    public static class PdfProcessor_Printers
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the printed pages carry an evaluation notice (demo mode).
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            // the printers the application can use; on Linux and macOS these are the printers of the CUPS printing system
            foreach (PdfPrinterInfo printer in PdfPrinter.GetPrinters())
                Console.WriteLine($"{printer.Name}{(printer.IsDefault ? " (default)" : "")}");

            string? defaultPrinter = PdfPrinter.GetDefaultPrinterName();
            if (defaultPrinter == null)
            {
                Console.WriteLine("no default printer");
                return;
            }

            // what the default printer can do; nothing is printed by this sample
            PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(defaultPrinter);
            Console.WriteLine($"{defaultPrinter}: {capabilities.PaperSizes.Length} paper sizes, {capabilities.PaperSources.Length} paper sources, " +
                $"both sides: {capabilities.DuplexSupported}, color: {capabilities.ColorSupported}");
        }
    }
}
