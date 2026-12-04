using Microsoft.AspNetCore.Http;

namespace EvoPdf_Next_AspNetDemo.Models.Tag_PDF
{
    public class Auto_Tag_PDF_ViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string Password { get; set; } = string.Empty;

        public string PdfStandard { get; set; } = "PdfUa1";
        public string Language { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ImageAlternativeText { get; set; } = string.Empty;

        public bool ImagesAsArtifacts { get; set; } = false;
        public bool DrawingsAsFigures { get; set; } = false;
        public bool FirstTableRowIsHeader { get; set; } = true;
        public bool AddBookmarks { get; set; } = true;
        public bool KeepStandardFonts { get; set; } = false;
        public bool ReplaceExistingTags { get; set; } = false;
    }
}