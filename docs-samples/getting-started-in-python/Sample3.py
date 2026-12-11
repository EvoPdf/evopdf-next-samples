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
