using AutoMapper;
using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents;
using EM.Entities.Results;
using EM.Services.Services.Interfaces;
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
        private readonly IDocumentManagementService _documentManagementService;
        /// <summary>
        /// ctor for DI
        /// </summary>
        public DocumentManagementController(IDocumentManagementService documentManagementService)
        {
            _documentManagementService = documentManagementService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model">Document package detailed data</param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreatePackage(PackageDTO model)
        {
            var package = Mapper.Map<IPackage>(model);
            package.Save(_documentManagementService, SessionVars.UserID, SessionVars.CompanyID, HttpContext.Current?.Request?.Files);
            if (HttpContext.Current?.Request?.Files?.AllKeys != null)
            {
                HttpPostedFile file;
                foreach (var key in HttpContext.Current.Request.Files.AllKeys)
                {
                    file = HttpContext.Current.Request.Files[key];
                }
            }
            var result = new SaveResult();
            return Request.CreateResponse(result);
        }
    }
}