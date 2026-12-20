// DinkToPdf code, unchanged. The classes come from DinkToPdfAdapter.cs and the PDF is created by EvoPdf Next.
using DinkToPdf;
using DinkToPdf.Contracts;

// EvoPdf.Next.Licensing.LicenseKey = "your-license-key";

// the registration a DinkToPdf application has at start-up
IConverter converter = new SynchronizedConverter(new PdfTools());

var doc = new HtmlToPdfDocument
{
    GlobalSettings = {
        ColorMode = ColorMode.Color,
        Orientation = Orientation.Portrait,
        PaperSize = PaperKind.A4,
        Margins = new MarginSettings { Top = 20, Bottom = 20, Left = 15, Right = 15 },
        DocumentTitle = "Invoice 1042"
    },
    Objects = {
        new ObjectSettings {
            PagesCount = true,
            HtmlContent = InvoiceHtml(),
            WebSettings = { DefaultEncoding = "utf-8" },
            HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
            FooterSettings = { FontName = "Arial", FontSize = 9, Center = "Invoice 1042" }
        }
    }
};

byte[] pdf = converter.Convert(doc);
File.WriteAllBytes("invoice.pdf", pdf);
Console.WriteLine("invoice.pdf: " + pdf.Length + " bytes");

// a page from a URL, when one is given in the command line
if (args.Length > 0)
{
    var page = new HtmlToPdfDocument
    {
        GlobalSettings = { PaperSize = PaperKind.Letter, Orientation = Orientation.Landscape },
        Objects = {
            new ObjectSettings {
                Page = args[0],
                LoadSettings = { JSDelay = 2000 },
                WebSettings = { PrintMediaType = true }
            }
        }
    };
    byte[] pagePdf = converter.Convert(page);
    File.WriteAllBytes("page.pdf", pagePdf);
    Console.WriteLine("page.pdf: " + pagePdf.Length + " bytes");
}

// an invoice of a few pages
static string InvoiceHtml()
{
    var html = new System.Text.StringBuilder();
    html.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Invoice 1042</title><style>");
    html.Append("body{font-family:Arial,sans-serif;font-size:14px;margin:0}h1{font-size:24px}");
    html.Append("table{width:100%;border-collapse:collapse}th,td{border-bottom:1px solid #ccc;padding:6px;text-align:left}");
    html.Append("thead{display:table-header-group}tr{page-break-inside:avoid}.total td{font-weight:bold}");
    html.Append("</style></head><body><h1>Invoice 1042</h1><p>Northwind Traders, 12 March 2026</p>");
    html.Append("<table><thead><tr><th>Item</th><th>Quantity</th><th>Price</th></tr></thead><tbody>");
    for (int i = 1; i <= 70; i++)
        html.Append("<tr><td>Article number " + i + "</td><td>" + (i % 5 + 1) + "</td><td>" + (i * 3) + ".00</td></tr>");
    html.Append("<tr class=\"total\"><td>Total</td><td></td><td>7455.00</td></tr></tbody></table></body></html>");
    return html.ToString();
}
