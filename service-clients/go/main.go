// EvoPdf Next in Go: the main operations, one after another.
//
// Usage: go run . [address of the service]
// The files are written in the output folder.
package main

import (
	"context"
	"errors"
	"fmt"
	"os"
	"time"

	"github.com/evopdf/evopdf-next-client-go/v15/evopdfnext"
)

func main() {
	// the address of your EvoPdf Next Self-hosted Service
	address := "http://127.0.0.1:8440"
	if len(os.Args) > 1 {
		address = os.Args[1]
	}
	if err := run(address); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}

func run(address string) error {
	// once, when the application starts; the API key is empty when the service has none
	apiKey := os.Getenv("EVOPDF_API_KEY")
	evopdfnext.SetDefaultConnection(evopdfnext.NewServiceConnection(address, apiKey))

	if err := os.MkdirAll("output", 0o755); err != nil {
		return err
	}

	// HTML to PDF
	converter := evopdfnext.NewHtmlToPdfConverter()
	options := converter.PdfDocumentOptions
	options.PdfPageSize = evopdfnext.PdfPageSizeA4
	options.PdfPageOrientation = evopdfnext.PdfPageOrientationLandscape
	options.PdfHtmlFooter.Html = "Page {page_number} of {total_pages}"

	// a web page, by URL
	if err := converter.ConvertUrlToFile("https://www.evopdf.com", "output/page.pdf"); err != nil {
		return err
	}

	// an HTML string, with the base URL of its images and CSS
	pdf, err := converter.ConvertHtml("<h1>Hello World</h1>", "https://www.evopdf.com")
	if err != nil {
		return err
	}
	fmt.Println("HTML to PDF: output/page.pdf; size of the PDF of the HTML string:", len(pdf))

	// a PDF protected with a password
	protected := evopdfnext.NewHtmlToPdfConverter()
	protected.PdfDocumentOptions.TopMargin = 20
	protected.PdfSecurityOptions.UserPassword = "user"
	if err := protected.ConvertHtmlToFile("<h1>Confidential</h1>", "", "output/protected.pdf"); err != nil {
		return err
	}
	fmt.Println("Protected PDF: output/protected.pdf")

	// Word and Markdown to PDF
	// a Word document; ExcelToPdfConverter is used the same way
	word := evopdfnext.NewWordToPdfConverter()
	if err := word.ConvertFileToPdfFile("../data/contract.docx", "output/contract.pdf"); err != nil {
		return err
	}

	// a Markdown string; the second argument is the base URL of its images
	notes, err := evopdfnext.NewMarkdownToPdfConverter().ConvertStringToPdf("# Notes\n\nCreated from **Markdown**.", "")
	if err != nil {
		return err
	}
	fmt.Println("Word to PDF: output/contract.pdf; size of the PDF of the Markdown string:", len(notes))

	// HTML to Markdown
	pageMarkdown, err := evopdfnext.NewHtmlToMarkdownConverter().ConvertUrl("https://www.evopdf.com")
	if err != nil {
		return err
	}
	fmt.Println("HTML to Markdown, characters:", len(pageMarkdown))

	// HTML to image
	toImage := evopdfnext.NewHtmlToImageConverter()
	if err := toImage.ConvertUrlToFile("https://www.evopdf.com", evopdfnext.ImageTypePng, "output/page.png"); err != nil {
		return err
	}
	fmt.Println("HTML to image: output/page.png")

	// create a PDF document
	document := evopdfnext.NewPdfDocument(evopdfnext.NewPdfDocumentCreateSettings())
	font := evopdfnext.PdfFontManager.CreateStandardFont(evopdfnext.PdfStandardFontHelvetica, 14,
		evopdfnext.PdfFontStyleNormal, evopdfnext.PdfColorBlack)
	document.AddText(evopdfnext.NewPdfTextElementWithFont("Created from Go", font))
	if err := document.SaveToFile("output/created.pdf"); err != nil {
		return err
	}
	fmt.Println("Created PDF: output/created.pdf")

	// edit a PDF document
	// the second argument is the password of the document, empty when it has none
	editor, err := evopdfnext.NewPdfEditorFromFile("output/page.pdf", "")
	if err != nil {
		return err
	}
	pages, err := editor.PageCount()
	if err != nil {
		return err
	}
	editor.AddText(1, evopdfnext.NewPdfTextElementWithFont("Reviewed", font))
	if err := editor.SaveToFile("output/page-reviewed.pdf"); err != nil {
		return err
	}
	fmt.Println("Edited PDF: output/page-reviewed.pdf; pages of the document:", pages)

	// merge PDF documents
	merge := evopdfnext.NewPdfMerge()
	if _, err := merge.AddPdfFromFile("output/page.pdf", ""); err != nil {
		return err
	}
	if _, err := merge.AddPdfFromFile("output/contract.pdf", ""); err != nil {
		return err
	}
	if err := merge.SaveToFile("output/merged.pdf"); err != nil {
		return err
	}
	fmt.Println("Merged PDF: output/merged.pdf")

	// split a PDF document
	merged, err := os.ReadFile("output/merged.pdf")
	if err != nil {
		return err
	}
	split, err := evopdfnext.NewPdfSplit(merged, "")
	if err != nil {
		return err
	}
	parts, err := split.SplitByPageCount(2)
	if err != nil {
		return err
	}
	fmt.Println("Split PDF, documents:", len(parts))

	// PDF to text and to Markdown
	text, err := evopdfnext.NewPdfToTextConverter().ConvertToText(merged)
	if err != nil {
		return err
	}
	markdown, err := evopdfnext.NewPdfToMarkdownConverter().ConvertToMarkdown(merged)
	if err != nil {
		return err
	}
	fmt.Println("PDF to text and to Markdown, characters:", len(text), len(markdown))

	// the pages of a PDF to images
	// one image file for each page, named with the prefix and the page number; the folder must exist
	if err := os.MkdirAll("output/images", 0o755); err != nil {
		return err
	}
	if err := evopdfnext.NewPdfToImageConverter().ConvertToImageFiles(pdf, "output/images", "page"); err != nil {
		return err
	}
	fmt.Println("PDF to images: output/images")

	// redact text in a PDF
	redactor, err := evopdfnext.NewPdfRedactor(pdf, "")
	if err != nil {
		return err
	}
	defer redactor.Dispose()
	// the second and the third argument: match the case, match whole words
	found, err := redactor.RedactText("Hello World", false, false)
	if err != nil {
		return err
	}
	if err := redactor.SaveToFile("output/redacted.pdf"); err != nil {
		return err
	}
	fmt.Println("Redacted PDF: output/redacted.pdf; occurrences found:", found)

	// tag a PDF for accessibility
	tagger, err := evopdfnext.NewPdfTaggerFromFile("output/created.pdf", "")
	if err != nil {
		return err
	}
	defer tagger.Dispose()
	tagger.Language = "en-US"
	if err := tagger.AutoTag(); err != nil {
		return err
	}
	if err := tagger.SaveToFile("output/created-tagged.pdf"); err != nil {
		return err
	}
	fmt.Println("Tagged PDF: output/created-tagged.pdf")

	// reduce the size of a PDF
	optimizer := evopdfnext.NewPdfOptimizer()
	if err := optimizer.OptimizeFileToFile("output/merged.pdf", "output/merged-small.pdf", ""); err != nil {
		return err
	}
	saved := optimizer.Result().OriginalSize - optimizer.Result().OptimizedSize
	fmt.Println("Smaller PDF: output/merged-small.pdf; bytes saved:", saved)

	// convert a PDF to PDF/A
	archiver := evopdfnext.NewPdfStandardConverter()
	archiver.PdfStandard = evopdfnext.PdfStandardPdfA2b
	if err := archiver.ConvertFileToFile("output/created.pdf", "output/created-archive.pdf", ""); err != nil {
		return err
	}
	issues := archiver.Result().RemainingIssues
	fmt.Println("PDF/A: output/created-archive.pdf; issues left:", len(issues))

	// cancellation and deadlines
	// the conversion ends when the context is cancelled or its deadline is reached
	ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
	defer cancel()
	report, err := evopdfnext.NewHtmlToPdfConverter().ConvertHtmlContext(ctx, "<h1>Hello World</h1>", "")
	if err != nil {
		return err
	}
	fmt.Println("Conversion with a deadline, size:", len(report))

	// errors
	// a file that is not a PDF
	uploaded := []byte("this is not a PDF")
	_, err = evopdfnext.NewPdfToTextConverter().ConvertToText(uploaded)
	var serviceError *evopdfnext.ServiceError
	switch {
	case errors.Is(err, evopdfnext.ErrSourcePdf):
		fmt.Println("The document is not a PDF or it cannot be opened")
	case errors.As(err, &serviceError):
		fmt.Println(serviceError.Code, serviceError.HTTPStatus, serviceError.Detail, serviceError.RequestID)
	case err != nil:
		return err
	}
	return nil
}
