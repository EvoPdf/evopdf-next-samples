using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EvoPdf_Next_AspNetDemo.Models;
using EvoPdf_Next_AspNetDemo.Models.Excel_to_PDF;

// Use EVO PDF Namespace
using EvoPdf.Next;

namespace EvoPdf_Next_AspNetDemo.Controllers.Excel_to_PDF
{
    public class Excel_to_MarkdownController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public Excel_to_MarkdownController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertExcelToMarkdown(Excel_to_Markdown_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create the Excel to Markdown converter instance with default options
            ExcelToMarkdownConverter excelToMarkdownConverter = new ExcelToMarkdownConverter();

            // Optionally set the password to open a password-protected Excel workbook
            if (!string.IsNullOrEmpty(model.OpenPassword))
                excelToMarkdownConverter.OpenPassword = model.OpenPassword;

            // Set whether to convert only the first worksheet or all the worksheets of the workbook
            excelToMarkdownConverter.ConvertOnlyFirstWorksheet = model.ConvertOnlyFirstWorksheet;

            // Set whether the name of each worksheet is written as a heading before its content
            excelToMarkdownConverter.DisplayWorksheetTitle = model.DisplayWorksheetTitle;

            // Set whether the formulas are calculated again during the conversion
            excelToMarkdownConverter.RecalculateFormulas = model.RecalculateFormulas;

            // Write the pictures as their alternative text or embed their images in the Markdown text
            excelToMarkdownConverter.ImageMode = model.ImageMode == "Embed" ? ExcelToMarkdownImageMode.Embed : ExcelToMarkdownImageMode.None;

            byte[] inputExcelBytes = null;
            string outputFileName = null;

            // If an uploaded file exists, use it with priority
            if (model.ExcelFile != null && model.ExcelFile.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream();
                    await model.ExcelFile.CopyToAsync(ms);
                    inputExcelBytes = ms.ToArray();
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to read the uploaded Excel file", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.ExcelFile.FileName) + ".md";
            }
            else
            {
                // Otherwise, fall back to the URL
                string excelUrl = model.ExcelFileUrl?.Trim();
                if (string.IsNullOrWhiteSpace(excelUrl))
                    throw new Exception("No Excel file provided: upload a file or specify a URL");

                try
                {
                    if (excelUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        string localPath = new Uri(excelUrl).LocalPath;
                        inputExcelBytes = await System.IO.File.ReadAllBytesAsync(localPath);
                    }
                    else
                    {
                        using var httpClient = new System.Net.Http.HttpClient();
                        inputExcelBytes = await httpClient.GetByteArrayAsync(excelUrl);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Could not download the Excel file from URL", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.ExcelFileUrl) + ".md";
            }

            // Convert the Excel workbook to Markdown
            string markdown = excelToMarkdownConverter.ConvertToMarkdown(inputExcelBytes);

            // Encode the Markdown text as UTF-8 bytes
            byte[] outputMarkdownBytes = Encoding.UTF8.GetBytes(markdown);

            // Return the Markdown text as a downloadable file
            return File(outputMarkdownBytes, "text/markdown; charset=utf-8", outputFileName);
        }

        private Excel_to_Markdown_ViewModel SetViewModel()
        {
            var model = new Excel_to_Markdown_ViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "Excel_to_Markdown".Length);

            model.ExcelFileUrl = rootUrl + "/DemoAppFiles/Input/Excel_Files/Excel_Document.xlsx";

            return model;
        }
    }
}
