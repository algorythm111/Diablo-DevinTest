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

        private readonly IFileManagerRepository _fileManagerRepository;
        private readonly PhysicalFileProvider _operation;
        private readonly string _basePath;
        /// <summary>
        /// 
        /// </summary>
        public FileManagerController(IFileManagerRepository fileManagerRepository)
        {
            _fileManagerRepository = fileManagerRepository;
            _operation = new PhysicalFileProvider();
            _basePath = ConfigurationManager.AppSettings["INT_REPORT_FOLDER"];
        }

        private void SetRootFolder(int companyId)
        {
            try
            {
                log.Debug("setting root folder.");
                var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
                _operation.RootFolder(Path.Combine(_basePath, rootFolder));
                log.Debug("successfully set root folded.");
            }
            catch (Exception ex)
            {
                log.Error(ex, "Failed to set file manager root folder.");
            }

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

            SetRootFolder(companyId);

            var fileManagerResponse = new FileManagerResponse();

            switch (args.Action)
            {
                case "read":
                    // reads the file(s) or folder(s) from the given path.
                    fileManagerResponse = _operation.GetFiles(args.Path, args.ShowHiddenItems);
                    break;
                case "delete":
                    // deletes the selected file(s) or folder(s) from the given path.
                    fileManagerResponse = _operation.Delete(args.Path, args.Names);
                    break;
                case "copy":
                    // copies the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    fileManagerResponse = _operation.Copy(args.Path, args.TargetPath, args.Names,
                        args.RenameFiles, args.TargetData);
                    break;
                case "move":
                    // cuts the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    fileManagerResponse = _operation.Move(args.Path, args.TargetPath, args.Names,
                        args.RenameFiles, args.TargetData);
                    break;
                case "details":
                    // gets the details of the selected file(s) or folder(s).
                    fileManagerResponse = _operation.Details(args.Path, args.Names, args.Data);
                    break;
                case "create":
                    // creates a new folder in a given path.
                    fileManagerResponse = _operation.Create(args.Path, args.Name);
                    break;
                case "search":
                    // gets the list of file(s) or folder(s) from a given path based on the searched key string.
                    fileManagerResponse = _operation.Search(args.Path, args.SearchString,
                        args.ShowHiddenItems, args.CaseSensitive);
                    break;
                case "rename":
                    // renames a file or folder.
                    fileManagerResponse = _operation.Rename(args.Path, args.Name, args.NewName, false, true,
                        args.Data);
                    break;
            }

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
            SetRootFolder(companyId);
            for (var fileIndex = 0; fileIndex < uploadFiles.Count; fileIndex++)
            {
                var file = uploadFiles[fileIndex];
                var folders = (file.FileName).Split('/');
                // checking the folder upload
                if (folders.Length > 1)
                {
                    for (var i = 0; i < folders.Length - 1; i++)
                    {
                        var newDirectoryPath = Path.Combine(_basePath + path, folders[i]);
                        if (!Directory.Exists(newDirectoryPath))
                        {
                            _operation.ToCamelCase(_operation.Create(path, folders[i]));
                        }

                        path += folders[i] + "/";
                    }
                }
            }

            var files = new List<HttpPostedFileBase>();
            for (var i = 0; i < uploadFiles.Count; i++)
            {
                files.Add(new HttpPostedFileWrapper(uploadFiles[i]));
            }

            var uploadResponse = _operation.Upload(path, files, action, null);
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
            log.Debug("Starting download.");
            return DownloadHandler(SessionVars.CompanyID, request);
        }

        private HttpResponseMessage DownloadHandler(int companyId, FileManagerDirectoryContent request)
        {
            try
            {
                SetRootFolder(companyId);
                log.Debug("Retrieving file stream.");
                var fileStreamResult = _operation.Download(request.Path, request.Names, request.Data);
                //Todo for troubleshooting purposes only.
                log.Debug($"file stream retrieved successfully. File Name: {fileStreamResult?.FileDownloadName}, Length {fileStreamResult?.FileStream.Length}, Type {fileStreamResult?.ContentType}");
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StreamContent(fileStreamResult.FileStream);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentDisposition.FileName = fileStreamResult.FileDownloadName;
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(fileStreamResult.ContentType);
                log.Debug("downloaded successfully.");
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