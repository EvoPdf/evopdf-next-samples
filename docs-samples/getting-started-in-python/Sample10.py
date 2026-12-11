converter = HtmlToPdfConverter()
pdf = await converter.convert_html_async("<h1>Hello World</h1>")
