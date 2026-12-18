const document = new PdfDocument();
const font = PdfFontManager.createStandardFont("Helvetica", 14);
document.addText({ text: "Created from Node.js", font });
await document.saveToFile("created.pdf");
