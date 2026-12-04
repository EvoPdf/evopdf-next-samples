namespace EvoPdf_Next_AspNetDemo.Models.HTML_to_Markdown
{
    public class HTML_to_Markdown_ViewModel
    {
        public string HtmlPageSource { get; set; } = "Url";
        public string Url { get; set; } = "http://www.evopdf.com";
        public string HtmlString { get; set; } = "Enter the <b>HTML String to Convert</b> and optionally set a <b>Base URL</b> if the HTML string references external resources by relative URLs";
        public string BaseUrl { get; set; } = "";

        public int HtmlViewerWidth { get; set; } = 1024;
        public bool IncludeLinks { get; set; } = true;
        public string ImageMode { get; set; } = "Link";

        public int NavigationTimeout { get; set; } = 120;
        public int? ConversionDelay { get; set; } = 0;
    }
}