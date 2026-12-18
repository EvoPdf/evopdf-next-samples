import com.evopdf.next.client.*;

import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.List;
import java.util.concurrent.CompletableFuture;

/**
 * EvoPdf Next in Java: the main operations, one after another.
 *
 * Usage: mvn, or mvn -Dexec.args=address-of-the-service
 * The files are written in the output folder.
 */
public class Quickstart {
    public static void main(String[] args) throws Exception {
        // the address of your EvoPdf Next Self-hosted Service
        String address = args.length > 0 ? args[0] : "http://127.0.0.1:8440";

        // once, when the application starts; the API key only when the service has one
        String apiKey = System.getenv("EVOPDF_API_KEY");
        ServiceConnection.setDefault(apiKey == null
            ? new ServiceConnection(address)
            : new ServiceConnection(address, apiKey));

        Files.createDirectories(Paths.get("output"));

        // HTML to PDF
        HtmlToPdfConverter converter = new HtmlToPdfConverter();
        PdfDocumentOptions options = converter.getPdfDocumentOptions();
        options.setPdfPageSize(PdfPageSize.A4);
        options.setPdfPageOrientation(PdfPageOrientation.Landscape);
        options.getPdfHtmlFooter().setHtml("Page {page_number} of {total_pages}");

        // a web page, by URL
        converter.convertUrlToFile("https://www.evopdf.com", "output/page.pdf");

        // an HTML string, with the base URL of its images and CSS
        byte[] pdf = converter.convertHtml("<h1>Hello World</h1>", "https://www.evopdf.com");
        System.out.println("HTML to PDF: output/page.pdf; size of the PDF of the HTML string: " + pdf.length);

        // a PDF protected with a password
        HtmlToPdfConverter protectedConverter = new HtmlToPdfConverter();
        protectedConverter.getPdfDocumentOptions().setTopMargin(20);
        protectedConverter.getPdfSecurityOptions().setUserPassword("user");
        protectedConverter.convertHtmlToFile("<h1>Confidential</h1>", null, "output/protected.pdf");
        System.out.println("Protected PDF: output/protected.pdf");

        // Word and Markdown to PDF
        // a Word document; ExcelToPdfConverter is used the same way
        new WordToPdfConverter().convertToPdfFile("../data/contract.docx", "output/contract.pdf");

        // a Markdown string; the second argument is the base URL of its images
        byte[] notes = new MarkdownToPdfConverter()
            .convertStringToPdf("# Notes\n\nCreated from **Markdown**.", null);
        System.out.println("Word to PDF: output/contract.pdf; size of the PDF of the Markdown string: " + notes.length);

        // HTML to Markdown
        String pageMarkdown = new HtmlToMarkdownConverter().convertUrl("https://www.evopdf.com");
        System.out.println("HTML to Markdown, characters: " + pageMarkdown.length());

        // HTML to image
        new HtmlToImageConverter().convertUrlToFile("https://www.evopdf.com", ImageType.Png, "output/page.png");
        System.out.println("HTML to image: output/page.png");

        // create a PDF document
        PdfFont font = PdfFontManager.createStandardFont(PdfStandardFont.Helvetica, 14);
        try (PdfDocument document = new PdfDocument()) {
            document.addText(new PdfTextElement("Created from Java", font));
            document.saveToFile("output/created.pdf");
        }
        System.out.println("Created PDF: output/created.pdf");

        // edit a PDF document
        try (PdfEditor editor = new PdfEditor("output/page.pdf")) {
            int pageCount = editor.getPageCount();
            editor.addText(1, new PdfTextElement("Reviewed", font));
            editor.saveToFile("output/page-reviewed.pdf");
        }
        System.out.println("Edited PDF: output/page-reviewed.pdf");

        // merge PDF documents
        try (PdfMerge merge = new PdfMerge()) {
            merge.addPdf("output/page.pdf");
            merge.addPdf("output/contract.pdf");
            merge.saveToFile("output/merged.pdf");
        }
        System.out.println("Merged PDF: output/merged.pdf");

        // split a PDF document
        byte[] merged = Files.readAllBytes(Paths.get("output/merged.pdf"));
        List<byte[]> parts = new PdfSplit(merged).splitByPageCount(2);
        System.out.println("Split PDF, documents: " + parts.size());

        // PDF to text and to Markdown
        String text = new PdfToTextConverter().convertToText(merged);
        String markdown = new PdfToMarkdownConverter().convertToMarkdown(merged);
        System.out.println("PDF to text and to Markdown, characters: " + text.length() + " " + markdown.length());

        // the pages of a PDF to images
        // one image file for each page, named with the prefix and the page number
        Files.createDirectories(Paths.get("output/images"));
        List<String> imageFiles = new PdfToImageConverter().convertToImageFiles(pdf, "output/images", "page");
        System.out.println("PDF to images: output/images");

        // redact text in a PDF
        PdfRedactor redactor = new PdfRedactor(pdf);
        int found = redactor.redactText("Hello World");
        redactor.saveToFile("output/redacted.pdf");
        System.out.println("Redacted PDF: output/redacted.pdf; occurrences found: " + found);

        // tag a PDF for accessibility
        try (PdfTagger tagger = new PdfTagger("output/created.pdf")) {
            tagger.setLanguage("en-US");
            tagger.autoTag();
            tagger.saveToFile("output/created-tagged.pdf");
        }
        System.out.println("Tagged PDF: output/created-tagged.pdf");

        // reduce the size of a PDF
        PdfOptimizer optimizer = new PdfOptimizer();
        optimizer.optimizeToFile("output/merged.pdf", "output/merged-small.pdf");
        long saved = optimizer.getResult().getOriginalSize() - optimizer.getResult().getOptimizedSize();
        System.out.println("Smaller PDF: output/merged-small.pdf; bytes saved: " + saved);

        // convert a PDF to PDF/A
        PdfStandardConverter archiver = new PdfStandardConverter();
        archiver.setPdfStandard(PdfStandard.PdfA2b);
        archiver.convertToFile("output/created.pdf", "output/created-archive.pdf");
        String[] issues = archiver.getResult().getRemainingIssues();
        System.out.println("PDF/A: output/created-archive.pdf; issues left: " + issues.length);

        // two conversions at the same time
        CompletableFuture<byte[]> first = new HtmlToPdfConverter().convertHtmlAsync("<h1>First</h1>", null);
        CompletableFuture<byte[]> second = new HtmlToPdfConverter().convertHtmlAsync("<h1>Second</h1>", null);
        byte[] firstPdf = first.get();
        byte[] secondPdf = second.get();
        System.out.println("Asynchronous conversions, sizes: " + firstPdf.length + " " + secondPdf.length);

        // errors
        // a file that is not a PDF
        byte[] uploaded = "this is not a PDF".getBytes();
        try {
            text = new PdfToTextConverter().convertToText(uploaded);
        } catch (EvoPdfNextSourcePdfException e) {
            System.out.println("The document is not a PDF or it cannot be opened");
        } catch (EvoPdfNextClientException e) {
            System.err.println(e.getCode() + " " + e.getHttpStatus()
                + " " + e.getDetail() + " " + e.getRequestId());
        }
    }
}
