using Microsoft.AspNetCore.Http;

namespace EvoPdf_Next_AspNetDemo.Models.PDF_Editor
{
    public class Convert_PDF_to_PDFA_ViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string Password { get; set; } = string.Empty;

        public string PdfStandard { get; set; } = "PdfA2b";
        public string Output { get; set; } = "Pdf";
    }
}
