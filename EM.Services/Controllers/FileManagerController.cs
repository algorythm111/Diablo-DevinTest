using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Communications;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Helpers;
using Newtonsoft.Json;
using EM.BusinessLogic.Communications.Validation;
using EM.BusinessLogic.DomainServices;
using System.Configuration;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using EM.DTO.Workflow;
using NewRelic.Api.Agent;
using EM.BusinessLogic.Interfaces.Services;
using System.Threading;
using System.Threading.Tasks;
using Syncfusion.EJ2.FileManager.PhysicalFileProvider;
using Syncfusion.EJ2.FileManager.Base;
using System.IO.Pipes;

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
            _basePath = ConfigurationManager.AppSettings["INT_REPORT_FOLDER"];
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
            //for (var fileIndex = 0; fileIndex < uploadFiles.Count; fileIndex++)
            //{
            //    var file = uploadFiles[fileIndex];
            //    var folders = (file.FileName).Split('/');
            //    // checking the folder upload
            //    if (folders.Length > 1)
            //    {
            //        for (var i = 0; i < folders.Length - 1; i++)
            //        {
            //            var newDirectoryPath = Path.Combine(_basePath + path, folders[i]);
            //            if (!Directory.Exists(newDirectoryPath))
            //            {
            //                _operation.ToCamelCase(_operation.Create(path, folders[i]));
            //            }

            //            path += folders[i] + "/";
            //        }
            //    }
            //}

            var files = new List<HttpPostedFileBase>();
            for (var i = 0; i < uploadFiles.Count; i++)
            {
                files.Add(new HttpPostedFileWrapper(uploadFiles[i]));
            }

            var uploadResponse = _fileManagerService.Upload(companyId, _basePath, uploadFiles, path, action);
            if (uploadResponse.Error != null)
                return Request.CreateErrorResponse((HttpStatusCode)Convert.ToInt32(uploadResponse.Error.Code), uploadResponse.Error.Message);
            return new HttpResponseMessage(HttpStatusCode.NoContent);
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
                
                var (stream, fileDownloadName) = _fileManagerService.Download(companyId,_basePath,request);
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


        /// <summary>
        /// gets the image(s) from the given path
        /// We are not releasing this endpoint in the first release. If time permits, we will take a look.
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        //[HttpGet]
        //[Route("GetImage")]
        //[Transaction(Web = true)]
        //[AllowAnonymous]
        //public HttpResponseMessage GetImage([FromUri] FileManagerDirectoryContent args)
        //{
        //    return GetImageHandler(args);
        //}

        //private HttpResponseMessage GetImageHandler(FileManagerDirectoryContent args)
        //{
        //    var fileStreamResult = _operation.GetImage(args.Path, args.Id, false, null, null);
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    response.Content = new StreamContent(fileStreamResult.FileStream);
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue(fileStreamResult.ContentType);
        //    return response;
        //}
    }
}