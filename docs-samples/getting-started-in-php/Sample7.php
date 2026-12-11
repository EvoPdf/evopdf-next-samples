$merge = new PdfMerge();
$merge->addPdfFromFile('page.pdf');
$merge->addPdfFromFile('contract.pdf');
$merge->saveToFile('merged.pdf');
