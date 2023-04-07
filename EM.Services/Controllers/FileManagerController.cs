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

namespace EM.Services.Controllers
{
    /// <summary>
    /// Api's required for FileManager
    /// </summary>
    [RoutePrefix("FileManager")]
    [AllowAnonymous]
    public class FileManagerController : BaseController
    {
        private readonly IFileManagerRepository _fileManagerRepository;
        private readonly PhysicalFileProvider _operation;
        /// <summary>
        /// 
        /// </summary>
        public FileManagerController(IFileManagerRepository fileManagerRepository)
        {
            _fileManagerRepository = fileManagerRepository;
            _operation = new PhysicalFileProvider();
            SetRootFolder();
        }

        private void SetRootFolder()
        {
            //var companyId = SessionVars.CompanyID;
            var companyId = 113651;
            var basePath = ConfigurationManager.AppSettings["INT_REPORT_FOLDER"];
            var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
            _operation.RootFolder(Path.Combine(basePath, rootFolder));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("FileOperations")]
        [Transaction(Web = true)]
        public object FileOperations([FromBody] FileManagerDirectoryContent args)
        {
            if (args.Action == "delete" || args.Action == "rename")
            {
                if ((args.TargetPath == null) && (args.Path == ""))
                {
                    FileManagerResponse response = new FileManagerResponse();
                    response.Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." };
                    return this._operation.ToCamelCase(response);
                }
            }
            switch (args.Action)
            {
                case "read":
                    // reads the file(s) or folder(s) from the given path.
                    return this._operation.ToCamelCase(this._operation.GetFiles(args.Path, args.ShowHiddenItems));
                case "delete":
                    // deletes the selected file(s) or folder(s) from the given path.
                    return this._operation.ToCamelCase(this._operation.Delete(args.Path, args.Names));
                case "copy":
                    // copies the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    return this._operation.ToCamelCase(this._operation.Copy(args.Path, args.TargetPath, args.Names, args.RenameFiles, args.TargetData));
                case "move":
                    // cuts the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    return this._operation.ToCamelCase(this._operation.Move(args.Path, args.TargetPath, args.Names, args.RenameFiles, args.TargetData));
                case "details":
                    // gets the details of the selected file(s) or folder(s).
                    return this._operation.ToCamelCase(this._operation.Details(args.Path, args.Names, args.Data));
                case "create":
                    // creates a new folder in a given path.
                    return this._operation.ToCamelCase(this._operation.Create(args.Path, args.Name));
                case "search":
                    // gets the list of file(s) or folder(s) from a given path based on the searched key string.
                    return this._operation.ToCamelCase(this._operation.Search(args.Path, args.SearchString, args.ShowHiddenItems, args.CaseSensitive));
                case "rename":
                    // renames a file or folder.
                    return this._operation.ToCamelCase(this._operation.Rename(args.Path, args.Name, args.NewName, false, args.ShowFileExtension, args.Data));
            }
            return null;
        }

        //// uploads the file(s) into a specified path
        //[Route("Upload")]
        //public IActionResult Upload(string path, IList<IFormFile> uploadFiles, string action)
        //{
        //    FileManagerResponse uploadResponse;
        //    foreach (var file in uploadFiles)
        //    {
        //        var folders = (file.FileName).Split('/');
        //        // checking the folder upload
        //        if (folders.Length > 1)
        //        {
        //            for (var i = 0; i < folders.Length - 1; i++)
        //            {
        //                string newDirectoryPath = Path.Combine(this.basePath + path, folders[i]);
        //                if (!Directory.Exists(newDirectoryPath))
        //                {
        //                    this.operation.ToCamelCase(this.operation.Create(path, folders[i]));
        //                }
        //                path += folders[i] + "/";
        //            }
        //        }
        //    }
        //    uploadResponse = operation.Upload(path, uploadFiles, action, null);
        //    if (uploadResponse.Error != null)
        //    {
        //        Response.Clear();
        //        Response.ContentType = "application/json; charset=utf-8";
        //        Response.StatusCode = Convert.ToInt32(uploadResponse.Error.Code);
        //        Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = uploadResponse.Error.Message;
        //    }
        //    return Content("");
        //}

        //// downloads the selected file(s) and folder(s)
        //[Route("Download")]
        //public IActionResult Download(string downloadInput)
        //{
        //    FileManagerDirectoryContent args = JsonConvert.DeserializeObject<FileManagerDirectoryContent>(downloadInput);
        //    return operation.Download(args.Path, args.Names, args.Data);
        //}

        //// gets the image(s) from the given path
        //[Route("GetImage")]
        //public IActionResult GetImage(FileManagerDirectoryContent args)
        //{
        //    return this.operation.GetImage(args.Path, args.Id, false, null, null);
        //}
    }
}