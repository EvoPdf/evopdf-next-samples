using Microsoft.AspNetCore.Http;

namespace EvoPdf_Next_AspNetDemo.Models.PDF_Editor
{
    public class Reduce_PDF_File_Size_ViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string Password { get; set; } = string.Empty;

        public bool CompressObjects { get; set; } = true;
        public bool CompressStreams { get; set; } = true;
        public bool MergeDuplicates { get; set; } = true;
        public bool RemovePrivateData { get; set; } = false;
        public string Output { get; set; } = "Pdf";
    }
}
