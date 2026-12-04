using Microsoft.AspNetCore.Http;

namespace EvoPdf_Next_AspNetDemo.Models.PDF_to_Markdown
{
    public class PDF_to_Markdown_ViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string UserPassword { get; set; } = string.Empty;
        public string OwnerPassword { get; set; } = string.Empty;

        public int StartPageNumber { get; set; } = 1;
        public int? EndPageNumber { get; set; } = null;

        public bool DetectTables { get; set; } = true;
        public bool IncludeLinks { get; set; } = true;
        public bool RemoveHeadersAndFooters { get; set; } = true;
        public string ImageMode { get; set; } = "None";
    }
}