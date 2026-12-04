using System;
using System.IO;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.Tag_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.Tag_PDF
{
    public class Auto_Tag_PDFController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Auto_Tag_PDFController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> TagPdf(Auto_Tag_PDF_ViewModel model)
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + "_Tagged.pdf";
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

                outputFileName = Path.GetFileNameWithoutExtension(new Uri(model.PdfFileUrl).AbsolutePath) + "_Tagged.pdf";
            }

            // Load the PDF document to tag. The password is needed only for a password-protected document
            string password = !string.IsNullOrEmpty(model.Password) ? model.Password : null;
            using PdfTagger pdfTagger = new PdfTagger(inputPdfBytes, password);

            // The PDF standard of the tagged document: PDF/UA-1, PDF/UA-2 or a tagged PDF without a standard
            pdfTagger.PdfStandard = model.PdfStandard == "PdfUa2" ? PdfStandard.PdfUa2 :
                model.PdfStandard == "None" ? PdfStandard.None : PdfStandard.PdfUa1;

            // The language of a document that does not declare one. When it is not set, the language is found
            // from the text of the document
            if (!string.IsNullOrWhiteSpace(model.Language))
                pdfTagger.Language = model.Language.Trim();

            // The title of a document that has no title. When it is not set, the first heading is used
            if (!string.IsNullOrWhiteSpace(model.Title))
                pdfTagger.Title = model.Title.Trim();

            // The alternative text of the images and of the drawings. An application can give each image its own
            // text with the ImageAlternativeTextProvider function
            if (!string.IsNullOrWhiteSpace(model.ImageAlternativeText))
                pdfTagger.ImageAlternativeText = model.ImageAlternativeText.Trim();

            // Mark the images as artifacts instead of figures of the document structure
            pdfTagger.ImagesAsArtifacts = model.ImagesAsArtifacts;

            // Tag the charts and the diagrams made of lines and curves as figures
            pdfTagger.DrawingsAsFigures = model.DrawingsAsFigures;

            // Tag the cells of the first row of each table as header cells
            pdfTagger.FirstTableRowIsHeader = model.FirstTableRowIsHeader;

            // Add a bookmark for each heading to a document without bookmarks
            pdfTagger.AddBookmarks = model.AddBookmarks;

            // Leave the fonts the document uses without embedding them as they are instead of embedding them
            pdfTagger.KeepStandardFonts = model.KeepStandardFonts;

            // Replace the tags of a document that is already tagged
            pdfTagger.ReplaceExistingTags = model.ReplaceExistingTags;

            // Find the structure of the document and tag its content
            pdfTagger.AutoTag();

            // Save the tagged document in a memory buffer
            byte[] outPdfBuffer = pdfTagger.Save();

            // Send the tagged PDF document to the browser as a download
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = outputFileName;
            return fileResult;
        }

        private Auto_Tag_PDF_ViewModel SetViewModel()
        {
            var model = new Auto_Tag_PDF_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Auto_Tag_PDF".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PDF_Files/Untagged_Report.pdf";

            return model;
        }
    }
}
