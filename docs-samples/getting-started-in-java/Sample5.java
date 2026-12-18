HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.setSendLocalResources(true);
converter.convertUrlToFile("/home/user/site/index.html", "site.pdf");
