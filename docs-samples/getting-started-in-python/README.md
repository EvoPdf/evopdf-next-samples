# Getting Started with EvoPdf Next in Python

This topic shows how to use EvoPdf Next in a Python application: how to add the library, how to connect it to your EvoPdf Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/getting-started-in-python.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Install the Package | 1 |
| `Sample2.py` | Set the Address of the Service | 4 |
| `Sample3.py` | Convert HTML to PDF | 13 |
| `Sample4.py` | Convert a Page That Lives on Your Computer | 3 |
| `Sample5.py` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample6.py` | Convert HTML to Markdown | 2 |
| `Sample7.py` | Create a PDF Document | 6 |
| `Sample8.py` | Merge PDF Documents | 4 |
| `Sample9.py` | Reduce the Size of PDF Documents and Convert Them to PDF/A | 11 |
| `Sample10.py` | Extract Text and Markdown from a PDF | 4 |
| `Sample11.py` | Tag a PDF for Accessibility | 5 |
| `Sample12.py` | Asynchronous Methods | 2 |
| `Sample13.py` | Handle the Errors | 7 |

## Install the Package (Sample1.sh)

```bash
pip install evopdf-next-client
```

## Set the Address of the Service (Sample2.py)

```python
from evopdf_next_client import ServiceConnection

ServiceConnection.set_default(
    ServiceConnection("http://127.0.0.1:8440"))
```

## Convert HTML to PDF (Sample3.py)

```python
from evopdf_next_client import HtmlToPdfConverter, PdfPageSize

converter = HtmlToPdfConverter()
options = converter.pdf_document_options
options.pdf_page_size = PdfPageSize.A4
options.pdf_html_footer.html = "Page {page_number} of {total_pages}"

# a web page, by URL
converter.convert_url_to_file("https://www.evopdf.com", "page.pdf")

# an HTML string, with the base URL of its images and CSS
pdf = converter.convert_html(
    "<h1>Hello World</h1>", "https://www.evopdf.com")
```

## Convert a Page That Lives on Your Computer (Sample4.py)

```python
converter = HtmlToPdfConverter()
converter.send_local_resources = True
converter.convert_url_to_file("/home/user/site/index.html", "site.pdf")
```

## Convert Word, Excel, RTF and Markdown to PDF (Sample5.py)

```python
converter = WordToPdfConverter()
converter.convert_to_pdf_file("contract.docx", "contract.pdf")
```

## Convert HTML to Markdown (Sample6.py)

```python
converter = HtmlToMarkdownConverter()
markdown = converter.convert_url("https://www.evopdf.com")
```

## Create a PDF Document (Sample7.py)

```python
document = PdfDocument()
font = PdfFontManager.create_standard_font(
    PdfStandardFont.Helvetica, 14)
document.add_text(
    PdfTextElement(text="Created from Python", font=font))
document.save_to_file("created.pdf")
```

## Merge PDF Documents (Sample8.py)

```python
merge = PdfMerge()
merge.add_pdf("page.pdf")
merge.add_pdf("contract.pdf")
merge.save_to_file("merged.pdf")
```

## Reduce the Size of PDF Documents and Convert Them to PDF/A (Sample9.py)

```python
from evopdf_next_client import PdfOptimizer, PdfStandardConverter, PdfStandard

optimizer = PdfOptimizer()
optimizer.optimize_to_file("report.pdf", "report-small.pdf")
saved = optimizer.result.original_size - optimizer.result.optimized_size

converter = PdfStandardConverter()
converter.pdf_standard = PdfStandard.PdfA3b
converter.convert_to_file("invoice.pdf", "invoice-archive.pdf")
for issue in converter.result.remaining_issues:
    print(issue)
```

## Extract Text and Markdown from a PDF (Sample10.py)

```python
with open("merged.pdf", "rb") as file:
    pdf = file.read()
text = PdfToTextConverter().convert_to_text(pdf)
markdown = PdfToMarkdownConverter().convert_to_markdown(pdf)
```

## Tag a PDF for Accessibility (Sample11.py)

```python
with open("report.pdf", "rb") as file:
    tagger = PdfTagger(file.read())
tagger.language = "en-US"
tagger.auto_tag()
tagger.save_to_file("report-tagged.pdf")
```

## Asynchronous Methods (Sample12.py)

```python
converter = HtmlToPdfConverter()
pdf = await converter.convert_html_async("<h1>Hello World</h1>")
```

## Handle the Errors (Sample13.py)

```python
try:
    text = PdfToTextConverter().convert_to_text(pdf)
except EvoPdfNextSourcePdfError:
    # the document is not a PDF or it cannot be opened
    raise
except EvoPdfNextClientError as error:
    print(error.code, error.http_status, error.detail, error.request_id)
```
