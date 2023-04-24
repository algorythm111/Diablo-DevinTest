using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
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
        private readonly string _basePath;
        /// <summary>
        /// 
        /// </summary>
        public FileManagerController(IFileManagerService fileManagerService)
        {
            _fileManagerService = fileManagerService;
            _basePath = ConfigurationManager.AppSettings["File_Manager_Root_Dir"];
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
            return FileOperationsHandler(SessionVars.CompanyID, args);
        }

        private HttpResponseMessage FileOperationsHandler(int companyId, FileManagerDirectoryContent args)
        {

            if (args.Action == "delete" || args.Action == "rename")
            {
                if ((args.TargetPath == null) && (args.Path == ""))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized,
                        "Restricted to modify the root folder.");
                }
            }

            var fileManagerResponse = _fileManagerService.FileOperations(companyId, _basePath, args);

            return Request.CreateResponse(HttpStatusCode.OK, fileManagerResponse);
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
            var path = HttpContext.Current.Request.Form[nameof(FileManagerDirectoryContent.Path)];
            var action = HttpContext.Current.Request.Form[nameof(FileManagerDirectoryContent.Action)];
            var uploadFiles = HttpContext.Current.Request.Files;
            return UploadHandler(SessionVars.CompanyID, uploadFiles, path, action);
        }

        private HttpResponseMessage UploadHandler(int companyId, HttpFileCollection uploadFiles, string path, string action)
        {
            //var files = new List<HttpPostedFileBase>();
            //for (var i = 0; i < uploadFiles.Count; i++)
            //{
            //    files.Add(new HttpPostedFileWrapper(uploadFiles[i]));
            //}

            var uploadResponse = _fileManagerService.Upload(companyId, _basePath, uploadFiles, path, action);
            return uploadResponse.Error != null
                ? Request.CreateErrorResponse((HttpStatusCode)Convert.ToInt32(uploadResponse.Error.Code),
                    uploadResponse.Error.Message)
                : new HttpResponseMessage(HttpStatusCode.NoContent);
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
            return DownloadHandler(SessionVars.CompanyID, request);
        }

        private HttpResponseMessage DownloadHandler(int companyId, FileManagerDirectoryContent request)
        {
            try
            {

                var (stream, fileDownloadName) = _fileManagerService.Download(companyId, _basePath, request);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StreamContent(stream);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentDisposition.FileName = fileDownloadName;
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("APPLICATION/octet-stream");
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "The File Manager failed to download the file.");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }

        }
    }
}