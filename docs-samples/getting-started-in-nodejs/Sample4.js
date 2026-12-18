const converter = new HtmlToPdfConverter({ sendLocalResources: true });
await converter.convertUrlToFile("/home/user/site/index.html", "site.pdf");
