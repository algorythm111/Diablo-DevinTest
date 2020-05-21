using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// This is a mock controller only. For testing of feature under feature flag
    /// </summary>
    [RoutePrefix("documentmanagementmock")]
    public class DocumentManagementMockController : BaseController
    {
        /// <summary>
        /// ctor for DI
        /// </summary>
        public DocumentManagementMockController()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="packageId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("{packageId:int}/upload")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreatePackage(int packageId)
        {
            
            var files = HttpContext.Current.Request.Files.Count > 0 ?
                           HttpContext.Current.Request.Files : null;
            foreach (string fileName in HttpContext.Current.Request.Files)
            {
                var fileupload = HttpContext.Current.Request.Files[fileName];
            }
            var package = JsonConvert.DeserializeObject<Package>(HttpContext.Current.Request.Form["model"]);
            var result = new SaveResult();
            if(files!= null)
            {
                result.RecordsChanged = files.Count;
            }
            else
            {
                result.RecordsChanged = 0;
            }
            return Request.CreateResponse(result);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class Package
    {
        public string PackageName { get; set; }
        public string PackageDescription { get; set; }
        public int PackageTypeId { get; set; }
        public List<DocumentFile> documents { get; set; }
    }
    public class DocumentFile
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public bool MergeType { get; set; }
    }
}