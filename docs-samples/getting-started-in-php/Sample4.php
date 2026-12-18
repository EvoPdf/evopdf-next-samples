$converter = new HtmlToPdfConverter();
$converter->sendLocalResources = true;
$converter->convertUrlToFile('/home/user/site/index.html', 'site.pdf');
