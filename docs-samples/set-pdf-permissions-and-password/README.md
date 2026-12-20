# Set Permissions and Password of the Generated PDF Document

EVO HTML to PDF Converter allows you set the permissions of generated PDF document like printing and editing and to password protect the generated PDF document with separate user and owner passwords.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/set-pdf-permissions-and-password.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Deny High Resolution Printing and Document Assembly | 2 |
| `Sample2.cs` | Code Sample - Set Permissions and Password of the Generated PDF Document | 95 |

## Deny High Resolution Printing and Document Assembly (Sample1.cs)

```csharp
htmlToPdfConverter.PdfSecurityOptions.CanPrintHighResolution = false;
htmlToPdfConverter.PdfSecurityOptions.CanAssembleDocument = false;
```

## Code Sample - Set Permissions and Password of the Generated PDF Document (Sample2.cs)

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.HTML_to_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.HTML_to_PDF
{
    public class PDF_SecurityController : Controller
    {
        public ActionResult Index()
        {
            var model = new PDF_Security_ViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToPdf(PDF_Security_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create a HTML to PDF converter object with default settings
            HtmlToPdfConverter htmlToPdfConverter = new HtmlToPdfConverter();

            // Set the encryption algorithm and the encryption key size if they are not the default ones
            if (model.EncryptionKey != "Bit128" || model.EncryptionType != "RC4")
            {
                // set the encryption algorithm
                htmlToPdfConverter.PdfSecurityOptions.EncryptionAlgorithm = model.EncryptionType == "RC4" ? EncryptionAlgorithm.RC4 : EncryptionAlgorithm.AES;

                // set the encryption key size
                if (model.EncryptionKey == "Bit40")
                    htmlToPdfConverter.PdfSecurityOptions.KeySize = EncryptionKeySize.EncryptKey40Bit;
                else if (model.EncryptionKey == "Bit128")
                    htmlToPdfConverter.PdfSecurityOptions.KeySize = EncryptionKeySize.EncryptKey128Bit;
                else if (model.EncryptionKey == "Bit256")
                    htmlToPdfConverter.PdfSecurityOptions.KeySize = EncryptionKeySize.EncryptKey256Bit;
            }

            // Set user and owner passwords
            if (!string.IsNullOrEmpty(model.UserPassword))
                htmlToPdfConverter.PdfSecurityOptions.UserPassword = model.UserPassword;

            if (!string.IsNullOrEmpty(model.OwnerPassword))
                htmlToPdfConverter.PdfSecurityOptions.OwnerPassword = model.OwnerPassword;

            // Set PDF document permissions
            htmlToPdfConverter.PdfSecurityOptions.CanPrint = model.PrintEnabled;
            htmlToPdfConverter.PdfSecurityOptions.CanCopyContent = model.CopyContentEnabled;
            htmlToPdfConverter.PdfSecurityOptions.CanCopyAccessibilityContent = model.CopyAccessibilityContentEnabled;
            htmlToPdfConverter.PdfSecurityOptions.CanEditContent = model.EditContentEnabled;
            htmlToPdfConverter.PdfSecurityOptions.CanEditAnnotations = model.EditAnnotationsEnabled;
            htmlToPdfConverter.PdfSecurityOptions.CanFillFormFields = model.FillFormFieldsEnabled;
            // Printing at high resolution can be denied while printing at low resolution stays allowed
            htmlToPdfConverter.PdfSecurityOptions.CanPrintHighResolution = model.PrintHighResolutionEnabled;
            // Inserting, rotating and deleting pages and creating bookmarks
            htmlToPdfConverter.PdfSecurityOptions.CanAssembleDocument = model.AssembleDocumentEnabled;

            if ((PermissionsChanged(htmlToPdfConverter) || htmlToPdfConverter.PdfSecurityOptions.UserPassword.Length > 0) &&
                htmlToPdfConverter.PdfSecurityOptions.OwnerPassword.Length == 0)
            {
                // A user password is set but the owner password is not set or the permissions are not the default ones
                // Set a default owner password
                htmlToPdfConverter.PdfSecurityOptions.OwnerPassword = "owner";
            }

            // Convert the HTML page to a PDF document in a memory buffer
            byte[] outPdfBuffer = htmlToPdfConverter.ConvertUrl(model.Url);

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "Set_Permissions_Password.pdf";

            return fileResult;
        }

        private bool PermissionsChanged(HtmlToPdfConverter htmlToPdfConverter)
        {
            return !htmlToPdfConverter.PdfSecurityOptions.CanPrint ||
                    !htmlToPdfConverter.PdfSecurityOptions.CanCopyContent || !htmlToPdfConverter.PdfSecurityOptions.CanCopyAccessibilityContent ||
                    !htmlToPdfConverter.PdfSecurityOptions.CanEditContent || !htmlToPdfConverter.PdfSecurityOptions.CanEditAnnotations ||
                    !htmlToPdfConverter.PdfSecurityOptions.CanFillFormFields ||
                    !htmlToPdfConverter.PdfSecurityOptions.CanPrintHighResolution || !htmlToPdfConverter.PdfSecurityOptions.CanAssembleDocument;
        }
    }
}
```
