// DinkToPdfAdapter.cs
//
// The DinkToPdf class names over EvoPdf Next: add this file to a project that uses DinkToPdf, remove the
// DinkToPdf package and the native wkhtmltopdf library, reference a EvoPdf Next package for your platform
// and the existing code compiles as it is. Every conversion is done by EvoPdf Next.
//
// For Haukcode.WkHtmlToPdfDotNet code define the WKHTMLTOPDFDOTNET compilation symbol: the same classes
// are then declared in the WkHtmlToPdfDotNet namespaces.
//
// The license key is set once, at start-up: EvoPdf.Next.Licensing.LicenseKey = "your-license-key";
//
// What is not the same as with DinkToPdf:
//
//  - The page is rendered by a current Chromium engine, not by the Qt WebKit of wkhtmltopdf, so a page that
//    was adjusted for wkhtmltopdf can break lines and pages at other places. Modern CSS and JavaScript work.
//  - HeaderSettings and FooterSettings are drawn as HTML built from Left, Center, Right, FontName, FontSize,
//    Line and Spacing. [page], [toPage], [frompage], [date], [isodate], [time], [title], [doctitle],
//    [webpage], [sitepage] and [sitepages] are replaced, [section] and [subsection] become empty.
//    In a header or footer given as an HTML page (HtmUrl or HtmlUrl) the page number is written
//    {page_number} and the page count {total_pages}; the values are not sent in the query string.
//  - A document with several ObjectSettings is converted object by object and merged; the page numbers of
//    the headers and footers start again with each object.
//  - A conversion that fails throws the exception of the library, after the Error and Finished events.
//    PhaseChanged, ProgressChanged and Warning are declared and never raised.
//  - SynchronizedConverter does not queue the conversions: they can run at the same time.
//  - PdfTools loads nothing; there is no native library to deploy and no AssemblyLoadContext to write.
//
// Settings that are accepted and have no effect:
//
//    GlobalSettings: ColorMode, UseCompression, DPI, ImageDPI, ImageQuality, Copies, Collate, DumpOutline,
//                    CookieJar; of ViewportSize the width is used
//    ObjectSettings: UseExternalLinks, UseLocalLinks, PagesCount, Encoding
//    WebSettings:    LoadImages, EnableIntelligentShrinking, MinimumFontSize, DefaultEncoding,
//                    UserStyleSheet, enablePlugins
//    LoadSettings:   StopSlowScript, DebugJavascript, LoadErrorHandling, Proxy
//
// Not declared: the native binding types (WkHtmlToXBindings and its callbacks), the native methods of
// ITools, CoverSettings and TableOfContentsSettings of WkHtmlToPdfDotNet.

#nullable disable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Next = EvoPdf.Next;

#if WKHTMLTOPDFDOTNET
namespace WkHtmlToPdfDotNet.Contracts
#else
namespace DinkToPdf.Contracts
#endif
{
    public interface ISettings { }

    public interface IObject : ISettings
    {
        byte[] GetContent();
    }

    public interface IDocument : ISettings
    {
        IEnumerable<IObject> GetObjects();
    }

    public interface ITools : IDisposable
    {
        bool IsLoaded { get; }
        void Load();
    }

    public interface IConverter
    {
        byte[] Convert(IDocument document);

        event EventHandler<EventDefinitions.PhaseChangedArgs> PhaseChanged;
        event EventHandler<EventDefinitions.ProgressChangedArgs> ProgressChanged;
        event EventHandler<EventDefinitions.FinishedArgs> Finished;
        event EventHandler<EventDefinitions.ErrorArgs> Error;
        event EventHandler<EventDefinitions.WarningArgs> Warning;
    }
}

#if WKHTMLTOPDFDOTNET
namespace WkHtmlToPdfDotNet.EventDefinitions
#else
namespace DinkToPdf.EventDefinitions
#endif
{
    public class ErrorArgs : EventArgs
    {
        public Contracts.IDocument Document { get; set; }
        public string Message { get; set; }
    }

    public class FinishedArgs : EventArgs
    {
        public Contracts.IDocument Document { get; set; }
        public bool Success { get; set; }
    }

    public class PhaseChangedArgs : EventArgs
    {
        public Contracts.IDocument Document { get; set; }
        public int PhaseCount { get; set; }
        public int CurrentPhase { get; set; }
        public string Description { get; set; }
    }

    public class ProgressChangedArgs : EventArgs
    {
        public Contracts.IDocument Document { get; set; }
        public string Description { get; set; }
    }

    public class WarningArgs : EventArgs
    {
        public Contracts.IDocument Document { get; set; }
        public string Message { get; set; }
    }
}

