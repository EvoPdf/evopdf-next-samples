const converter = new HtmlToPdfConverter();
const pdf = await converter.convertHtml("<h1>Hello World</h1>");
