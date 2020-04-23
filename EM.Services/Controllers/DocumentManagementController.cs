using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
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
            var document = HttpContext.Current.Request.Form["model"];
            var files = HttpContext.Current.Request.Files.Count > 0 ?
                           HttpContext.Current.Request.Files : null;
            var file = HttpContext.Current.Request.Files.Count > 0 ?
                        HttpContext.Current.Request.Files[0] : null;
            var result = new SaveResult();
            return Request.CreateResponse(result);
        }
    }
}