// From memory to memory
byte[] archivePdf = converter.Convert(inputPdfBytes, null);

// From a file to a file, with the password of the source document
converter.ConvertToFile("contract.pdf", "contract-archive.pdf", "open-password");
