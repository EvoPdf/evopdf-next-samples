converter = HtmlToPdfConverter()
converter.send_local_resources = True
converter.convert_url_to_file("/home/user/site/index.html", "site.pdf")
