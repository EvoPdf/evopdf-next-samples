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
    public class Reduce_PDF_File_SizeController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Reduce_PDF_File_SizeController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReducePdfFileSize(Reduce_PDF_File_Size_ViewModel model)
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

            // The password is needed only for a password-protected document
            string password = !string.IsNullOrEmpty(model.Password) ? model.Password : null;

            // Create the optimizer which reduces the size of existing PDF documents without changing how the pages look
            PdfOptimizer pdfOptimizer = new PdfOptimizer();

            // Store the objects of the document in compressed object streams
            pdfOptimizer.CompressObjects = model.CompressObjects;

            // Compress the streams the document stores without compression
            pdfOptimizer.CompressStreams = model.CompressStreams;

            // Keep a single copy of the images, fonts and other objects stored more than once
            pdfOptimizer.MergeDuplicates = model.MergeDuplicates;

            // Remove the data other applications stored in the document for their own use
            pdfOptimizer.RemovePrivateData = model.RemovePrivateData;

            // Optimize the PDF document in a memory buffer
            byte[] outPdfBuffer = pdfOptimizer.Optimize(inputPdfBytes, password);

            // The result gives the size of the document before and after the optimization
            PdfOptimizationResult result = pdfOptimizer.Result;

            if (model.Output == "Report")
            {
                // Write the optimization report
                long savedBytes = result.OriginalSize - result.OptimizedSize;
                long savedPercent = result.OriginalSize > 0 ? savedBytes * 100 / result.OriginalSize : 0;

                StringBuilder report = new StringBuilder();
                report.Append("PDF Optimization Report\r\n\r\n");
                report.Append("Original size: " + result.OriginalSize + " bytes\r\n");
                report.Append("Optimized size: " + result.OptimizedSize + " bytes\r\n");
                report.Append("Saved: " + savedBytes + " bytes (" + savedPercent + "%)\r\n");
                report.Append("Duplicates merged: " + result.DuplicatesMerged + "\r\n");
                report.Append("Streams compressed: " + result.StreamsCompressed + "\r\n");
                report.Append("Encryption removed: " + (result.EncryptionRemoved ? "Yes" : "No") + "\r\n");

                // Send the optimization report to the browser as a download
                byte[] reportBytes = Encoding.UTF8.GetBytes(report.ToString());
                return File(reportBytes, "text/plain; charset=utf-8", outputFileName + "_Optimization_Report.txt");
            }

            // Send the optimized PDF document to the browser as a download
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = outputFileName + "_Optimized.pdf";
            return fileResult;
        }

        private Reduce_PDF_File_Size_ViewModel SetViewModel()
        {
            var model = new Reduce_PDF_File_Size_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Reduce_PDF_File_Size".Length);

            model.PdfFileUrl = rootUrl + "/DemoAppFiles/Input/PDF_Files/Unoptimized_Document.pdf";

            return model;
        }
    }
}
