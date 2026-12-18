using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.PDF_Editor;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.PDF_Editor
{
    public class Read_PDF_SignaturesController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Read_PDF_SignaturesController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReadPdfSignatures(Read_PDF_Signatures_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            byte[] inputPdfBytes = null;
            string outputFileName = null;

            // If an uploaded file exists, use it with priority
            if (model.PdfFile != null && model.PdfFile.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream();
                    await model.PdfFile.CopyToAsync(ms);
                    inputPdfBytes = ms.ToArray();
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to read the uploaded PDF file", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName);
            }
            else
            {
                // Otherwise, fall back to the URL
                string pdfUrl = model.PdfFileUrl?.Trim();
                if (string.IsNullOrWhiteSpace(pdfUrl))
                    throw new Exception("No PDF file provided: upload a file or specify a URL");

                try
                {
                    if (pdfUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        string localPath = new Uri(pdfUrl).LocalPath;
                        inputPdfBytes = await System.IO.File.ReadAllBytesAsync(localPath);
                    }
                    else
                    {
                        using var httpClient = new System.Net.Http.HttpClient();
                        inputPdfBytes = await httpClient.GetByteArrayAsync(pdfUrl);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Could not download the PDF file from URL", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(new Uri(model.PdfFileUrl).AbsolutePath);
            }

            // Load the PDF document. The password is needed only for a password-protected document
            string password = !string.IsNullOrEmpty(model.Password) ? model.Password : null;
            using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, password);

            // Read the digital signatures and the document time stamps of the PDF document
            PdfSignatureDetails[] signatures = pdfEditor.GetSignatures();

            // Write the details of each signature
            StringBuilder report = new StringBuilder();
            report.Append("PDF Signatures Report\r\n\r\n");
            report.Append("Signatures found: " + signatures.Length + "\r\n");
            foreach (PdfSignatureDetails signature in signatures)
            {
                report.Append("\r\n");
                report.Append("Signature field: " + signature.FieldName + "\r\n");
                report.Append("    Type: " + (signature.IsDocumentTimestamp ? "Document time stamp" : "Digital signature") + "\r\n");
                report.Append("    Signer: " + signature.SignerName + "\r\n");
                report.Append("    Signing time (UTC): " + (signature.SigningTime != null ? signature.SigningTime.Value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss") : "") + "\r\n");
                report.Append("    Time stamp time (UTC): " + (signature.TimestampTime != null ? signature.TimestampTime.Value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss") : "") + "\r\n");
                report.Append("    Reason: " + signature.Reason + "\r\n");
                report.Append("    Location: " + signature.Location + "\r\n");
                // The signature covers the whole document when nothing was added to the document after signing
                report.Append("    Covers the whole document: " + (signature.CoversWholeDocument ? "Yes" : "No") + "\r\n");
                // The signed content is intact when it was not changed after signing
                report.Append("    Signed content is intact: " + (signature.IsIntact ? "Yes" : "No") + "\r\n");
            }

            // Send the signatures report to the browser as a download
            byte[] reportBytes = Encoding.UTF8.GetBytes(report.ToString());
            return File(reportBytes, "text/plain; charset=utf-8", outputFileName + "_Signatures.txt");
        }

        private Read_PDF_Signatures_ViewModel SetViewModel()
        {
            var model = new Read_PDF_Signatures_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Read_PDF_Signatures".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PDF_Files/Signed_Document.pdf";

            return model;
        }
    }
}