#if WKHTMLTOPDFDOTNET
namespace WkHtmlToPdfDotNet
#else
namespace DinkToPdf
#endif
{
    public enum Orientation { Landscape, Portrait }

    public enum ColorMode { Color, Grayscale }

    public enum ContentErrorHandling { Abort, Skip, Ignore }

    public enum Unit { Inches, Millimeters, Centimeters }

    public enum PaperKind
    {
        Custom = 0, Letter = 1, LetterSmall = 2, Tabloid = 3, Ledger = 4, Legal = 5, Statement = 6, Executive = 7,
        A3 = 8, A4 = 9, A4Small = 10, A5 = 11, B4 = 12, B5 = 13, Folio = 14, Quarto = 15, Standard10x14 = 16,
        Standard11x17 = 17, Note = 18, Number9Envelope = 19, Number10Envelope = 20, Number11Envelope = 21,
        Number12Envelope = 22, Number14Envelope = 23, CSheet = 24, DSheet = 25, ESheet = 26, DLEnvelope = 27,
        C5Envelope = 28, C3Envelope = 29, C4Envelope = 30, C6Envelope = 31, C65Envelope = 32, B4Envelope = 33,
        B5Envelope = 34, B6Envelope = 35, ItalyEnvelope = 36, MonarchEnvelope = 37, PersonalEnvelope = 38,
        USStandardFanfold = 39, GermanStandardFanfold = 40, GermanLegalFanfold = 41, IsoB4 = 42,
        JapanesePostcard = 43, Standard9x11 = 44, Standard10x11 = 45, Standard15x11 = 46, InviteEnvelope = 47,
        LetterExtra = 50, LegalExtra = 51, TabloidExtra = 52, A4Extra = 53, LetterTransverse = 54, A4Transverse = 55,
        LetterExtraTransverse = 56, APlus = 57, BPlus = 58, LetterPlus = 59, A4Plus = 60, A5Transverse = 61,
        B5Transverse = 62, A3Extra = 63, A5Extra = 64, B5Extra = 65, A2 = 66, A3Transverse = 67,
        A3ExtraTransverse = 68, JapaneseDoublePostcard = 69, A6 = 70, JapaneseEnvelopeKakuNumber2 = 71,
        JapaneseEnvelopeKakuNumber3 = 72, JapaneseEnvelopeChouNumber3 = 73, JapaneseEnvelopeChouNumber4 = 74,
        LetterRotated = 75, A3Rotated = 76, A4Rotated = 77, A5Rotated = 78, B4JisRotated = 79, B5JisRotated = 80,
        JapanesePostcardRotated = 81, JapaneseDoublePostcardRotated = 82, A6Rotated = 83,
        JapaneseEnvelopeKakuNumber2Rotated = 84, JapaneseEnvelopeKakuNumber3Rotated = 85,
        JapaneseEnvelopeChouNumber3Rotated = 86, JapaneseEnvelopeChouNumber4Rotated = 87, B6Jis = 88,
        B6JisRotated = 89, Standard12x11 = 90, JapaneseEnvelopeYouNumber4 = 91,
        JapaneseEnvelopeYouNumber4Rotated = 92, Prc16K = 93, Prc32K = 94, Prc32KBig = 95, PrcEnvelopeNumber1 = 96,
        PrcEnvelopeNumber2 = 97, PrcEnvelopeNumber3 = 98, PrcEnvelopeNumber4 = 99, PrcEnvelopeNumber5 = 100,
        PrcEnvelopeNumber6 = 101, PrcEnvelopeNumber7 = 102, PrcEnvelopeNumber8 = 103, PrcEnvelopeNumber9 = 104,
        PrcEnvelopeNumber10 = 105, Prc16KRotated = 106, Prc32KRotated = 107, Prc32KBigRotated = 108,
        PrcEnvelopeNumber1Rotated = 109, PrcEnvelopeNumber2Rotated = 110, PrcEnvelopeNumber3Rotated = 111,
        PrcEnvelopeNumber4Rotated = 112, PrcEnvelopeNumber5Rotated = 113, PrcEnvelopeNumber6Rotated = 114,
        PrcEnvelopeNumber7Rotated = 115, PrcEnvelopeNumber8Rotated = 116, PrcEnvelopeNumber9Rotated = 117,
        PrcEnvelopeNumber10Rotated = 118
    }

    public class PechkinPaperSize
    {
        private static readonly Dictionary<PaperKind, string[]> sizes = new Dictionary<PaperKind, string[]>
        {
            { PaperKind.Letter, new[] { "8.5in", "11in" } }, { PaperKind.LetterSmall, new[] { "8.5in", "11in" } },
            { PaperKind.Tabloid, new[] { "11in", "17in" } }, { PaperKind.Ledger, new[] { "17in", "11in" } },
            { PaperKind.Legal, new[] { "8.5in", "14in" } }, { PaperKind.Statement, new[] { "5.5in", "8.5in" } },
            { PaperKind.Executive, new[] { "7.25in", "10.5in" } }, { PaperKind.A3, new[] { "297mm", "420mm" } },
            { PaperKind.A4, new[] { "210mm", "297mm" } }, { PaperKind.A4Small, new[] { "210mm", "297mm" } },
            { PaperKind.A5, new[] { "148mm", "210mm" } }, { PaperKind.B4, new[] { "250mm", "353mm" } },
            { PaperKind.B5, new[] { "176mm", "250mm" } }, { PaperKind.Folio, new[] { "8.5in", "13in" } },
            { PaperKind.Quarto, new[] { "215mm", "275mm" } }, { PaperKind.Standard10x14, new[] { "10in", "14in" } },
            { PaperKind.Standard11x17, new[] { "11in", "17in" } }, { PaperKind.Note, new[] { "8.5in", "11in" } },
            { PaperKind.Number9Envelope, new[] { "3.875in", "8.875in" } },
            { PaperKind.Number10Envelope, new[] { "4.125in", "9.5in" } },
            { PaperKind.Number11Envelope, new[] { "4.5in", "10.375in" } },
            { PaperKind.Number12Envelope, new[] { "4.75in", "11in" } },
            { PaperKind.Number14Envelope, new[] { "5in", "11.5in" } },
            { PaperKind.CSheet, new[] { "17in", "22in" } }, { PaperKind.DSheet, new[] { "22in", "34in" } },
            { PaperKind.ESheet, new[] { "34in", "44in" } }, { PaperKind.DLEnvelope, new[] { "110mm", "220mm" } },
            { PaperKind.C5Envelope, new[] { "162mm", "229mm" } },
            { PaperKind.C3Envelope, new[] { "324mm", "458mm" } },
            { PaperKind.C4Envelope, new[] { "229mm", "324mm" } },
            { PaperKind.C6Envelope, new[] { "114mm", "162mm" } },
            { PaperKind.C65Envelope, new[] { "114mm", "229mm" } },
            { PaperKind.B4Envelope, new[] { "250mm", "353mm" } },
            { PaperKind.B5Envelope, new[] { "176mm", "250mm" } },
            { PaperKind.B6Envelope, new[] { "176mm", "125mm" } },
            { PaperKind.ItalyEnvelope, new[] { "110mm", "230mm" } },
            { PaperKind.MonarchEnvelope, new[] { "3.875in", "7.5in" } },
            { PaperKind.PersonalEnvelope, new[] { "3.625in", "6.5in" } },
            { PaperKind.USStandardFanfold, new[] { "14.875in", "11in" } },
            { PaperKind.GermanStandardFanfold, new[] { "8.5in", "12in" } },
            { PaperKind.GermanLegalFanfold, new[] { "8.5in", "13in" } },
            { PaperKind.IsoB4, new[] { "250mm", "353mm" } },
            { PaperKind.JapanesePostcard, new[] { "100mm", "148mm" } },
            { PaperKind.Standard9x11, new[] { "9in", "11in" } },
            { PaperKind.Standard10x11, new[] { "10in", "11in" } },
            { PaperKind.Standard15x11, new[] { "15in", "11in" } },
            { PaperKind.InviteEnvelope, new[] { "220mm", "220mm" } },
            { PaperKind.LetterExtra, new[] { "9.275in", "12in" } },
            { PaperKind.LegalExtra, new[] { "9.275in", "15in" } },
            { PaperKind.TabloidExtra, new[] { "11.69in", "18in" } },
            { PaperKind.A4Extra, new[] { "236mm", "322mm" } },
            { PaperKind.LetterTransverse, new[] { "8.275in", "11in" } },
            { PaperKind.A4Transverse, new[] { "210mm", "297mm" } },
            { PaperKind.LetterExtraTransverse, new[] { "9.275in", "12in" } },
            { PaperKind.APlus, new[] { "227mm", "356mm" } }, { PaperKind.BPlus, new[] { "305mm", "487mm" } },
            { PaperKind.LetterPlus, new[] { "8.5in", "12.69in" } }, { PaperKind.A4Plus, new[] { "210mm", "330mm" } },
            { PaperKind.A5Transverse, new[] { "148mm", "210mm" } },
            { PaperKind.B5Transverse, new[] { "182mm", "257mm" } },
            { PaperKind.A3Extra, new[] { "322mm", "445mm" } }, { PaperKind.A5Extra, new[] { "174mm", "235mm" } },
            { PaperKind.B5Extra, new[] { "201mm", "276mm" } }, { PaperKind.A2, new[] { "420mm", "594mm" } },
            { PaperKind.A3Transverse, new[] { "297mm", "420mm" } },
            { PaperKind.A3ExtraTransverse, new[] { "322mm", "445mm" } },
            { PaperKind.JapaneseDoublePostcard, new[] { "200mm", "148mm" } },
            { PaperKind.A6, new[] { "105mm", "148mm" } }, { PaperKind.LetterRotated, new[] { "11in", "8.5in" } },
            { PaperKind.A3Rotated, new[] { "420mm", "297mm" } }, { PaperKind.A4Rotated, new[] { "297mm", "210mm" } },
            { PaperKind.A5Rotated, new[] { "210mm", "148mm" } },
            { PaperKind.B4JisRotated, new[] { "364mm", "257mm" } },
            { PaperKind.B5JisRotated, new[] { "257mm", "182mm" } },
            { PaperKind.JapanesePostcardRotated, new[] { "148mm", "100mm" } },
            { PaperKind.JapaneseDoublePostcardRotated, new[] { "148mm", "200mm" } },
            { PaperKind.A6Rotated, new[] { "148mm", "105mm" } }, { PaperKind.B6Jis, new[] { "128mm", "182mm" } },
            { PaperKind.B6JisRotated, new[] { "182mm", "128mm" } },
            { PaperKind.Standard12x11, new[] { "12in", "11in" } }, { PaperKind.Prc16K, new[] { "146mm", "215mm" } },
            { PaperKind.Prc32K, new[] { "97mm", "151mm" } }, { PaperKind.Prc32KBig, new[] { "97mm", "151mm" } },
            { PaperKind.PrcEnvelopeNumber1, new[] { "102mm", "165mm" } },
            { PaperKind.PrcEnvelopeNumber2, new[] { "102mm", "176mm" } },
            { PaperKind.PrcEnvelopeNumber3, new[] { "125mm", "176mm" } },
            { PaperKind.PrcEnvelopeNumber4, new[] { "110mm", "208mm" } },
            { PaperKind.PrcEnvelopeNumber5, new[] { "110mm", "220mm" } },
            { PaperKind.PrcEnvelopeNumber6, new[] { "120mm", "230mm" } },
            { PaperKind.PrcEnvelopeNumber7, new[] { "160mm", "230mm" } },
            { PaperKind.PrcEnvelopeNumber8, new[] { "120mm", "309mm" } },
            { PaperKind.PrcEnvelopeNumber9, new[] { "229mm", "324mm" } },
            { PaperKind.PrcEnvelopeNumber10, new[] { "324mm", "458mm" } },
            { PaperKind.Prc16KRotated, new[] { "146mm", "215mm" } },
            { PaperKind.Prc32KRotated, new[] { "97mm", "151mm" } },
            { PaperKind.Prc32KBigRotated, new[] { "97mm", "151mm" } },
            { PaperKind.PrcEnvelopeNumber1Rotated, new[] { "165mm", "102mm" } },
            { PaperKind.PrcEnvelopeNumber2Rotated, new[] { "176mm", "102mm" } },
            { PaperKind.PrcEnvelopeNumber3Rotated, new[] { "176mm", "125mm" } },
            { PaperKind.PrcEnvelopeNumber4Rotated, new[] { "208mm", "110mm" } },
            { PaperKind.PrcEnvelopeNumber5Rotated, new[] { "220mm", "110mm" } },
            { PaperKind.PrcEnvelopeNumber6Rotated, new[] { "230mm", "120mm" } },
            { PaperKind.PrcEnvelopeNumber7Rotated, new[] { "230mm", "160mm" } },
            { PaperKind.PrcEnvelopeNumber8Rotated, new[] { "309mm", "120mm" } },
            { PaperKind.PrcEnvelopeNumber9Rotated, new[] { "324mm", "229mm" } },
            { PaperKind.PrcEnvelopeNumber10Rotated, new[] { "458mm", "324mm" } }
        };

        public PechkinPaperSize(string width, string height)
        {
            Width = width;
            Height = height;
        }

        public string Height { get; set; }
        public string Width { get; set; }

        public static implicit operator PechkinPaperSize(PaperKind paperKind)
        {
            string[] size;
            if (!sizes.TryGetValue(paperKind, out size))
                throw new ArgumentException("The paper kind " + paperKind + " has no size; set the width and the height");
            return new PechkinPaperSize(size[0], size[1]);
        }
    }

    public class MarginSettings
    {
        public MarginSettings()
        {
            Unit = Unit.Millimeters;
        }

        public MarginSettings(double top, double right, double bottom, double left) : this()
        {
            Top = top;
            Right = right;
            Bottom = bottom;
            Left = left;
        }

        public Unit Unit { get; set; }
        public double? Top { get; set; }
        public double? Bottom { get; set; }
        public double? Left { get; set; }
        public double? Right { get; set; }

        public string GetMarginValue(double? value)
        {
            if (!value.HasValue) return null;
            string unit = Unit == Unit.Inches ? "in" : Unit == Unit.Centimeters ? "cm" : "mm";
            return value.Value.ToString("0.##", CultureInfo.InvariantCulture) + unit;
        }
    }

    public class GlobalSettings : Contracts.ISettings
    {
        public GlobalSettings()
        {
            Margins = new MarginSettings();
        }

        public Orientation? Orientation { get; set; }
        public ColorMode? ColorMode { get; set; }
        public bool? UseCompression { get; set; }
        public int? DPI { get; set; }
        public int? PageOffset { get; set; }
        public int? Copies { get; set; }
        public bool? Collate { get; set; }
        public bool? Outline { get; set; }
        public int? OutlineDepth { get; set; }
        public string DumpOutline { get; set; }
        public string Out { get; set; }
        public string DocumentTitle { get; set; }
        public int? ImageDPI { get; set; }
        public int? ImageQuality { get; set; }
        public string CookieJar { get; set; }
        public PechkinPaperSize PaperSize { get; set; }
        public MarginSettings Margins { get; set; }
        public string ViewportSize { get; set; }
    }

    public class WebSettings : Contracts.ISettings
    {
        public bool? Background { get; set; }
        public bool? LoadImages { get; set; }
        public bool? EnableJavascript { get; set; }
        public bool? EnableIntelligentShrinking { get; set; }
        public int? MinimumFontSize { get; set; }
        public bool? PrintMediaType { get; set; }
        public string DefaultEncoding { get; set; }
        public string UserStyleSheet { get; set; }
        public bool? enablePlugins { get; set; }
    }

    public class HeaderSettings : Contracts.ISettings
    {
        public int? FontSize { get; set; }
        public string FontName { get; set; }
        public string Left { get; set; }
        public string Center { get; set; }
        public string Right { get; set; }
        public bool? Line { get; set; }
        public double? Spacing { get; set; }
        // the name in DinkToPdf
        public string HtmUrl { get; set; }
        // the name in WkHtmlToPdfDotNet
        public string HtmlUrl { get { return HtmUrl; } set { HtmUrl = value; } }
    }

    public class FooterSettings : Contracts.ISettings
    {
        public int? FontSize { get; set; }
        public string FontName { get; set; }
        public string Left { get; set; }
        public string Center { get; set; }
        public string Right { get; set; }
        public bool? Line { get; set; }
        public double? Spacing { get; set; }
        // the name in DinkToPdf
        public string HtmUrl { get; set; }
        // the name in WkHtmlToPdfDotNet
        public string HtmlUrl { get { return HtmUrl; } set { HtmUrl = value; } }
    }

    public class LoadSettings : Contracts.ISettings
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int? JSDelay { get; set; }
        public double? ZoomFactor { get; set; }
        public bool? BlockLocalFileAccess { get; set; }
        public bool? StopSlowScript { get; set; }
        public bool? DebugJavascript { get; set; }
        public ContentErrorHandling? LoadErrorHandling { get; set; }
        public string Proxy { get; set; }
        public Dictionary<string, string> CustomHeaders { get; set; }
        public bool? RepeatCustomHeaders { get; set; }
        public Dictionary<string, string> Cookies { get; set; }
        // WkHtmlToPdfDotNet only: the fields of a POST request
        public Dictionary<string, string> Post { get; set; }
    }

    public class ObjectSettings : Contracts.IObject
    {
        public ObjectSettings()
        {
            WebSettings = new WebSettings();
            HeaderSettings = new HeaderSettings();
            FooterSettings = new FooterSettings();
            LoadSettings = new LoadSettings();
        }

        public string Page { get; set; }
        public bool? UseExternalLinks { get; set; }
        public bool? UseLocalLinks { get; set; }
        public bool? ProduceForms { get; set; }
        public bool? IncludeInOutline { get; set; }
        public bool? PagesCount { get; set; }
        public string HtmlContent { get; set; }
        // WkHtmlToPdfDotNet only
        public Encoding Encoding { get; set; }
        public WebSettings WebSettings { get; set; }
        public HeaderSettings HeaderSettings { get; set; }
        public FooterSettings FooterSettings { get; set; }
        public LoadSettings LoadSettings { get; set; }

        public byte[] GetContent()
        {
            return HtmlContent == null ? null : (Encoding ?? Encoding.UTF8).GetBytes(HtmlContent);
        }
    }

    public class HtmlToPdfDocument : Contracts.IDocument
    {
        public HtmlToPdfDocument()
        {
            Objects = new List<ObjectSettings>();
            GlobalSettings = new GlobalSettings();
        }

        public List<ObjectSettings> Objects { get; set; }
        public GlobalSettings GlobalSettings { get; set; }

        public IEnumerable<Contracts.IObject> GetObjects()
        {
            return Objects.ToArray();
        }
    }

    // Nothing is loaded: the engine comes with the NuGet package of the library
    public class PdfTools : Contracts.ITools
    {
        public bool IsLoaded { get; private set; }

        public void Load()
        {
            IsLoaded = true;
        }

        public void Dispose()
        {
        }
    }

    public class BasicConverter : Contracts.IConverter, IDisposable
    {
        public BasicConverter(Contracts.ITools tools)
        {
            Tools = tools;
        }

        public Contracts.ITools Tools { get; private set; }

        // kept for compatibility, not set by the adapter
        public Contracts.IDocument ProcessingDocument { get; set; }

#pragma warning disable 0067
        public event EventHandler<EventDefinitions.PhaseChangedArgs> PhaseChanged;
        public event EventHandler<EventDefinitions.ProgressChangedArgs> ProgressChanged;
        public event EventHandler<EventDefinitions.WarningArgs> Warning;
#pragma warning restore 0067
        public event EventHandler<EventDefinitions.FinishedArgs> Finished;
        public event EventHandler<EventDefinitions.ErrorArgs> Error;

        public virtual byte[] Convert(Contracts.IDocument document)
        {
            HtmlToPdfDocument source = document as HtmlToPdfDocument;
            if (source == null)
                throw new ArgumentException("The document must be a HtmlToPdfDocument", "document");

            byte[] pdf;
            try
            {
                GlobalSettings global = source.GlobalSettings ?? new GlobalSettings();
                List<ObjectSettings> objects = source.Objects ?? new List<ObjectSettings>();
                if (objects.Count == 0)
                    throw new InvalidOperationException("The document has no ObjectSettings to convert");

                var parts = new List<byte[]>();
                for (int i = 0; i < objects.Count; i++)
                    parts.Add(ConvertObject(global, objects[i], i + 1, objects.Count));

                pdf = parts.Count == 1 ? parts[0] : Merge(parts, global.DocumentTitle);

                // with Out the PDF goes to the file and the returned array is empty, as in DinkToPdf
                if (!string.IsNullOrEmpty(global.Out))
                {
                    File.WriteAllBytes(global.Out, pdf);
                    pdf = new byte[0];
                }
            }
            catch (Exception ex)
            {
                EventHandler<EventDefinitions.ErrorArgs> error = Error;
                if (error != null)
                    error(this, new EventDefinitions.ErrorArgs { Document = document, Message = ex.Message });
                EventHandler<EventDefinitions.FinishedArgs> failed = Finished;
                if (failed != null)
                    failed(this, new EventDefinitions.FinishedArgs { Document = document, Success = false });
                throw;
            }

            EventHandler<EventDefinitions.FinishedArgs> finished = Finished;
            if (finished != null)
                finished(this, new EventDefinitions.FinishedArgs { Document = document, Success = true });
            return pdf;
        }

        public void Dispose()
        {
            if (Tools != null) Tools.Dispose();
        }

        private static byte[] ConvertObject(GlobalSettings global, ObjectSettings settings, int number, int count)
        {
            if (settings == null) throw new InvalidOperationException("An ObjectSettings of the document is null");
            WebSettings web = settings.WebSettings ?? new WebSettings();
            LoadSettings load = settings.LoadSettings ?? new LoadSettings();
            MarginSettings margins = global.Margins ?? new MarginSettings();

            // a new converter for each conversion
            var converter = new Next.HtmlToPdfConverter();
            Next.PdfDocumentOptions options = converter.PdfDocumentOptions;

            // PaperSize, Orientation and the width of ViewportSize: the HTML is laid out in a browser window
            // and scaled to the width of the page
            Next.PdfPageSize pageSize = PageSize(global.PaperSize);
            bool landscape = global.Orientation == Orientation.Landscape;
            converter.FitBrowserWindowToPage(pageSize,
                landscape ? Next.PdfPageOrientation.Landscape : Next.PdfPageOrientation.Portrait,
                WindowWidth(global.ViewportSize));
            // the width of the page in points; Landscape turns the paper size
            double pageWidth = landscape ? pageSize.HeightF : pageSize.WidthF;

            // Margins: 10 mm when not set, as in wkhtmltopdf
            int left = Points(margins.Left, margins.Unit);
            int right = Points(margins.Right, margins.Unit);
            int top = Points(margins.Top, margins.Unit);
            int bottom = Points(margins.Bottom, margins.Unit);
            options.LeftMargin = left;
            options.RightMargin = right;
            options.TopMargin = top;
            options.BottomMargin = bottom;

            if (global.DocumentTitle != null) converter.PdfDocumentInfo.Title = global.DocumentTitle;

            // Outline and OutlineDepth: bookmarks from the headings
            options.GenerateDocumentOutline = (global.Outline ?? true) && (settings.IncludeInOutline ?? true);
            if (global.OutlineDepth.HasValue && global.OutlineDepth.Value >= 1 && global.OutlineDepth.Value < 6)
            {
                var selectors = new string[global.OutlineDepth.Value];
                for (int i = 0; i < selectors.Length; i++) selectors[i] = "h" + (i + 1);
                options.OutlineHeadingSelectors = selectors;
            }

            // WebSettings
            options.PrintBackgrounds = web.Background ?? true;
            converter.MediaType = web.PrintMediaType == true ? "print" : "screen";
            converter.JavaScriptEnabled = web.EnableJavascript ?? true;

            // ObjectSettings.ProduceForms
            if (settings.ProduceForms == true) options.GeneratePdfFormFields = true;

            // LoadSettings
            if (load.JSDelay.HasValue && load.JSDelay.Value > 0)
                converter.ConversionDelay = (int)Math.Ceiling(load.JSDelay.Value / 1000.0);
            if (load.ZoomFactor.HasValue && load.ZoomFactor.Value != 1)
                converter.HtmlViewerZoom = Math.Max(10, Math.Min(200, load.ZoomFactor.Value * 100));
            if (load.BlockLocalFileAccess == true) converter.LocalFilesEnabled = false;
            if (!string.IsNullOrEmpty(load.Username))
            {
                converter.AuthenticationOptions.Username = load.Username;
                converter.AuthenticationOptions.Password = load.Password;
            }
            if (load.CustomHeaders != null)
                foreach (KeyValuePair<string, string> header in load.CustomHeaders)
                    converter.HttpRequestHeaders.Add(header.Key, header.Value);
            if (load.RepeatCustomHeaders == true) converter.PersistentHttpRequestHeaders = true;
            if (load.Cookies != null)
                foreach (KeyValuePair<string, string> cookie in load.Cookies)
                    converter.HttpRequestCookies.Add(cookie.Key, cookie.Value);
            if (load.Post != null)
                foreach (KeyValuePair<string, string> field in load.Post)
                    converter.HttpPostFields.Add(field.Key, field.Value);

            // HeaderSettings and FooterSettings
            var values = new Dictionary<string, string>
            {
                { "frompage", (1 + (global.PageOffset ?? 0)).ToString(CultureInfo.InvariantCulture) },
                { "date", DateTime.Now.ToString("d", CultureInfo.CurrentCulture) },
                { "isodate", DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                { "time", DateTime.Now.ToString("T", CultureInfo.CurrentCulture) },
                { "title", TitleOf(settings.HtmlContent) },
                { "doctitle", global.DocumentTitle ?? TitleOf(settings.HtmlContent) },
                { "webpage", settings.Page ?? "" },
                { "sitepage", number.ToString(CultureInfo.InvariantCulture) },
                { "sitepages", count.ToString(CultureInfo.InvariantCulture) },
                { "section", "" },
                { "subsection", "" }
            };
            HeaderSettings header1 = settings.HeaderSettings;
            if (header1 != null)
                Band(options.PdfHtmlHeader, true, header1.FontName, header1.FontSize, header1.Left, header1.Center,
                    header1.Right, header1.Line, header1.Spacing, header1.HtmUrl, global.PageOffset, values,
                    pageWidth, left, right, top);
            FooterSettings footer1 = settings.FooterSettings;
            if (footer1 != null)
                Band(options.PdfHtmlFooter, false, footer1.FontName, footer1.FontSize, footer1.Left, footer1.Center,
                    footer1.Right, footer1.Line, footer1.Spacing, footer1.HtmUrl, global.PageOffset, values,
                    pageWidth, left, right, bottom);

            // HtmlContent when it is set, otherwise Page
            if (!string.IsNullOrEmpty(settings.HtmlContent))
                return converter.ConvertHtml(settings.HtmlContent, null);
            if (!string.IsNullOrEmpty(settings.Page))
                return converter.ConvertUrl(settings.Page);
            throw new InvalidOperationException("The ObjectSettings has neither HtmlContent nor Page");
        }

        private static byte[] Merge(List<byte[]> parts, string title)
        {
            using (var merge = new Next.PdfMerge())
            {
                foreach (byte[] part in parts) merge.AddPdf(part);
                if (title != null) merge.PdfDocumentInfo.Title = title;
                return merge.Save();
            }
        }

        // The header or footer as HTML: three cells for Left, Center and Right, between the left and right
        // margins of the page, next to the content. It is drawn inside the top or bottom margin. The lengths are
        // written in vw, hundredths of the page width, so that a point of the page is a point in the header
        // whatever the scale of the content: the font has its size in points, as in wkhtmltopdf.
        private static void Band(Next.PdfHtmlHeaderFooter band, bool isHeader, string fontName, int? fontSize,
            string left, string center, string right, bool? line, double? spacing, string url, int? pageOffset,
            Dictionary<string, string> values, double pageWidth, int marginLeft, int marginRight, int margin)
        {
            // PageOffset moves the page numbers and the page count
            if (pageOffset.HasValue)
            {
                band.PageNumberOffset = pageOffset.Value;
                band.TotalPagesOffset = pageOffset.Value;
            }

            if (!string.IsNullOrEmpty(url))
            {
                band.HtmlSourceUrl = url;
                return;
            }
            if (string.IsNullOrEmpty(left) && string.IsNullOrEmpty(center) && string.IsNullOrEmpty(right))
                return;

            Func<double, string> vw = delegate (double points)
            {
                return (points * 100 / pageWidth).ToString("0.####", CultureInfo.InvariantCulture) + "vw";
            };
            // Spacing is in millimeters
            string gap = vw(spacing.HasValue && spacing.Value > 0 ? spacing.Value * 72 / 25.4 : 0);
            string box = "box-sizing:border-box;display:flex;min-height:" + vw(margin) + (isHeader
                ? ";align-items:flex-end;padding:0 " + vw(marginRight) + " " + gap + " " + vw(marginLeft)
                : ";align-items:flex-start;padding:" + gap + " " + vw(marginRight) + " 0 " + vw(marginLeft));
            string table = "width:100%;border-collapse:collapse;table-layout:fixed;font-family:" +
                WebUtility.HtmlEncode(fontName ?? "Arial") + ";font-size:" + vw(fontSize ?? 12);
            if (line == true)
                table += (isHeader ? ";border-bottom:" : ";border-top:") + vw(0.75) + " solid #000";
            string cell = "padding:" + vw(1.5) + " 0;text-align:";

            band.Html =
                "<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body style=\"margin:0\">" +
                "<div style=\"" + box + "\"><table style=\"" + table + "\"><tr>" +
                "<td style=\"" + cell + "left\">" + Text(left, values) + "</td>" +
                "<td style=\"" + cell + "center\">" + Text(center, values) + "</td>" +
                "<td style=\"" + cell + "right\">" + Text(right, values) + "</td>" +
                "</tr></table></div></body></html>";
        }

        // [page] and [toPage] become the page number and page count variables of the library,
        // the other variables are replaced with their values
        private static string Text(string text, Dictionary<string, string> values)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return Regex.Replace(WebUtility.HtmlEncode(text), @"\[(\w+)\]", delegate (Match match)
            {
                string name = match.Groups[1].Value.ToLowerInvariant();
                if (name == "page") return "{page_number}";
                if (name == "topage") return "{total_pages}";
                string value;
                return values.TryGetValue(name, out value) ? WebUtility.HtmlEncode(value) : match.Value;
            });
        }

        private static string TitleOf(string html)
        {
            if (string.IsNullOrEmpty(html)) return "";
            Match match = Regex.Match(html, @"<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return match.Success ? WebUtility.HtmlDecode(match.Groups[1].Value).Trim() : "";
        }

        private static Next.PdfPageSize PageSize(PechkinPaperSize size)
        {
            if (size == null) return Next.PdfPageSize.A4;
            return new Next.PdfPageSize((float)Length(size.Width), (float)Length(size.Height));
        }

        // "1280x1024" gives a window of 1280 pixels; 1024 pixels when not set
        private static int WindowWidth(string viewportSize)
        {
            int width;
            if (!string.IsNullOrEmpty(viewportSize) &&
                int.TryParse(viewportSize.Split('x', 'X')[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out width) && width > 0)
                return width;
            return 1024;
        }

        private static int Points(double? value, Unit unit)
        {
            if (!value.HasValue) return 28;
            double points = unit == Unit.Inches ? value.Value * 72 : unit == Unit.Centimeters ? value.Value * 72 / 2.54 : value.Value * 72 / 25.4;
            return (int)Math.Round(points);
        }

        // A length such as "210mm", "8.5in", "21cm" or "595pt" in points; millimeters without a unit
        private static double Length(string text)
        {
            Match match = Regex.Match((text ?? "").Trim(), @"^([0-9]*\.?[0-9]+)\s*([A-Za-z]*)$");
            if (!match.Success) throw new ArgumentException("The paper size '" + text + "' is not a length");
            double value = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            switch (match.Groups[2].Value.ToLowerInvariant())
            {
                case "in":
                case "inch": return value * 72;
                case "cm": return value * 72 / 2.54;
                case "pt":
                case "point": return value;
                case "px":
                case "pixel": return value * 0.75;
                case "":
                case "mm": return value * 72 / 25.4;
                default: throw new ArgumentException("The paper size '" + text + "' has an unknown unit");
            }
        }
    }

    public class SynchronizedConverter : BasicConverter
    {
        public SynchronizedConverter(Contracts.ITools tools) : base(tools)
        {
        }

        public override byte[] Convert(Contracts.IDocument document)
        {
            return base.Convert(document);
        }

        public TResult Invoke<TResult>(Func<TResult> @delegate)
        {
            return @delegate();
        }
    }
}
