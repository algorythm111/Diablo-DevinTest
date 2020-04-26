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
    /// 
    /// </summary>
    [RoutePrefix("documentmanagement")]
    public class DocumentManagementController : BaseController
    {
        /// <summary>
        /// ctor for DI
        /// </summary>
        public DocumentManagementController()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("{documentId:int}/upload")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdateDocument(int documentId)
        {
            
            var files = HttpContext.Current.Request.Files.Count > 0 ?
                           HttpContext.Current.Request.Files : null;
            foreach (string fileName in HttpContext.Current.Request.Files)
            {
                var fileupload = HttpContext.Current.Request.Files[fileName];
            }
            var document = JsonConvert.DeserializeObject<Package>(HttpContext.Current.Request.Form["model"]);
            var file = HttpContext.Current.Request.Files.Count > 0 ?
                        HttpContext.Current.Request.Files[0] : null;
            var result = new SaveResult();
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
        public List<DocumentFile> SigningDocuments { get; set; }
        public List<DocumentFile> SupplementalDocuments { get; set; }
        public List<DocumentFile> MiscDocuments { get; set; }
    }
    public class DocumentFile
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public bool MergeType { get; set; }
    }
}