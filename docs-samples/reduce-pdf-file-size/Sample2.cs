// From memory to memory
byte[] optimizedPdf = optimizer.Optimize(inputPdfBytes, null);

// From a file to a file
optimizer.OptimizeToFile("merged.pdf", "merged-small.pdf", null);
