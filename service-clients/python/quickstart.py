"""EvoPdf Next in Python: the main operations, one after another.

Usage: python quickstart.py [address of the service]
The files are written in the output folder."""
import asyncio
import os
import sys

from evopdf_next_client import (
    EvoPdfNextClientError, EvoPdfNextSourcePdfError, HtmlToImageConverter,
    HtmlToMarkdownConverter, HtmlToPdfConverter, ImageType, MarkdownToPdfConverter,
    PdfDocument, PdfEditor, PdfFontManager, PdfMerge, PdfOptimizer, PdfPageOrientation,
    PdfPageSize, PdfRedactor, PdfSplit, PdfStandard, PdfStandardConverter, PdfStandardFont,
    PdfTagger, PdfTextElement, PdfToImageConverter, PdfToMarkdownConverter, PdfToTextConverter,
    ServiceConnection, WordToPdfConverter)

# the address of your EvoPdf Next Self-hosted Service
address = sys.argv[1] if len(sys.argv) > 1 else "http://127.0.0.1:8440"

# once, when the application starts; the API key only when the service has one
api_key = os.environ.get("EVOPDF_API_KEY")
ServiceConnection.set_default(ServiceConnection(address, api_key))

os.makedirs("output", exist_ok=True)

# HTML to PDF
converter = HtmlToPdfConverter()
options = converter.pdf_document_options
options.pdf_page_size = PdfPageSize.A4
options.pdf_page_orientation = PdfPageOrientation.Landscape
options.pdf_html_footer.html = "Page {page_number} of {total_pages}"

# a web page, by URL
converter.convert_url_to_file("https://www.evopdf.com", "output/page.pdf")

# an HTML string, with the base URL of its images and CSS
pdf = converter.convert_html("<h1>Hello World</h1>", "https://www.evopdf.com")
print("HTML to PDF: output/page.pdf; size of the PDF of the HTML string:", len(pdf))

# a PDF protected with a password
protected = HtmlToPdfConverter()
protected.pdf_document_options.top_margin = 20
protected.pdf_security_options.user_password = "user"
protected.convert_html_to_file("<h1>Confidential</h1>", None, "output/protected.pdf")
print("Protected PDF: output/protected.pdf")

# Word and Markdown to PDF
# a Word document; ExcelToPdfConverter is used the same way
WordToPdfConverter().convert_to_pdf_file("../data/contract.docx", "output/contract.pdf")

# a Markdown string
notes = MarkdownToPdfConverter().convert_string_to_pdf("# Notes\n\nCreated from **Markdown**.")
print("Word to PDF: output/contract.pdf; size of the PDF of the Markdown string:", len(notes))

# HTML to Markdown
markdown = HtmlToMarkdownConverter().convert_url("https://www.evopdf.com")
print("HTML to Markdown, characters:", len(markdown))

# HTML to image
HtmlToImageConverter().convert_url_to_file("https://www.evopdf.com", ImageType.Png, "output/page.png")
print("HTML to image: output/page.png")

# create a PDF document
document = PdfDocument()
font = PdfFontManager.create_standard_font(PdfStandardFont.Helvetica, 14)
document.add_text(PdfTextElement(text="Created from Python", font=font))
document.save_to_file("output/created.pdf")
print("Created PDF: output/created.pdf")

# edit a PDF document
editor = PdfEditor("output/page.pdf")
pages = editor.page_count
editor.add_text(1, PdfTextElement(text="Reviewed", font=font))
editor.save_to_file("output/page-reviewed.pdf")
print("Edited PDF: output/page-reviewed.pdf")

# merge PDF documents
merge = PdfMerge()
merge.add_pdf("output/page.pdf")
merge.add_pdf("output/contract.pdf")
merge.save_to_file("output/merged.pdf")
print("Merged PDF: output/merged.pdf")

# split a PDF document
with open("output/merged.pdf", "rb") as file:
    merged = file.read()
parts = PdfSplit(merged).split_by_page_count(2)
print("Split PDF, documents:", len(parts))

# PDF to text and to Markdown
text = PdfToTextConverter().convert_to_text(merged)
markdown = PdfToMarkdownConverter().convert_to_markdown(merged)
print("PDF to text and to Markdown, characters:", len(text), len(markdown))

# the pages of a PDF to images
# one image file for each page, named with the prefix and the page number; the folder must exist
os.makedirs("output/images", exist_ok=True)
PdfToImageConverter().convert_to_image_files(pdf, "output/images", "page")
print("PDF to images: output/images")

# redact text in a PDF
redactor = PdfRedactor(pdf)
found = redactor.redact_text("Hello World")
redactor.save_to_file("output/redacted.pdf")
print("Redacted PDF: output/redacted.pdf")

# tag a PDF for accessibility
tagger = PdfTagger("output/created.pdf")
tagger.language = "en-US"
tagger.auto_tag()
tagger.save_to_file("output/created-tagged.pdf")
print("Tagged PDF: output/created-tagged.pdf")

# reduce the size of a PDF
optimizer = PdfOptimizer()
optimizer.optimize_to_file("output/merged.pdf", "output/merged-small.pdf")
saved = optimizer.result.original_size - optimizer.result.optimized_size
print("Smaller PDF: output/merged-small.pdf; bytes saved:", saved)

# convert a PDF to PDF/A
archiver = PdfStandardConverter()
archiver.pdf_standard = PdfStandard.PdfA2b
archiver.convert_to_file("output/created.pdf", "output/created-archive.pdf")
issues = archiver.result.remaining_issues
print("PDF/A: output/created-archive.pdf; issues left:", len(issues))

# two conversions at the same time, with asyncio
async def convert_two():
    first = HtmlToPdfConverter().convert_html_async("<h1>First</h1>")
    second = HtmlToPdfConverter().convert_html_async("<h1>Second</h1>")
    return await asyncio.gather(first, second)

first_pdf, second_pdf = asyncio.run(convert_two())
print("Asynchronous conversions, sizes:", len(first_pdf), len(second_pdf))

# errors
# a file that is not a PDF
uploaded = b"this is not a PDF"
try:
    text = PdfToTextConverter().convert_to_text(uploaded)
except EvoPdfNextSourcePdfError:
    print("The document is not a PDF or it cannot be opened")
except EvoPdfNextClientError as error:
    print(error.code, error.http_status, error.detail, error.request_id)
