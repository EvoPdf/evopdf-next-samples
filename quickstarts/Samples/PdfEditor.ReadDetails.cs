using EvoPdf.Next;

namespace EvoPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- PdfEditor.ReadDetails [pdf file]
    public static class PdfEditor_ReadDetails
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the output is watermarked (demo mode).
            string? licenseKey = Environment.GetEnvironmentVariable("EVOPDF_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string pdfFile = args.Length > 0 ? args[0] : SampleFiles.Input("PDF_Document.pdf");

            using var editor = new PdfEditor(File.ReadAllBytes(pdfFile), null);

            // the digital signatures and the document time stamps, in the order they were added
            PdfSignatureDetails[] signatures = editor.GetSignatures();
            Console.WriteLine($"{signatures.Length} signatures");
            foreach (PdfSignatureDetails signature in signatures)
                Console.WriteLine($"  {signature.FieldName}: {signature.SignerName}, intact: {signature.IsIntact}, covers the whole document: {signature.CoversWholeDocument}");

            // the attached files: those of the Attachments panel and those attached to pages as icons
            PdfEmbeddedFile[] files = editor.GetEmbeddedFiles();
            Console.WriteLine($"{files.Length} attached files");
            foreach (PdfEmbeddedFile file in files)
                Console.WriteLine($"  {file.FileName} ({file.MimeType})");

            // the annotations of each page: notes, links, text marks and drawings
            for (int pageNumber = 1; pageNumber <= editor.PageCount; pageNumber++)
            {
                PdfAnnotationInfo[] annotations = editor.GetAnnotations(pageNumber);
                Console.WriteLine($"page {pageNumber}: {annotations.Length} annotations");
                foreach (PdfAnnotationInfo annotation in annotations)
                    Console.WriteLine($"  {annotation.Type}: {annotation.Contents}");
            }
        }
    }
}
