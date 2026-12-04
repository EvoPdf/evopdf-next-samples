using Microsoft.AspNetCore.Http;

namespace EvoPdf_Next_AspNetDemo.Models.Word_to_PDF
{
    public class Word_to_Markdown_ViewModel
    {
        public string WordFileUrl { get; set; }
        public IFormFile WordFile { get; set; }

        public string OpenPassword { get; set; } = string.Empty;

        public string ImageMode { get; set; } = "None";
    }
}