HtmlToPdfConverter converter = new HtmlToPdfConverter();
CompletableFuture<byte[]> future =
    converter.convertHtmlAsync("<h1>Hello World</h1>", null);
byte[] pdf = future.get();
