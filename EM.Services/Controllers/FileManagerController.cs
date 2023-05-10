using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Api's required for FileManager
    /// </summary>
    [RoutePrefix("FileManager")]
    public class FileManagerController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FileManagerController>();
        private readonly IFileManagerService _fileManagerService;
        private const string BasePathKey = "File_Manager_Root_Dir";

        /// <summary>
        /// 
        /// </summary>
        public FileManagerController(IFileManagerService fileManagerService)
        {
            _fileManagerService = fileManagerService;

        }

        /// <summary>
        /// file operations
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("FileOperations")]
        [ResponseType(typeof(FileManagerResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage FileOperations([FromBody] FileManagerDirectoryContent args)
        {
            try
            {
                var basePath = ConfigurationManager.AppSettings[BasePathKey];
                var fileManagerResponse = _fileManagerService.FileOperations(SessionVars.CompanyID, basePath, args);
                return Request.CreateResponse(HttpStatusCode.OK, fileManagerResponse);
            }
            catch (Exception ex)
            {

                log.Error(ex, "The File Manager failed to perform the file operation.");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Something went wrong. Please try again after some time.");
            }
        }

        /// <summary>
        /// uploads the file(s) into a specified path
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Upload")]
        [Transaction(Web = true)]
        public HttpResponseMessage Upload()
        {
            try
            {
                var path = HttpContext.Current.Request.Form[nameof(FileManagerDirectoryContent.Path)];
                var action = HttpContext.Current.Request.Form[nameof(FileManagerDirectoryContent.Action)];
                var uploadFiles = HttpContext.Current.Request.Files;

                var basePath = ConfigurationManager.AppSettings[BasePathKey];
                var fileManagerResponse =
                    _fileManagerService.Upload(SessionVars.CompanyID, basePath, uploadFiles, path, action);
                if (fileManagerResponse.Error != null)
                    return Request.CreateErrorResponse((HttpStatusCode)fileManagerResponse.Error.Code,
                        fileManagerResponse.Error.Message);
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }
            catch (Exception ex)
            {

                log.Error(ex, "The File Manager failed to upload the file.");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Something went wrong. Please try again after some time.");
            }
        }

        /// <summary>
        /// downloads the selected file(s) and folder(s)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Download")]
        [Transaction(Web = true)]
        public HttpResponseMessage Download([FromBody] FileManagerDirectoryContent request)
        {
            try
            {
                var basePath = ConfigurationManager.AppSettings[BasePathKey];
                var fileManagerResponse = _fileManagerService.Download(SessionVars.CompanyID, basePath, request);
                if (fileManagerResponse.Error != null)
                    return Request.CreateErrorResponse((HttpStatusCode)fileManagerResponse.Error.Code,
                        fileManagerResponse.Error.Message);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StreamContent(fileManagerResponse.Details.Content);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentDisposition.FileName = fileManagerResponse.Details.Name;
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("APPLICATION/octet-stream");
                return response;
            }
            catch (Exception ex)
            {

                log.Error(ex, "The File Manager failed to download the file.");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Something went wrong. Please try again after some time.");
            }
        }
    }
}