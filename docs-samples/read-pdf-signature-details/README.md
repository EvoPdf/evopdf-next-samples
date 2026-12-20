# Read the Digital Signatures of Existing PDF

The `PdfEditor` class lists the digital signatures and the document time stamps of an existing PDF document with `PdfEditor.GetSignatures`, in the order they were added. Each signature is described by a `PdfSignatureDetails` object with the signer, the certificate, the times, the reason and the location of signing and two checks of the signed content.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/read-pdf-signature-details.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | List the Signatures of a Document | 8 |
| `Sample2.cs` | Code Sample - Read the Signatures of a PDF Document | 63 |

## List the Signatures of a Document (Sample1.cs)

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfSignatureDetails signature in pdfEditor.GetSignatures())
{
    Console.WriteLine("{0}: {1}, signed at {2}, intact: {3}, covers the whole document: {4}",
        signature.FieldName, signature.IsDocumentTimestamp ? "document time stamp" : signature.SignerName,
        signature.TimestampTime ?? signature.SigningTime, signature.IsIntact, signature.CoversWholeDocument);
}
```

## Code Sample - Read the Signatures of a PDF Document (Sample2.cs)

```csharp
using System;
using System.Security.Cryptography.X509Certificates;

// Use EVO PDF Namespace
using EvoPdf.Next;

public static class ReadSignaturesSample
{
    // Writes the signatures of a document and returns true when all of them are intact and the last one
    // covers the whole document. The certificates are given to the application for its own checks
    public static bool CheckSignatures(string inputPdfPath, string password)
    {
        // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.LicenseKey = "your-license-key";

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, password);

        // The signatures and the document time stamps, in the order they were added
        PdfSignatureDetails[] signatures = pdfEditor.GetSignatures();
        if (signatures.Length == 0)
        {
            Console.WriteLine("The document is not signed");
            return false;
        }

        bool allIntact = true;
        foreach (PdfSignatureDetails signature in signatures)
        {
            if (signature.IsDocumentTimestamp)
            {
                Console.WriteLine("Document time stamp in field {0}, time stamp time (UTC): {1}",
                    signature.FieldName, signature.TimestampTime);
            }
            else
            {
                Console.WriteLine("Signature in field {0} by {1}", signature.FieldName, signature.SignerName);
                Console.WriteLine("  Certificate subject: {0}", signature.CertificateSubject);
                Console.WriteLine("  Certificate issuer: {0}", signature.CertificateIssuer);
                Console.WriteLine("  Signing time given by the signer: {0}", signature.SigningTime);
                Console.WriteLine("  Time stamp time (UTC): {0}", signature.TimestampTime);
                Console.WriteLine("  Reason: {0}, location: {1}", signature.Reason, signature.Location);
            }

            // The signed content was not changed and the signature matches the key of its certificate
            Console.WriteLine("  Intact: {0}", signature.IsIntact);

            // False when content, such as another signature, was added after this signature
            Console.WriteLine("  Covers the whole document: {0}", signature.CoversWholeDocument);

            allIntact &= signature.IsIntact;

            // The certificate is not checked by the library: trust, validity and revocation are checked by the application
            byte[] certificateData = signature.GetCertificate();
            if (certificateData != null)
            {
                using X509Certificate2 certificate = new X509Certificate2(certificateData);
                Console.WriteLine("  Certificate valid from {0} to {1}", certificate.NotBefore, certificate.NotAfter);
            }
        }

        return allIntact && signatures[signatures.Length - 1].CoversWholeDocument;
    }
}
```
