# DinkToPdf code on EvoPdf Next: the adapter file

`DinkToPdfAdapter.cs` declares the classes of [DinkToPdf](https://www.nuget.org/packages/DinkToPdf) (`SynchronizedConverter`, `PdfTools`, `HtmlToPdfDocument`, `GlobalSettings`, `ObjectSettings` and the others) and runs every conversion with EvoPdf Next. A project that uses DinkToPdf, or [Haukcode.WkHtmlToPdfDotNet](https://www.nuget.org/packages/Haukcode.WkHtmlToPdfDotNet), keeps its code, drops wkhtmltopdf and gets a current Chromium engine. It is one source file, not a package: you add it to the project and can change it.

| File | What it is |
|---|---|
| [`DinkToPdfAdapter.cs`](DinkToPdfAdapter.cs) | The adapter. The comment at its top lists what differs from DinkToPdf |
| [`Program.cs`](Program.cs) | DinkToPdf code, unchanged: an invoice with a header and a footer, and a page from a URL |
| [`DinkToPdfSample.csproj`](DinkToPdfSample.csproj) | A .NET 10 console project that builds the two files |

## Use it in a DinkToPdf project

Remove the DinkToPdf package and add the EvoPdf Next package of your platform (`EvoPdf.Next.Windows`, `EvoPdf.Next.Linux`, `EvoPdf.Next.MacOS`, their `.Arm64` variants, or `EvoPdf.Next` for all the platforms):

```shell
dotnet remove package DinkToPdf
dotnet add package EvoPdf.Next.Windows
```

Copy `DinkToPdfAdapter.cs` into the project. Delete the native `libwkhtmltox` files and the code that loads them. A start-up like this one

```csharp
// the native wkhtmltopdf library, loaded from a file deployed with the application
var context = new CustomAssemblyLoadContext();
context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
```

becomes

```csharp
EvoPdf.Next.Licensing.LicenseKey = "your-license-key";

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
```

The code that creates the documents does not change:

```csharp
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
            HtmlContent = html,
            WebSettings = { DefaultEncoding = "utf-8" },
            HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
            FooterSettings = { FontName = "Arial", FontSize = 9, Center = "Invoice 1042" }
        }
    }
};

byte[] pdf = converter.Convert(doc);
```

## Haukcode.WkHtmlToPdfDotNet

The same file serves WkHtmlToPdfDotNet code. Define the `WKHTMLTOPDFDOTNET` symbol and the classes are declared in the `WkHtmlToPdfDotNet` and `WkHtmlToPdfDotNet.Contracts` namespaces:

```xml
<PropertyGroup>
  <DefineConstants>$(DefineConstants);WKHTMLTOPDFDOTNET</DefineConstants>
</PropertyGroup>
```

## How the settings are applied

| DinkToPdf | EvoPdf Next | Note |
|---|---|---|
| `GlobalSettings.PaperSize`, `Orientation`, width of `ViewportSize` | `FitBrowserWindowToPage(pageSize, orientation, windowWidth)` | A4, portrait and a 1024 pixel window when not set |
| `GlobalSettings.Margins` | `PdfDocumentOptions.LeftMargin`, `RightMargin`, `TopMargin`, `BottomMargin` | converted to points; 10 mm for a margin that is not set |
| `GlobalSettings.DocumentTitle` | `PdfDocumentInfo.Title` |  |
| `GlobalSettings.Outline`, `OutlineDepth`, `ObjectSettings.IncludeInOutline` | `PdfDocumentOptions.GenerateDocumentOutline`, `OutlineHeadingSelectors` | bookmarks from the headings |
| `GlobalSettings.PageOffset` | `PageNumberOffset` and `TotalPagesOffset` of the header and footer |  |
| `GlobalSettings.Out` | the PDF is written to the file | `Convert` returns an empty array |
| `ObjectSettings.HtmlContent` | `ConvertHtml` |  |
| `ObjectSettings.Page` | `ConvertUrl` | a URL or the path of a file |
| `ObjectSettings.ProduceForms` | `PdfDocumentOptions.GeneratePdfFormFields` |  |
| `WebSettings.Background` | `PdfDocumentOptions.PrintBackgrounds` |  |
| `WebSettings.PrintMediaType` | `MediaType` | `"print"` when true, otherwise `"screen"` |
| `WebSettings.EnableJavascript` | `JavaScriptEnabled` |  |
| `LoadSettings.JSDelay` | `ConversionDelay` | milliseconds become seconds, rounded up |
| `LoadSettings.ZoomFactor` | `HtmlViewerZoom` | 1.5 becomes 150 |
| `LoadSettings.Username`, `Password` | `AuthenticationOptions` |  |
| `LoadSettings.CustomHeaders`, `RepeatCustomHeaders` | `HttpRequestHeaders`, `PersistentHttpRequestHeaders` |  |
| `LoadSettings.Cookies` | `HttpRequestCookies` |  |
| `LoadSettings.Post` (WkHtmlToPdfDotNet) | `HttpPostFields` |  |
| `LoadSettings.BlockLocalFileAccess` | `LocalFilesEnabled` | set to false |
| `HeaderSettings`, `FooterSettings` | `PdfDocumentOptions.PdfHtmlHeader.Html`, `PdfHtmlFooter.Html` | HTML built from `Left`, `Center`, `Right`, `FontName`, `FontSize`, `Line`, `Spacing` |
| `HeaderSettings.HtmUrl`, `FooterSettings.HtmUrl` (`HtmlUrl` in WkHtmlToPdfDotNet) | `HtmlSourceUrl` of the header and footer |  |
| several `ObjectSettings` | `PdfMerge` | one conversion for each object |

## What is not the same

- The HTML is rendered by Chromium, not by the Qt WebKit engine of wkhtmltopdf. A page adjusted for wkhtmltopdf can break lines and pages at other places; modern CSS and JavaScript work.
- The header and the footer are HTML. `[page]`, `[toPage]`, `[frompage]`, `[date]`, `[isodate]`, `[time]`, `[title]`, `[doctitle]`, `[webpage]`, `[sitepage]` and `[sitepages]` are replaced; `[section]` and `[subsection]` become empty. A header loaded from a page with `HtmUrl` writes `{page_number}` and `{total_pages}`, because no values are sent in the query string.
- A document with several `ObjectSettings` is converted object by object and merged, and the page numbers of headers and footers start again with each object.
- A failed conversion throws the exception of the library after the `Error` and `Finished` events. `PhaseChanged`, `ProgressChanged` and `Warning` are declared and never raised.
- `SynchronizedConverter` does not queue the conversions; they can run at the same time.

These settings are accepted and have no effect:

| Class | Settings |
|---|---|
| `GlobalSettings` | `ColorMode`, `UseCompression`, `DPI`, `ImageDPI`, `ImageQuality`, `Copies`, `Collate`, `DumpOutline`, `CookieJar`, the height of `ViewportSize` |
| `ObjectSettings` | `UseExternalLinks`, `UseLocalLinks`, `PagesCount`, `Encoding` |
| `WebSettings` | `LoadImages`, `EnableIntelligentShrinking`, `MinimumFontSize`, `DefaultEncoding`, `UserStyleSheet`, `enablePlugins` |
| `LoadSettings` | `StopSlowScript`, `DebugJavascript`, `LoadErrorHandling`, `Proxy` |

## Run the sample

```shell
dotnet run
dotnet run -- https://www.example.com
```

The first command writes `invoice.pdf`; with a URL it also writes `page.pdf`, a Letter page in landscape. Without a license key the PDF has the evaluation mark.

## Next step

The adapter is a way to switch the engine without touching the code. New code is shorter with the API of the library: the [DinkToPdf migration guide](https://www.evopdf.com/dinktopdf-alternative-dotnet) shows each DinkToPdf setting next to its EvoPdf Next call, and the [wkhtmltopdf guide](https://www.evopdf.com/wkhtmltopdf-alternative-dotnet) covers the command line options. The API is described in the [EvoPdf Next documentation](https://www.evopdf.com/help/evopdf-next-dotnet/).
