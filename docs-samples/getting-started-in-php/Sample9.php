$tagger = PdfTagger::fromFile('report.pdf');
$tagger->language = 'en-US';
$tagger->autoTag();
$tagger->saveToFile('report-tagged.pdf');
