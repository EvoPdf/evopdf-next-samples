# Convert Existing PDF to PDF/A

The `PdfStandardConverter` class turns an existing PDF document into a PDF/A document for long term archiving. The converted document declares the standard, has its fonts embedded and an output color profile and keeps nothing the standard does not allow. The fonts that were not embedded in the source document are embedded from the fonts installed on the machine, the annotations without an appearance receive one and a PDF 2.0 document is written as a PDF 1.7 document. The tags of an accessible document are kept.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/convert-existing-pdf-to-pdfa.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create a Converter to PDF/A-3b | 4 |
| `Sample2.cs` | Convert a PDF Document to PDF/A | 5 |
| `Sample3.cs` | Check the Result of the Conversion | 12 |
| `Sample4.cs` | Code Sample - Convert an Existing PDF to PDF/A | 43 |
