using PdfMerge pdfMerge = new PdfMerge();

// The files attached to the merged documents are kept in the merged document
pdfMerge.KeepSourceAttachments = true;

// The title, author, viewer preferences and open action come from the first document
pdfMerge.KeepFirstDocumentProperties = true;

// A property set here replaces the one of the first document
pdfMerge.PdfDocumentInfo.Subject = "Merged report";

pdfMerge.AddPdf(firstPdfBytes, null);
pdfMerge.AddPdf(secondPdfBytes, null);
byte[] mergedPdf = pdfMerge.Save();
